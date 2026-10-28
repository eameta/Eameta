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

using Ea.Authentication;
using Ea.Web.Properties;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public class Program
    {
        /// <summary>
        /// 配置文件
        /// </summary>
        internal const string APPSETTING_JSON_NAME = "appsettings.json";
        /// <summary>
        /// log4net配置文件
        /// </summary>
        internal const string LOG4NET_CONFIG_NAME = "log4net.config";
        /// <summary>
        /// 错误的配置文件，用于参考
        /// </summary>
        internal const string APPSETTING_JSON_ERROR_NAME = "appsettings.json.error";
        /// <summary>
        /// 诊断进入白名单
        /// </summary>
        internal const string DIAGNOSIS_ACCESS_WHITELIST = "diagnosis-access-whitelist.txt";
        /// <summary>
        /// 诊断进入黑名单
        /// </summary>
        internal const string DIAGNOSIS_ACCESS_BLACKLIST = "diagnosis-access-blacklist.txt";
        /// <summary>
        /// 诊断码尝试次数文件（每天一个）
        /// </summary>
        internal const string DIAGNOSIS_CODE_TRY_COUNTER = "diagnosis-code-try-counter-{0}.txt";
        private volatile static HashSet<string> diagnosisAccessWhitelist;
        private volatile static HashSet<string> diagnosisAccessBlacklist;
        /// <summary>
        /// 切换至升级程序时给升级程序的信息（升级程序将读取该信息）
        /// </summary>
        private const string SWITCH_TO_UPDATE = "switch-to-update-task.txt";

        private static string[] args;
        private static IHostApplicationLifetime lifetime;
        private static string error;

        private static readonly object runtimePackageUpdaterLocker = new();
        private static RuntimePackageUpdater runtimePackageUpdater;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        public static async Task Main(string[] args)
        {
            try
            {
                // 升级老配置文件为新配置文件
                XmlConfig2Json.Migrate("Ea.Web.dll.config", APPSETTING_JSON_NAME);

                // 确保appsettings.json
                if (!File.Exists(APPSETTING_JSON_NAME))
                {
                    File.WriteAllText(APPSETTING_JSON_NAME, Resources.appsettings_json);
                }

                IConfigurationBuilder configurationBuilder = new ConfigurationBuilder()
                    .SetBasePath(Util.GetBaseDirectory())
                    .AddJsonFile(APPSETTING_JSON_NAME, optional: false, reloadOnChange: true);
                ConfigurationAccessor.Initialize(configurationBuilder.Build());

                Program.args = args;

                try
                {
                    error = null;

                    CheckConfig();
                    if (File.Exists(APPSETTING_JSON_ERROR_NAME))
                    {
                        File.Delete(APPSETTING_JSON_ERROR_NAME);
                    }
                }
                catch (Exception ex)
                {
                    // 先保存有错的配置文件
                    if (File.Exists(APPSETTING_JSON_NAME))
                    {
                        File.WriteAllText(APPSETTING_JSON_ERROR_NAME, File.ReadAllText(APPSETTING_JSON_NAME));
                    }
                    // 加载默认配置，让应用正常启动
                    File.WriteAllText(APPSETTING_JSON_NAME, Resources.appsettings_json);
                    error = EaException.MessageAndStack(ex);
                }

                IHost host = CreateHostBuilder(args).Build();
                lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
                await host.RunAsync();
            }
            catch(Exception ex)
            {
                // 捕获所有未处理的致命异常（如 LiteDB 文件被占用、配置完全无法加载等）
                Console.WriteLine($"[FATAL] 应用程序启动失败: {ex}");

                // 强制退出，防止后台线程或僵尸进程残留
                // 返回码 1 表示异常退出
                Environment.Exit(1);
            }
        }

        /// <summary>
        /// 进程启动时的错误信息
        /// </summary>
        internal static string Error
        {
            get => error;
        }

        /// <summary>
        /// 关闭进程
        /// </summary>
        internal static void Stop()
        {
            if (lifetime != null)
            {
                RuntimePackageUpdater rpu = runtimePackageUpdater;
                if (rpu != null)
                {
                    rpu.Stop("进程关闭，升级被中止！");
                }
                Kernel.DisposeCurrent();
                lifetime.StopApplication();
            }
        }

        /// <summary>
        /// 获取运行库升级信息
        /// </summary>
        /// <returns></returns>
        internal static RuntimePackageUpdater PeepUpdate()
        {
            return runtimePackageUpdater;
        }

        /// <summary>
        /// 升级运行库
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="beta"></param>
        /// <param name="debug"></param>
        /// <param name="version"></param>
        /// <param name="site"></param>
        internal static void Update(Kernel kernel, bool beta, bool debug, Version version, string site = null)
        {
            lock (runtimePackageUpdaterLocker)
            {
                // 已处于升级中
                if (runtimePackageUpdater != null && !runtimePackageUpdater.IsCompleted && !runtimePackageUpdater.HasError)
                {
                    return;
                }

                runtimePackageUpdater = new RuntimePackageUpdater(beta, debug, version, site: site);

                // 使用 Task.Run 在后台线程启动，避免阻塞调用方
                // 同时在内部捕获异常，防止 async void 的异常逃逸
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await runtimePackageUpdater.StartAsync(kernel);
                    }
                    catch (Exception ex)
                    {
                        // 确保异常被记录，而不是静默丢失
                        runtimePackageUpdater.Fatal(ex);
                    }
                });
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal static void SwitchToUpdate()
        {
            _ = Task.Run(async () =>
            {
                await SwitchToUpdateImpl();
            });
        }

        /// <summary>
        /// 
        /// </summary>
        private static Task SwitchToUpdateImpl()
        {
            // 给升级程序的预留信息
            File.WriteAllText(SWITCH_TO_UPDATE, PeepUpdate().DownloadUnzipDirectory);

            const string FILE_NAME = "web.config";

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(FILE_NAME);

            XmlElement aspNetCore = (XmlElement)xmlDoc.SelectSingleNode("configuration/location/system.webServer/aspNetCore");
            if (aspNetCore == null)
            {
                return Task.CompletedTask;
            }

            XmlAttribute argumentsAttr = aspNetCore.Attributes["arguments"];
            if (argumentsAttr == null)
            {
                argumentsAttr = xmlDoc.CreateAttribute("arguments");
                aspNetCore.Attributes.Append(argumentsAttr);
            }
            argumentsAttr.Value = @".\Ea.Web.Update.dll";

            xmlDoc.Save(FILE_NAME);
            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            var builder = Host.CreateDefaultBuilder(args)
                .ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddLog4Net("log4net.config");
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.ConfigureKestrel((context, options) =>
                        {
                            // 避免暴露服务器信息
                            options.AddServerHeader = false;
                            // 最小请求传输速率（默认是240bytes/秒），避免慢速连接攻击占用连接资源
                            options.Limits.MinRequestBodyDataRate = new MinDataRate(bytesPerSecond: 1024, gracePeriod: TimeSpan.FromSeconds(10));
                            // 增加最大并发连接数
                            options.Limits.MaxConcurrentConnections = 50000;
                            options.Limits.MaxConcurrentUpgradedConnections = 50000;
                            // 从 Ea.Web.dll.config 文件中读取 Kestrel 配置
                            options.Configure(context.Configuration.GetSection("Kestrel"));
                        })
                        .UseStartup<Startup>();
                });
            return builder;
        }

        #region 配置文件帮助类

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal static JsonSerializerOptions CreateJsonSerializerOptions()
        {
            return new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal static string GetConfigFilePath()
        {
            return Path.Combine(Util.GetBaseDirectory(), "appsettings.json");
        }

        /// <summary>
        /// 检查当前配置文件
        /// </summary>
        private static void CheckConfig()
        {
            string filePath = GetConfigFilePath();
            if (!File.Exists(filePath))
            {
                throw new KernelErrorException("配置文件缺失！", KernelErrorType.Other);
            }

            CheckConfig(File.ReadAllText(filePath));
        }

        /// <summary>
        /// 检查给定的配置文件内容
        /// </summary>
        /// <param name="jsonString"></param>
        internal static void CheckConfig(string jsonString)
        {
            var options = new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            JsonObject jsonRoot = JsonNode.Parse(jsonString, documentOptions: options).AsObject();

            jsonRoot["Ea"].AsObject();
            jsonRoot["Ea.Data"].AsObject();
            jsonRoot["Ea.FileStoring"].AsObject();
            jsonRoot["Ea.Web"].AsObject();
        }

        /// <summary>
        /// 
        /// </summary>
        private static HashSet<string> DiagnosisAccessWhitelist
        {
            get
            {
                if (diagnosisAccessWhitelist == null)
                {
                    var hashSet = new HashSet<string>();

                    // 长效
                    foreach (DiagnosisAccess diagnosisAccess in GetAllDiagnosisAccesses())
                    {
                        hashSet.Add(diagnosisAccess.Ip.ToString());
                    }

                    if (File.Exists(DIAGNOSIS_ACCESS_WHITELIST))
                    {
                        string ips = File.ReadAllText(DIAGNOSIS_ACCESS_WHITELIST);
                        if (!string.IsNullOrEmpty(ips))
                        {
                            foreach (string ip in ips.Split(','))
                            {
                                hashSet.Add(ip);
                            }
                        }
                    }

                    diagnosisAccessWhitelist = hashSet;
                }
                return diagnosisAccessWhitelist;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private static HashSet<string> DiagnosisAccessBlacklist
        {
            get
            {
                if (diagnosisAccessBlacklist == null)
                {
                    var hashSet = new HashSet<string>();

                    if (File.Exists(DIAGNOSIS_ACCESS_BLACKLIST))
                    {
                        string ips = File.ReadAllText(DIAGNOSIS_ACCESS_BLACKLIST);
                        if (!string.IsNullOrEmpty(ips))
                        {
                            foreach(string ip in ips.Split(','))
                            {
                                hashSet.Add(ip);
                            }
                        }
                    }

                    diagnosisAccessBlacklist = hashSet;
                }
                return diagnosisAccessBlacklist;
            }
        }


        /// <summary>
        /// 是否是诊断IP
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        internal static bool IsDiagnosticians(IPAddress address)
        {
            if (address == null)
            {
                return false;
            }
            return DiagnosisAccessWhitelist.Contains(address.ToString());
        }

        /// <summary>
        /// 加入指定IP地址到诊断IP中
        /// </summary>
        /// <param name="address"></param>
        /// <param name="comment"></param>
        internal static void AddDiagnosisAccess(IPAddress address, string comment)
        {
            string filePath = GetConfigFilePath();
            if (File.Exists(filePath))
            {
                var documentOptions = new JsonDocumentOptions
                {
                    CommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                };
                JsonObject jsonRoot = JsonNode.Parse(File.ReadAllText(filePath), documentOptions: documentOptions).AsObject();

                JsonObject jsonAuthentication = jsonRoot[EaConfigurationSection.SECTION_NAME][nameof(EaConfigurationSection.Authentication)].AsObject();
                IEnumerable<DiagnosisAccess> diagnosisAccesses = AuthenticationProperties.AddDiagnosisAccess(jsonAuthentication, address, comment);

                // 保存到配置文件
                File.WriteAllText(filePath, JsonSerializer.Serialize(jsonRoot, Program.CreateJsonSerializerOptions()));
            }

            // 同步保存到诊断IP文件，确保实时生效
            List<string> ipsList = new List<string>();
            if (File.Exists(DIAGNOSIS_ACCESS_WHITELIST))
            {
                string ips = File.ReadAllText(DIAGNOSIS_ACCESS_WHITELIST);
                if (!string.IsNullOrEmpty(ips))
                {
                    ipsList.AddRange(ips.Split(','));
                }
            }
            ipsList.Add(address.ToString());
            File.WriteAllText(DIAGNOSIS_ACCESS_WHITELIST, CUtil.Join(CUtil.Unique(ipsList), ","));

            diagnosisAccessWhitelist = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        internal static void DeleteDiagnosisAccess(IPAddress address)
        {
            string filePath = GetConfigFilePath();
            if (File.Exists(filePath))
            {
                var documentOptions = new JsonDocumentOptions
                {
                    CommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                };
                JsonObject jsonRoot = JsonNode.Parse(File.ReadAllText(filePath), documentOptions: documentOptions).AsObject();

                JsonObject jsonAuthentication = jsonRoot[EaConfigurationSection.SECTION_NAME][nameof(EaConfigurationSection.Authentication)].AsObject();
                AuthenticationProperties.DeleteDiagnosisAccess(jsonAuthentication, address);

                // 保存到配置文件
                File.WriteAllText(filePath, JsonSerializer.Serialize(jsonRoot, Program.CreateJsonSerializerOptions()));
            }

            // 同步保存到诊断IP文件，确保实时生效
            if (File.Exists(DIAGNOSIS_ACCESS_WHITELIST))
            {
                string ips = File.ReadAllText(DIAGNOSIS_ACCESS_WHITELIST);
                List<string> ipsList = new List<string>(ips.Split(','));
                ipsList.Remove(address.ToString());
                File.WriteAllText(DIAGNOSIS_ACCESS_WHITELIST, CUtil.Join(CUtil.Unique(ipsList), ","));
            }

            diagnosisAccessWhitelist = null;
        }

        /// <summary>
        /// 获取config文件中的诊断白名单
        /// </summary>
        /// <returns></returns>
        internal static IEnumerable<DiagnosisAccess> GetAllDiagnosisAccesses()
        {
            string filePath = GetConfigFilePath();
            if (File.Exists(filePath))
            {
                var documentOptions = new JsonDocumentOptions
                {
                    CommentHandling = JsonCommentHandling.Skip,
                    AllowTrailingCommas = true
                };
                JsonObject jsonRoot = JsonNode.Parse(File.ReadAllText(filePath), documentOptions: documentOptions).AsObject();

                JsonObject jsonAuthentication = jsonRoot[EaConfigurationSection.SECTION_NAME][nameof(EaConfigurationSection.Authentication)].AsObject();
                return AuthenticationProperties.GetAllDiagnosisAccesses(jsonAuthentication);
            }
            return new List<DiagnosisAccess>();
        }

        /// <summary>
        /// 加入黑名单，并计数
        /// </summary>
        /// <param name="address"></param>
        internal static void AddBlacklist(IPAddress address)
        {
            if (address == null)
            {
                return;
            }

            if (!File.Exists(DIAGNOSIS_ACCESS_BLACKLIST))
            {
                File.WriteAllText(DIAGNOSIS_ACCESS_BLACKLIST, address.ToString());
                return;
            }

            if (ContainsInBlacklist(address))
            {
                return;
            }

            string addressString = address.ToString();
            List<string> blacklist = new List<string>(DiagnosisAccessBlacklist);
            blacklist.Add(addressString);
            File.WriteAllText(DIAGNOSIS_ACCESS_BLACKLIST, CUtil.Join(blacklist, ","));

            diagnosisAccessBlacklist = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        internal static void BatchModifyBlacklist(string content)
        {
            File.WriteAllText(DIAGNOSIS_ACCESS_BLACKLIST, content ?? String.Empty);
            diagnosisAccessBlacklist = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        internal static bool ContainsInBlacklist(IPAddress address)
        {
            if (address == null)
            {
                return true;
            }
            return DiagnosisAccessBlacklist.Contains(address.ToString());
        }

        /// <summary>
        /// 获取诊断码尝试次数
        /// </summary>
        /// <returns></returns>
        internal static int GetDiagnosisCodeTryCount()
        {
            string fileName = string.Format(DIAGNOSIS_CODE_TRY_COUNTER, DateTime.Now.ToString("yyyyMMdd"));
            int counter = 0;
            try
            {
                if (File.Exists(fileName))
                {
                    counter = int.Parse(File.ReadAllText(fileName));
                }
            }
            catch
            {
                counter = 0;
            }

            return Math.Max(0, counter);
        }

        /// <summary>
        /// 累加诊断码尝试次数
        /// </summary>
        internal static void AddDiagnosisCodeTryCount()
        {
            string fileName = string.Format(DIAGNOSIS_CODE_TRY_COUNTER, DateTime.Now.ToString("yyyyMMdd"));
            int counter = 0;
            try
            {
                if (File.Exists(fileName))
                {
                    counter = int.Parse(File.ReadAllText(fileName));
                }
            }
            catch
            {
                counter = 0;
            }

            counter = Math.Max(0, counter);
            counter++;
            File.WriteAllText(fileName, counter.ToString());
        }

        #endregion

        /// <summary>
        /// 已加载插件Hash值
        /// </summary>
        public static string AddinsHash
        {
            get;
            internal set;
        }
    }
}
