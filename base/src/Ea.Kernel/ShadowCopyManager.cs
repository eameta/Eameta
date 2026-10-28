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

using Ea.Extensive;
using Ea.Security;
using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Reflection.Metadata;

namespace Ea
{
    /// <summary>
    /// 插件的影子拷贝管理器
    /// </summary>
    /// <remarks>
    /// <para>不用利用标准的影子加载方式，因为要控制加载的dll必须是在指定插件表中。</para>
    /// <para>由于应用程序集只能加载而不能卸载，一旦加载到系统后就无法卸载，而加载之后影子拷贝文件也被锁定，如果不卸载应用程序域，
    /// 则影子拷贝文件将一直处于锁定状态。</para>
    /// <para>因此不能采用“纪年+配置文件哈希”作为影子拷贝的存放目录，因为这样的目录方式会引起混乱，
    /// 可能当前纪年的影子拷贝实际使用的是前一个纪年的影子拷贝（只要应用程序域不卸载，已加载的影子拷贝不会重复加载，
    /// 所以即使重启内核也无法重新加载新纪年的影子拷贝，还是使用的已加载的影子拷贝）。</para>
    /// </remarks>
    internal sealed class ShadowCopyManager: IDisposable
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Kernel kernel;
        private readonly KernelProperties properties;
        private readonly List<FileSystemWatcher> watchers;
        private bool disposed = false;

