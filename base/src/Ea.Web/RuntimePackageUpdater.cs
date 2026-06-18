// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using Ea.Json;
using Ea.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace Ea.Web;

/// <summary>
/// 运行库下载器
/// </summary>
public sealed class RuntimePackageUpdater
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    private readonly string baseUrl;
    private readonly string baseDirectory;
    private readonly string downloadDirectory;

    private string fileName;
    private string downloadFilePath;
    private string downloadUnzipDirectory;
    private string sourceUrl;
    // 取消令牌源
    private CancellationTokenSource _cts;

    private readonly System.Collections.Concurrent.ConcurrentQueue<(string, bool)> messages = new System.Collections.Concurrent.ConcurrentQueue<(string, bool)>();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="beta"></param>
    /// <param name="debug"></param>
    /// <param name="version"></param>
    /// <param name="site">站点（默认为本站点）</param>
    /// <param name="downloadTimeoutSeconds"></param>
    public RuntimePackageUpdater(bool beta, bool debug, Version version, string site = null, int downloadTimeoutSeconds = 1200)
    {
        Id = Comb.NewComb();
        Beta = beta;
        Debug = debug;
        Site = site ?? "http://runtime.eameta.com";
        baseUrl = $"{Site}/v{Kernel.Version.Major}/{(beta ? "beta" : "stable")}";
        DownloadTimeoutSeconds = downloadTimeoutSeconds;
        Version = version;

        // 升级文件夹下载文件夹
        DirectoryInfo parentDir = Directory.CreateDirectory(Util.GetKernelAssemblyDirectory()).Parent;
        baseDirectory = parentDir.FullName;
        string downloadBaseDir = Path.Combine(baseDirectory, "online-updating");
        Util.EnsureDirectory(downloadBaseDir, false);
        downloadDirectory = Path.Combine(downloadBaseDir, Id.ToString());
        Util.EnsureDirectory(downloadDirectory, true);
    }

    /// <summary>
    /// 
    /// </summary>
    public Comb Id
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public bool Beta
    {
        get;
    }

    /// <summary>
    /// 
    /// </summary>
    public bool Debug
    {
        get;
    }

    /// <summary>
    /// 
    /// </summary>
    public Version Version
    {
        get;
    }

    /// <summary>
    /// 
    /// </summary>
    public string Site
    {
        get;
    }

    /// <summary>
    /// 
    /// </summary>
    public int DownloadTimeoutSeconds
    {
        get;
    }

    /// <summary>
    /// 
    /// </summary>
    public bool DownloadIsCompleted
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public bool DownloadSuccess
    {
        get; private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public int DownloadProgressPercentage
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string DownloadUnzipDirectory
    {
        get => downloadUnzipDirectory;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public List<(string, bool)> GetMessages()
    {
        List<(string, bool)> results = new (10);
        while(messages.TryDequeue(out var message))
        {
            results.Add(message);
        }
        return results;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="message"></param>
    private void AddMessage(string message)
    {
        AddMessage(message, false);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="message"></param>
    private void AddMessageWithTime(string message)
    {
        AddMessage(DateTime.Now.ToString("HH:mm:ss.fff") + " " + message, false);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="ex"></param>
    private void AddMessage(Exception ex)
    {
        AddMessage(EaException.MessageAndStack(ex), true);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="message"></param>
    /// <param name="error"></param>
    private void AddMessage(string message, bool error)
    {
        messages.Enqueue((message, error));
    }

    /// <summary>
    /// 升级是否结束
    /// </summary>
    public bool IsCompleted
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public bool HasError
    {
        get;
        private set;
    }

    /// <summary>
    /// 停止升级
    /// </summary>
    /// <param name="message"></param>
    internal void Stop(string message)
    {
        HasError = true;
        AddMessage(message);
    }


    /// <summary>
    /// 登记致命错误
    /// </summary>
    /// <param name="ex"></param>
    internal void Fatal(Exception ex)
    {
        HasError = true;
        AddMessage(ex);
    }

    /// <summary>
    /// 获取可升级版本
    /// </summary>
    /// <param name="kernel"></param>
    /// <returns></returns>
    public List<Version> GetRuntimeVersions(Kernel kernel)
    {
        string url = $"{baseUrl}/versions.txt";
        string versionsString = HttpRequestUtil.GetString(kernel, url);
        List<Version> versions = new List<Version>();
        foreach(string versionString in versionsString.Split(','))
        {
            try
            {
                versions.Add(Version.Parse(versionString));
            }
            catch(Exception ex)
            {
                Logger.Error($"Fail to parse version: {versionString}.", ex);
            }
        }
        versions.Sort((v1, v2) => Comparer<Version>.Default.Compare(v2, v1));
        return versions;
    }

    /// <summary>
    /// 获取站点
    /// </summary>
    /// <param name="kernel"></param>
    /// <param name="urlCheckHelper"></param>
    /// <returns></returns>
    internal List<RuntimeSite> GetRuntimeSites(Kernel kernel, IUrlCheckHelper urlCheckHelper)
    {
        string url = $"{baseUrl}/sites.txt";
        string sitesJsonString = HttpRequestUtil.GetString(kernel, url);
        JsonArray sitesJson = JsonObject.Deserialize(sitesJsonString).As<JsonArray>();
        List<RuntimeSite> results = new List<RuntimeSite>();
        foreach (JsonDictionary siteJson in sitesJson)
        {
            results.Add(new RuntimeSite()
            {
                Name = siteJson.GetValue<string>("name"),
                Url = siteJson.GetValue<string>("url")
            });
        }

        foreach (RuntimeSite runtimeSite in results)
        {
            string testUrl = GetSourceUrl(runtimeSite.Url);
            UrlCheckResult urlCheckResult = urlCheckHelper.CheckUrlAsync(testUrl).GetAwaiter().GetResult();
            runtimeSite.IsAvailable = urlCheckResult.IsAvailable;
            runtimeSite.ResponseTimeMs = urlCheckResult.ResponseTimeMs;
            runtimeSite.DownloadSpeedKbPerSec = urlCheckResult.DownloadSpeedKbPerSec;
        }

        results.Sort((r1, r2) => Comparer<double>.Default.Compare(r2.DownloadSpeedKbPerSec, r1.DownloadSpeedKbPerSec));

        return results;
    }

    /// <summary>
    /// 准备目录等
    /// </summary>
    /// <returns></returns>
    private void Prepare()
    {
        string debugOrRelease = Debug ? "debug" : "release";
        string runtimeFullName = $"runtime-eameta-{Version}-{debugOrRelease}";
        fileName = $"{runtimeFullName}.tar.gz";

        // 下载存放文件
        downloadFilePath = Path.Combine(downloadDirectory, fileName);
        if (File.Exists(downloadFilePath))
        {
            File.Delete(downloadFilePath);
        }

        // 解压目录
        downloadUnzipDirectory = Path.Combine(downloadDirectory, runtimeFullName);
        Util.EnsureDirectory(downloadUnzipDirectory);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public string GetSourceUrl()
    {
        Prepare();
        return $"{baseUrl}/{Version}/{fileName}";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="site"></param>
    /// <returns></returns>
    private string GetSourceUrl(string site)
    {
        Prepare();
        return $"{site}/v{Kernel.Version.Major}/{(Beta ? "beta" : "stable")}/{Version}/{fileName}";
    }

    /// <summary>
    /// 取消升级
    /// </summary>
    public void Cancel()
    {
        if (_cts != null && !_cts.IsCancellationRequested)
        {
            _cts.Cancel(); // 通知所有绑定了此令牌的操作进行取消
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    /// <param name="externalToken"></param>
    public async Task StartAsync(Kernel kernel, CancellationToken externalToken = default)
    {
        // 使用 CreateLinkedTokenSource 将外部传入的令牌与内部令牌关联
        // 这样无论是外部取消还是内部取消，都能生效
        _cts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
        var cancellationToken = _cts.Token;

        try
        {
            sourceUrl = GetSourceUrl();

            // 开始下载
            // 开始下载，并等待下载结束
            AddMessageWithTime("下载运行库开始");

            using var client = kernel.CreateHttpClient();
            client.Timeout = new TimeSpan(0, 0, DownloadTimeoutSeconds);
            using var response = await client.GetAsync(sourceUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            long contentLength = response.Content.Headers.ContentLength ?? 0L;
            using var downloadStream = await response.Content.ReadAsStreamAsync(cancellationToken);

            // 先下载到临时文件中，下载完毕后再改名
            string tempFilePath = Path.Combine(downloadDirectory, "downloading.tmp");
            if (File.Exists(tempFilePath))
            {
                File.Delete(tempFilePath);
            }

            Stopwatch stopwatch = Stopwatch.StartNew();
            using (var fileStream = File.Create(tempFilePath))
            {
                var buffer = new byte[1024 * 512];
                int bytesRead;
                while ((bytesRead = await downloadStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                {
                    await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
                    ReportDownloadProgress(stopwatch, contentLength, fileStream.Position);
                }
            }

            ReportDownloadProgress(stopwatch, contentLength, contentLength);
            DownloadIsCompleted = true;
            DownloadSuccess = true;

            File.Move(tempFilePath, downloadFilePath);

            AddMessageWithTime("下载运行库结束");

            // 解压
            AddMessageWithTime("解压运行库开始");
            ZipUtil.UntargzTo(downloadFilePath, downloadUnzipDirectory);
            AddMessageWithTime("解压运行库结束");

            // 删除web.config，更新该文件会导致IIS重启
            string webConfigFilePath = Path.Combine(Path.Combine(downloadUnzipDirectory, "web"), "web.config");
            File.Delete(webConfigFilePath);
            AddMessageWithTime($"删除文件{webConfigFilePath}");

            // 去掉Ea.Web.dll.config
            string webDllConfigFilePath = Path.Combine(Path.Combine(downloadUnzipDirectory, "web"), "Ea.Web.dll.config");
            File.Delete(webDllConfigFilePath);
            AddMessageWithTime($"删除文件{webDllConfigFilePath}");

            // 用升级包文件覆盖现有文件，Windows下无法更新当前正在运行的程序
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                // 单独处理升级程序，因为该文件此时不锁定，升级程序运行时会锁定
                string updateFilePath = Path.Combine(Path.Combine(downloadUnzipDirectory, "web"), "Ea.Web.Update.dll");
                if (File.Exists(updateFilePath))
                {
                    File.Move(updateFilePath, Path.Combine(Path.Combine(baseDirectory, "web"), "Ea.Web.Update.dll"), true);
                    AddMessageWithTime($"移动文件{updateFilePath}到目标文件夹");
                }
                // Windows系统会锁定文件，需要切换到升级程序来实现文件更新
                AddMessageWithTime("正在切换到升级程序来实现主程序文件更新");
                // 写入待后续执行
                IsCompleted = true;
            }
            else
            {
                // 非Windows系统，直接覆盖文件即可
                // addins
                AddMessageWithTime("开始更新插件");
                CopyFilesTo(Path.Combine(downloadUnzipDirectory, "addins"), Path.Combine(baseDirectory, "addins"), null);
                AddMessageWithTime("结束更新插件");

                // web
                AddMessageWithTime("开始更新主程序");
                CopyFilesTo(Path.Combine(downloadUnzipDirectory, "web"), Path.Combine(baseDirectory, "web"), null);
                AddMessageWithTime("结束更新主程序");

                File.WriteAllText(Path.Combine(downloadUnzipDirectory, "end.txt"), DateTimeOffset.Now.ToString());
                AddMessage("文件更新完成，时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                IsCompleted = true;
            }
        }
        catch (OperationCanceledException)
        {
            HasError = true;
            AddMessage("升级任务已超时或被取消");
        }
        catch (Exception ex)
        {
            HasError = true;
            AddMessage(ex);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sourceDirectory"></param>
    /// <param name="targetDirectory"></param>
    /// <param name="relativePath"></param>
    private void CopyFilesTo(string sourceDirectory, string targetDirectory, string relativePath)
    {
        DirectoryInfo sourceDirectoryInfo = new DirectoryInfo(sourceDirectory);
        foreach (DirectoryInfo sourceSubDir in sourceDirectoryInfo.GetDirectories())
        {
            CopyFilesTo(sourceSubDir.FullName, targetDirectory, PathCombine(relativePath, sourceSubDir.Name));
        }

        string targetBaseDirectory = PathCombine(targetDirectory, relativePath);
        Util.EnsureDirectory(targetBaseDirectory);
        foreach(FileInfo sourceFileInfo in sourceDirectoryInfo.GetFiles())
        {
            string targetFilePath = Path.Combine(targetBaseDirectory, sourceFileInfo.Name);
            try
            {
                AddMessage($"开始复制{sourceFileInfo.FullName}到{targetFilePath}");
                File.Move(sourceFileInfo.FullName, targetFilePath, true);
                AddMessage($"结束复制{sourceFileInfo.FullName}到{targetFilePath}");
            }
            catch (Exception ex)
            {
                // 忽略错误
                File.WriteAllText(sourceFileInfo.FullName + ".txt", EaException.MessageAndStack(ex));
                AddMessage($"！！！复制文件发生异常（{sourceFileInfo.FullName}到{targetFilePath}）：{ex.Message}", true);
                Logger.Warn($"更新文件{targetFilePath}失败。", ex);
                throw;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="path1"></param>
    /// <param name="path2"></param>
    /// <returns></returns>
    private static string PathCombine(string path1, string path2)
    {
        if (string.IsNullOrEmpty(path1))
        {
            return path2;
        }
        else if (string.IsNullOrEmpty(path2))
        {
            return path1;
        }
        return Path.Combine(path1, path2);
    }

    #region 报告下载进度

    int previousDownloadProgressPercentage = -1;

    /// <summary>
    /// 报告下载进度
    /// </summary>
    /// <param name="stopwatch"></param>
    /// <param name="contentLength"></param>
    /// <param name="position"></param>
    private void ReportDownloadProgress(Stopwatch stopwatch, long contentLength, long position)
    {
        decimal percentDouble = ((decimal)position) / contentLength;
        DownloadProgressPercentage = position >= contentLength ? 100 : Convert.ToInt32(Math.Floor(percentDouble * 100));
        string percentageString = new string('■', Convert.ToInt32(Math.Floor(percentDouble * 10))) + "□□□□□□□□□□";
        percentageString = percentageString.Substring(0, 10);

        if (previousDownloadProgressPercentage == DownloadProgressPercentage)
        {
            // 进度不变，忽略
            return;
        }
        previousDownloadProgressPercentage = DownloadProgressPercentage;

        double totalSeconds;
        stopwatch.Stop();
        totalSeconds = stopwatch.Elapsed.TotalSeconds;
        stopwatch.Start();

        // 预计剩余时间
        string remainString;
        if (position == 0)
        {
            remainString = "未知";
        }
        else
        {
            remainString = Formatter.TimeSpan(TimeSpan.FromSeconds(totalSeconds / (double)percentDouble - totalSeconds), TimeUnit.Second, 0);
        }

        // 速度
        double speed;
        if (Math.Abs(totalSeconds) <= double.Epsilon)
        {
            speed = 0;
        }
        else
        {
            speed = position / totalSeconds;
        }
        speed = Math.Min(speed, Int32.MaxValue);

        AddMessage($"版本 {Version}，共 {Formatter.MemorySize(contentLength, 2)}"
            + $"，已下载 {percentageString} {Formatter.MemorySize(position, 2)}({percentDouble.ToString("0.0%")})"
            + $"，用时 {Formatter.TimeSpan(TimeSpan.FromSeconds(totalSeconds), TimeUnit.Second, 0)}，剩余 {remainString}"
            + $"，速度 {Formatter.MemorySize(Convert.ToInt32(Math.Floor(speed)), 0)}/秒");
    }

    #endregion
}