        /// <summary>
        /// 插件的影子拷贝管理器
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="properties"></param>
        internal ShadowCopyManager(Kernel kernel, KernelProperties properties)
        {
#if DEBUG
            Debug.AssertIsNotNull(properties);
#endif
            this.kernel = kernel;
            this.properties = properties;
            watchers = new List<FileSystemWatcher>();

            // 侦听插件变化
            if (this.properties.ConfigurationSection.AddinSources != null)
            {
                foreach (AddinSourceProperty source in this.properties.ConfigurationSection.AddinSources)
                {
                    if (!Directory.Exists(source.GetDirectoryFullPath()))
                    {
                        continue;
                    }

                    FileSystemWatcher watcher = new FileSystemWatcher(source.GetDirectoryFullPath());
                    watcher.NotifyFilter = NotifyFilters.CreationTime | NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName;
                    watcher.Changed += OnAddinChanged;
                    watcher.Created += OnAddinChanged;
                    watcher.Deleted += OnAddinChanged;
                    watchers.Add(watcher);
                    watcher.EnableRaisingEvents = true;
                    Logger.DebugFormat("ShadowCopyManager FileSystemWatcher \"{0}\".", source.GetDirectoryFullPath());
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void OnAddinChanged(object sender, FileSystemEventArgs e)
        {
            AppDomain current = AppDomain.CurrentDomain;

            // 如果当前应用程序域正在卸载，则不进行卸载动作
            if (current.IsFinalizingForUnload())
            {
                return;
            }

            try
            {
                Logger.InfoFormat("Watch \"{0}\" {1}.", e.FullPath, e.ChangeType);
                Logger.Info("Unload Current AppDomain.");
            }
            catch (CannotUnloadAppDomainException ex)
            {
                Logger.Warn("Unload Current AppDomain Failed.", ex);
            }
        }

        /// <summary>
        /// 确保插件的影子拷贝存在
        /// </summary>
        /// <param name="assemblyName"></param>
        /// <param name="originalPath"></param>
        /// <returns></returns>
        public string Ensure(string assemblyName, string originalPath)
        {
            FileInfo originalInfo = new FileInfo(originalPath);
            string fileName = originalInfo.Name;
            string shadowCopyDirectoryName = string.Concat(fileName, "#", CalculateShadowCopyHash(originalInfo));
            string currentCopyDirectory = Path.Combine(properties.ShadowCopyDirectory, shadowCopyDirectoryName);
            string shadowCopyPath = Path.Combine(currentCopyDirectory, fileName);

            if (File.Exists(shadowCopyPath))
            {
                return shadowCopyPath;
            }

            // 加入锁定避免多线程冲突
            lock (typeof(ShadowCopyManager))
            {
                if (!File.Exists(shadowCopyPath))
                {
                    // 尝试删除旧的影子拷贝
                    TryDeleteOldShadowCopy(currentCopyDirectory, fileName);

                    if (!Directory.Exists(currentCopyDirectory))
                    {
                        Directory.CreateDirectory(currentCopyDirectory);
                    }
                    File.Copy(originalPath, shadowCopyPath);

                    // 复制相应的调试符号文件
                    string pdbOriginalPath = Path.ChangeExtension(originalPath, ".pdb");
                    if (File.Exists(pdbOriginalPath))
                    {
                        File.Copy(pdbOriginalPath, Path.ChangeExtension(shadowCopyPath, ".pdb"));
                    }

                    // 加载第三方文件
                    if (kernel.Addin.TryGet(assemblyName, out Addin addin))
                    {
                        if (addin.ThirdParties != null && addin.ThirdParties.Count > 0)
                        {
                            foreach (string thirdParty in addin.ThirdParties)
                            {
                                string thirdPartyFilePath = Path.Combine(originalInfo.DirectoryName, thirdParty);
                                if (File.Exists(thirdPartyFilePath))
                                {
                                    File.Copy(thirdPartyFilePath, Path.Combine(currentCopyDirectory, thirdParty), true);
                                }
                            }
                        }
                    }


                    // 记录载入堆栈日志
                    if (properties.ConfigurationSection.Debug)
                    {
                        //StackTrace stackTrace = new StackTrace(true);
                        string logPath = Path.Combine(currentCopyDirectory, "load.log");
                        using (StreamWriter logWriter = File.CreateText(logPath))
                        {
                            Util.Log(logWriter, DateTime.Now);
                            //Util.Log(logWriter, stackTrace, null, true);
                        }
                    }
                }
            }

            return shadowCopyPath;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="currentCopyDirectory"></param>
        /// <param name="fileName"></param>
        private void TryDeleteOldShadowCopy(string currentCopyDirectory, string fileName)
        {
            foreach(string directory in Directory.GetDirectories(properties.ShadowCopyDirectory, fileName + "#*", SearchOption.TopDirectoryOnly))
            {
                if (string.Equals(currentCopyDirectory, directory, StringComparison.CurrentCultureIgnoreCase))
                {
                    continue;
                }

                try
                {
                    if (!IsDirectoryInUse(directory))
                    {
                        Directory.Delete(directory, true);
                        Logger.Info($"已清理旧影子拷贝: {directory}");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Info(string.Format("Fail to delete old shadow copy : {0}.", directory), ex);
                }
            }
        }

        /// <summary>
        /// 检查目录是否正在使用
        /// </summary>
        /// <param name="directory"></param>
        /// <returns></returns>
        private static bool IsDirectoryInUse(string directory)
        {
            string testFile = Path.Combine(directory, Comb.NewComb().ToString());
            try
            {
                // 尝试在目录中创建临时文件来检查是否被锁定
                using (var fs = new FileStream(testFile, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    return false;
                }
            }
            catch (IOException)
            {
                return true;
            }
            finally
            {
                // 清理临时文件
                try
                {
                    File.Delete(testFile);
                }
                catch
                {
                }
            }
        }

        /// <summary>
        /// 根据原始程序集路径计算影子拷贝使用的Hash值
        /// </summary>
        /// <param name="originalInfo"></param>
        /// <returns></returns>
        private static string CalculateShadowCopyHash(FileInfo originalInfo)
        {
            return HashUtil.ComputeFile(HashType.Sm3, BinaryFormatType.Base64UrlSafe, originalInfo.FullName);
        }

        /// <summary>
        /// 实现IDisposable接口
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 添加终结器
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // 释放托管资源
                    foreach (var watcher in watchers)
                    {
                        watcher.Changed -= OnAddinChanged;
                        watcher.Created -= OnAddinChanged;
                        watcher.Deleted -= OnAddinChanged;
                        watcher.Dispose();
                    }
                    watchers.Clear();
                }
                disposed = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        ~ShadowCopyManager()
        {
            Dispose(false);
        }
    }
}