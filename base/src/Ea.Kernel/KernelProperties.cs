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

using Ea.Authorization;
using Ea.Extensive;
using Ea.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Xml;

namespace Ea
{
    /// <summary>
    /// 内核运行属性
    /// </summary>
    public sealed class KernelProperties
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private const string FAIL_DELETE_DIRECTORY_LOG_PREFIX = "#delete#!!";

        private readonly EaConfigurationSection configurationSection;
        private readonly DateTimeOffset startingTime;

        private string loadingFilePath;
        private KernelLoading loading;

        private string runDirectory;
        private string eachDirectoryRoot;
        private string eachDirectory;
        private string eachLogsDirectory;
        private KernelEraManager eraManager;

        private EaPublisherProperties publisher;
        private DigitalIdentityCredentialProperties credential;
        private LicenseProperties license;

        private string eraConfigHash;
        private string eraConfigDirectoryRoot;
        private string eraConfigDirectory;
        private string eraConfigLogsDirectory;
        private string eraConfigLogsAddinsDirectory;
        private string shadowCopyDirectory;

        private string eraConfigAddinsHash;
        private string eraConfigAddinsDirectoryRoot;
        private string eraConfigAddinsDirectory;

        // 内核状态
        private string kernelFilePath;
        private KernelStatus kernelStatus;
        private KernelErrorType kernelErrorType;
        private string kernelErrorBrief;
        private string kernalErrorDetail;
        // 内核上一次状态（用于诊断异常）
        private string kernelPreviousFilePath;
        private KernelStatus kernelPreviousStatus;
        private KernelErrorType kernelPreviousErrorType;
        private string kernalPreviousErrorBrief;
        private string kernalPreviousErrorDetail;

        private string tempDirectory;
        private string thumbDirectory;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurationSection"></param>
        public KernelProperties(EaConfigurationSection configurationSection)
        {
            ArgumentValidation.CheckNull(nameof(configurationSection), configurationSection);

            this.configurationSection = configurationSection;
            startingTime = DateTimeUtil.PreciseNow();
            runDirectory = ConfigurationSection.GetRunDirectoryFullPath();
        }

        /// <summary>
        /// 
        /// </summary>
        public EaConfigurationSection ConfigurationSection
        {
            get { return configurationSection; }
        }

        /// <summary>
        /// 打开调试
        /// </summary>
        public bool Debug
        {
            get => configurationSection.Debug;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private KernelLoading GetLoading()
        {
            if (File.Exists(LoadingFilePath))
            {
                try
                {
                    if (Logger.IsInfoEnabled)
                    {
                        Logger.InfoFormat("Load KernelLoading From : {0}.", LoadingFilePath);
                    }
                    return KernelLoading.Deserialize(File.ReadAllText(LoadingFilePath));
                }
                catch (Exception ex)
                {
                    Logger.Fatal("Fail to Load KernelLoading.", ex);
                }
            }
            Logger.InfoFormat("Not Found KernelLoading File : {0}.", LoadingFilePath);
            return new KernelLoading();
        }

        /// <summary>
        /// 清除1小时之前的运行数据
        /// </summary>
        /// <param name="current"></param>
        private void ClearEach(DateTimeOffset current)
        {
            foreach(string directoryPath in Directory.GetDirectories(eachDirectoryRoot))
            {
                // 目录名格式为 yyyyMMdd.HHmmss.Ticks（兼容历史 # 分隔格式）
                string directoryName = Path.GetFileName(directoryPath);
                int index = Math.Max(directoryName.LastIndexOf('#'), directoryName.LastIndexOf('.'));
                if (index < 0)
                {
                    continue;
                }

                if (!long.TryParse(directoryName.Substring(index + 1), out long ticks))
                {
                    continue;
                }

                if (ticks < DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks)
                {
                    continue;
                }

                DateTime dateTime = new DateTime(ticks);
                if (dateTime.AddHours(1) < current)
                {
                    DeleteIgnoreIoException(directoryPath);
                }
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        internal void Initialize()
        {
            EnsureDirectory(runDirectory);

            tempDirectory = Path.Combine(runDirectory, "temp");
            EnsureDirectory(tempDirectory);

            thumbDirectory = Path.Combine(runDirectory, "thumb");
            EnsureDirectory(thumbDirectory);

            eachDirectoryRoot = Path.Combine(runDirectory, "each");
            eachDirectory = Path.Combine(eachDirectoryRoot, $"{startingTime.ToString("yyyyMMdd.HHmmss")}.{startingTime.Ticks}");
            EnsureDirectory(eachDirectory);
            eachLogsDirectory = Path.Combine(eachDirectory, "logs");
            EnsureDirectory(eachDirectory);
            ClearEach(startingTime);

            // 纪元
            eraManager = new KernelEraManager(this);
            string eraFriendlyKey = eraManager.Key;

            // 纪元及配置
            eraConfigHash = String.Concat(eraFriendlyKey, "_", CalculateConfigHash());
            eraConfigDirectoryRoot = Path.Combine(runDirectory, "erac");
            eraConfigDirectory = Path.Combine(eraConfigDirectoryRoot, eraConfigHash);
            EnsureDirectory(eraConfigDirectory);
            eraConfigLogsDirectory = Path.Combine(eraConfigDirectory, "logs");
            EnsureDirectory(eraConfigLogsDirectory);
            eraConfigLogsAddinsDirectory = Path.Combine(eraConfigLogsDirectory, "addins");
            EnsureDirectory(eraConfigLogsAddinsDirectory);
            RedeleteFailures(eraConfigDirectoryRoot);

            // 影子拷贝地址
            shadowCopyDirectory = Path.Combine(runDirectory, "shadowc");
            EnsureDirectory(shadowCopyDirectory);

            // 纪元、配置及插件（另外还读取平台状态）
            loadingFilePath = Path.Combine(eraConfigDirectory, KernelLoading.FILE_NAME);
            loading = GetLoading();

            eraConfigAddinsHash = String.Concat(eraConfigHash, "#", new LoadingHashCalculator(ConfigurationSection.AddinSources, loading).Calculate());
            eraConfigAddinsDirectoryRoot = Path.Combine(runDirectory, "eraca");
            eraConfigAddinsDirectory = Path.Combine(eraConfigAddinsDirectoryRoot, eraConfigAddinsHash);
            EnsureDirectory(eraConfigAddinsDirectory);
            RedeleteFailures(eraConfigAddinsDirectoryRoot);

            kernelFilePath = Path.Combine(eraConfigAddinsDirectory, "Kernel.xml");
            ReadKernelStatus(kernelFilePath, out kernelStatus, out kernelErrorType, out kernelErrorBrief, out kernalErrorDetail);
            // 
            kernelPreviousFilePath = Path.Combine(eraConfigAddinsDirectory, "KernelPrevious.xml");
            ReadKernelStatus(kernelPreviousFilePath, out kernelPreviousStatus, out kernelPreviousErrorType, out kernalPreviousErrorBrief, out kernalPreviousErrorDetail);

            credential = new DigitalIdentityCredentialProperties(this);
            license = new LicenseProperties(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="directoryPath"></param>
        private static void EnsureDirectory(string directoryPath)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(directoryPath);
            if (!directoryInfo.Exists)
            {
                directoryInfo.Create();
            }
        }

        /// <summary>
        /// 运行开始时间
        /// </summary>
        public DateTimeOffset StartingTime
        {
            get { return startingTime; }
        }

        /// <summary>
        /// 运行目录
        /// </summary>
        public string RunDirectory
        {
            get { return runDirectory; }
        }

        /// <summary>
        /// 临时文件根目录
        /// </summary>
        internal string TempDirectory
        {
            get { return tempDirectory; }
        }

        /// <summary>
        /// 缩略图缓存根目录
        /// </summary>
        internal string ThumbDirectory
        {
            get { return thumbDirectory; }
        }

        /// <summary>
        /// 每启动缓存根目录
        /// </summary>
        internal string EachDirectory
        {
            get { return eachDirectory; }
        }

        /// <summary>
        /// 每启动日志根目录
        /// </summary>
        internal string EachLogsDirectory
        {
            get { return eachLogsDirectory; }
        }

        #region 内核纪元

        /// <summary>
        /// 内核纪元管理器（获取、生成及刷新内核纪元）
        /// </summary>
        internal KernelEraManager EraManager
        {
            get { return eraManager; }
        }

        /// <summary>
        /// 刷新内核纪元（刷新后在下次启动时就会使用新纪元来启动）
        /// </summary>
        public void FlushEra()
        {
            EraManager.NewEra();
        }

        /// <summary>
        /// 获取内核的纪元起始时间
        /// </summary>
        /// <returns></returns>
        public DateTime DateTime
        {
            get { return EraManager.DateTime; }
        }

        #endregion

        #region 纪元及配置

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static string CalculateConfigHash()
        {
            string configFilePath = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath;
            string hash = File.Exists(configFilePath)
                ? HashUtil.ComputeFile(HashType.Sha1, BinaryFormatType.ZBase32, configFilePath)
                : HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, configFilePath);
            return hash.Substring(0, 5) + hash.Substring(hash.Length - 5);
        }

        /// <summary>
        /// 平台纪元及属性配置的Hash值
        /// </summary>
        public string EraConfigHash
        {
            get { return eraConfigHash; }
        }

        /// <summary>
        /// 纪元及配置缓存根目录
        /// </summary>
        public string EraConfigDirectory
        {
            get { return eraConfigDirectory; }
        }

        /// <summary>
        /// 纪元及配置下的日志根目录
        /// </summary>
        public string EraConfigLogsDirectory
        {
            get { return eraConfigLogsDirectory; }
        }

        /// <summary>
        /// 纪元及配置下的插件日志根目录（Kernel的程序集加载事件中会用到本目录，因此特别在这里声明创建）
        /// </summary>
        public string EraConfigLogsAddinsDirectory
        {
            get { return eraConfigLogsAddinsDirectory; }
        }

        /// <summary>
        /// 插件影子拷贝目录
        /// </summary>
        internal string ShadowCopyDirectory
        {
            get { return shadowCopyDirectory; }
        }

        #endregion

        #region 纪元、配置及插件

        /// <summary>
        /// 
        /// </summary>
        public string EraConfigAddinsHash
        {
            get { return eraConfigAddinsHash; }
        }

        /// <summary>
        /// 纪元、配置及插件缓存根目录
        /// </summary>
        public string EraConfigAddinsDirectory
        {
            get { return eraConfigAddinsDirectory; }
        }

        #endregion

        /// <summary>
        /// 内核状态
        /// </summary>
        public KernelStatus KernelStatus
        {
            get { return kernelStatus; }
        }

        /// <summary>
        /// 内核错误类型
        /// </summary>
        public KernelErrorType KernelErrorType
        {
            get => kernelErrorType;
        }

        /// <summary>
        /// 内核错误简介
        /// </summary>
        public string KernelErrorBrief
        {
            get { return kernelErrorBrief; }
        }

        /// <summary>
        /// 内核错误详情
        /// </summary>
        public string KernelErrorDetail
        {
            get { return kernalErrorDetail; }
        }

        /// <summary>
        /// 上一次内核状态
        /// </summary>
        public KernelStatus KernelPreviousStatus
        {
            get { return kernelPreviousStatus; }
        }

        /// <summary>
        /// 上一次内核错误类型
        /// </summary>
        public KernelErrorType KernelPreviousErrorType
        {
            get => kernelPreviousErrorType;
        }

        /// <summary>
        /// 上一次内核错误简介
        /// </summary>
        public string KernelPreviousErrorBrief
        {
            get { return kernalPreviousErrorBrief; }
        }

        /// <summary>
        /// 上一次内核错误详情
        /// </summary>
        public string KernelPreviousErrorDetail
        {
            get { return kernalPreviousErrorDetail; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <param name="errorType"></param>
        /// <param name="errorBrief"></param>
        /// <param name="errorDetail"></param>
        internal void ChangeKernelStatus(KernelStatus status, KernelErrorType errorType, string errorBrief, string errorDetail)
        {
            WriteKernelStatus(kernelFilePath, status, errorType, errorBrief, errorDetail);
            kernelStatus = status;
            kernelErrorType = errorType;
            kernelErrorBrief = errorBrief;
            kernalErrorDetail = errorDetail;
        }

        /// <summary>
        /// 清除当前状态
        /// </summary>
        internal void ClearKernelStatus()
        {
            // 记录当前状态为上一次
            WriteKernelStatus(kernelPreviousFilePath, KernelStatus, KernelErrorType, KernelErrorBrief, KernelErrorDetail);
            // 清除当前
            FileUtil.MutexDelete(kernelFilePath);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="status"></param>
        /// <param name="errorType"></param>
        /// <param name="errorBrief"></param>
        /// <param name="errorDetail"></param>
        /// <returns></returns>
        private static void ReadKernelStatus(string filePath, out KernelStatus status, out KernelErrorType errorType, out string errorBrief, out string errorDetail)
        {
            string xml = FileUtil.MutexReadString(filePath, Encoding.UTF8);
            if (xml == null)
            {
                status = KernelStatus.Initial;
                errorType = KernelErrorType.None;
                errorBrief = null;
                errorDetail = null;
                return;
            }

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(xml);

                status = (KernelStatus)Enum.Parse(typeof(KernelStatus), XmlUtil.ReadAttr(xmlDoc.DocumentElement, nameof(Kernel.Status)));
                errorType = (KernelErrorType)Enum.Parse(typeof(KernelErrorType), XmlUtil.ReadAttr(xmlDoc.DocumentElement, nameof(Kernel.ErrorType), nameof(KernelErrorType.None)));
                errorBrief = XmlUtil.ReadAttr(xmlDoc.DocumentElement, nameof(Kernel.ErrorBrief), null);
                errorDetail = XmlUtil.ReadElementInnerText(xmlDoc.DocumentElement, nameof(Kernel.ErrorDetail), null);
            }
            catch(Exception ex)
            {
                // 读取错误时，忽略该文件，按初次启动处理
                Logger.Error($"Fail to read {filePath}.", ex);
                status = KernelStatus.Initial;
                errorType = KernelErrorType.None;
                errorBrief = null;
                errorDetail = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="status"></param>
        /// <param name="errorType"></param>
        /// <param name="errorBrief"></param>
        /// <param name="errorDetail"></param>
        /// <returns></returns>
        private static void WriteKernelStatus(string filePath, KernelStatus status, KernelErrorType errorType, string errorBrief, string errorDetail)
        {
            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement(nameof(Kernel));
            xmlDoc.AppendChild(root);
            xmlDoc.AppendChild(xmlDoc.CreateComment(DateTimeOffset.Now.ToString()));
            XmlUtil.AddAttribute(root, nameof(Kernel.Status), status.ToString());
            XmlUtil.AddAttribute(root, nameof(Kernel.ErrorType), errorType.ToString());

            if (!string.IsNullOrEmpty(errorBrief))
            {
                XmlUtil.AddAttribute(root, nameof(Kernel.ErrorBrief), errorBrief);
            }

            if (!string.IsNullOrEmpty(errorDetail))
            {
                XmlUtil.EnsureElement(root, nameof(Kernel.ErrorDetail)).AppendChild(xmlDoc.CreateCDataSection(errorDetail));
            }

            FileUtil.MutexWrite(filePath, XmlUtil.Format(xmlDoc, 2), Encoding.UTF8);
        }

        /// <summary>
        /// 插件加载文件路径
        /// </summary>
        public string LoadingFilePath
        {
            get { return loadingFilePath; }
        }

        /// <summary>
        /// 加载项
        /// </summary>
        public KernelLoading Loading
        {
            get { return loading; }
        }

        /// <summary>
        /// 加载项中的插件加载项
        /// </summary>
        public AddinLoading AddinLoading
        {
            get { return loading.Addin; }
        }

        /// <summary>
        /// 发行商属性
        /// </summary>
        public EaPublisherProperties Publisher
        {
            get { return publisher ??= new EaPublisherProperties(); }
        }

        /// <summary>
        /// 平台证书属性
        /// </summary>
        public DigitalIdentityCredentialProperties Credential
        {
            get => credential;
        }

        /// <summary>
        /// 
        /// </summary>
        public LicenseProperties License
        {
            get { return license; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposeEra"></param>
        internal void Dispose(bool disposeEra)
        {
            if (eraManager == null)
            {
                return;
            }

            eraManager.Dispose(disposeEra);
            if (!disposeEra)
            {
                return;
            }

            string prefix = eraManager.Key + "_*";
            try
            {
                foreach (string directoryPath in Directory.GetDirectories(eraConfigDirectoryRoot, prefix, SearchOption.TopDirectoryOnly))
                {
                    DeleteIgnoreIoException(directoryPath);
                }
            }
            catch(Exception ex)
            {
                // 删除纪元配置目录时发生错误
                Logger.Warn("Delete EraConfigDirectory Failed.", ex);
            }

            try
            {
                foreach (string directoryPath in Directory.GetDirectories(eraConfigAddinsDirectoryRoot, prefix, SearchOption.TopDirectoryOnly))
                {
                    DeleteIgnoreIoException(directoryPath);
                }
            }
            catch(Exception ex)
            {
                // 删除纪元配置插件目录时发生错误
                Logger.Warn("Delete EraConfigAddinsDirectory Failed.", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="directoryPath"></param>
        private static void DeleteIgnoreIoException(string directoryPath)
        {
            try
            {
                Logger.InfoFormat("Deleting Directory: {0}", directoryPath);
                Directory.Delete(directoryPath, true);
                Logger.InfoFormat("Deleted Directory: {0}", directoryPath);
                // 目录已成功删除，移除之前可能残留的删除失败登记标记
                ClearDeleteDirectoryLog(directoryPath);
            }
            catch(DirectoryNotFoundException)
            {
                // 目录已经不存在，视为清理成功
                Logger.InfoFormat("Deleted Directory (Already Not Exists): {0}", directoryPath);
                ClearDeleteDirectoryLog(directoryPath);
            }
            catch(UnauthorizedAccessException ex)
            {
                // 权限不足，记录警告并登记废弃目录，等待后续重试
                Logger.Warn(string.Format("Fail To Delete Directory (Unauthorized): {0}", directoryPath), ex);
                LogDeleteDirectory(directoryPath);
            }
            catch(IOException ex)
            {
                // 目录被占用或只读，记录警告并登记废弃目录，等待后续重试
                Logger.Warn(string.Format("Fail To Delete Directory: {0}", directoryPath), ex);
                LogDeleteDirectory(directoryPath);
            }
            catch(Exception ex)
            {
                // 清理目录失败不算严重错误，记录警告并登记废弃目录，等待后续重试
                Logger.Warn(string.Format("Fail To Delete Directory: {0}", directoryPath), ex);
                LogDeleteDirectory(directoryPath);
            }
        }

        /// <summary>
        /// 记录删除失败的目录，方便于后来清理
        /// </summary>
        /// <param name="directoryPath"></param>
        private static void LogDeleteDirectory(string directoryPath)
        {
            try
            {
                if (!Directory.Exists(directoryPath))
                {
                    // 目录已经不存在，无需登记
                    return;
                }

                DirectoryInfo directoryInfo = new DirectoryInfo(directoryPath);
                DirectoryInfo parentInfo = directoryInfo.Parent;
                if (parentInfo == null)
                {
                    return;
                }

                string fileName = string.Concat(FAIL_DELETE_DIRECTORY_LOG_PREFIX, directoryInfo.Name);
                Logger.InfoFormat("Log Delete Failure Directory: {0}", directoryPath);
                File.WriteAllText(Path.Combine(parentInfo.FullName, fileName), string.Empty);
            }
            catch(Exception ex)
            {
                Logger.Warn(string.Format("Fail To Log Delete Failure Directory: {0}", directoryPath), ex);
            }
        }

        /// <summary>
        /// 清除删除失败目录的登记标记
        /// </summary>
        /// <param name="directoryPath"></param>
        private static void ClearDeleteDirectoryLog(string directoryPath)
        {
            try
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(directoryPath);
                DirectoryInfo parentInfo = directoryInfo.Parent;
                if (parentInfo == null)
                {
                    return;
                }

                string fileName = string.Concat(FAIL_DELETE_DIRECTORY_LOG_PREFIX, directoryInfo.Name);
                string filePath = Path.Combine(parentInfo.FullName, fileName);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch(Exception ex)
            {
                Logger.Warn(string.Format("Fail To Clear Delete Failure Directory Log: {0}", directoryPath), ex);
            }
        }

        /// <summary>
        /// 移除废弃目录的登记标记
        /// </summary>
        /// <param name="filePath"></param>
        private static void RemoveFailureLog(string filePath)
        {
            try
            {
                File.Delete(filePath);
            }
            catch(Exception ex)
            {
                Logger.Warn(string.Format("Fail To Remove Failure Log: {0}", filePath), ex);
            }
        }

        /// <summary>
        /// 重新删除之前删除失败的目录
        /// </summary>
        /// <param name="rootPath"></param>
        private static void RedeleteFailures(string rootPath)
        {
            const string pattern = FAIL_DELETE_DIRECTORY_LOG_PREFIX + "*";
            foreach(string filePath in Directory.GetFiles(rootPath, pattern, SearchOption.TopDirectoryOnly))
            {
                string fileName = Path.GetFileName(filePath);
                if (string.IsNullOrEmpty(fileName) || fileName.Length <= FAIL_DELETE_DIRECTORY_LOG_PREFIX.Length)
                {
                    continue;
                }

                string directoryPath = Path.Combine(rootPath, fileName.Substring(FAIL_DELETE_DIRECTORY_LOG_PREFIX.Length));
                try
                {
                    if (!Directory.Exists(directoryPath))
                    {
                        // 目录已经不存在（可能已被其它清理流程删除），移除登记标记即可
                        RemoveFailureLog(filePath);
                        Logger.InfoFormat("Redeleted Directory (Already Not Exists): {0}", directoryPath);
                        continue;
                    }

                    Logger.InfoFormat("Redeleting Directory: {0}", directoryPath);
                    Directory.Delete(directoryPath, true);
                    RemoveFailureLog(filePath);
                    Logger.InfoFormat("Redeleted Directory: {0}", directoryPath);
                }
                catch(DirectoryNotFoundException)
                {
                    // 并发清理时目录可能已经被其它流程删除，移除登记标记即可
                    RemoveFailureLog(filePath);
                    Logger.InfoFormat("Redeleted Directory (Already Not Exists): {0}", directoryPath);
                }
                catch(Exception ex)
                {
                    // 废弃目录清理失败不算严重错误，仅记录警告并保留登记标记，等待下次重试
                    Logger.Warn(String.Format("Fail To Redelete Directory : {0}", directoryPath), ex);
                }
            }
        }

        #region 内嵌类 - 加载项哈希值计算器

        /// <summary>
        /// 加载项哈希值计算器
        /// </summary>
        private sealed class LoadingHashCalculator
        {
            private readonly List<string> filePaths;
            private readonly KernelLoading loading;

            /// <summary>
            /// 加载项哈希值计算器
            /// </summary>
            /// <param name="addinSources"></param>
            /// <param name="loading"></param>
            public LoadingHashCalculator(IEnumerable<AddinSourceProperty> addinSources, KernelLoading loading)
            {
                this.loading = loading;

                filePaths = new List<string>();

                // 加入默认目录下的所有文件
                filePaths.AddRange(Directory.GetFiles(Util.GetKernelAssemblyDirectory()));

                // 加入插件源下的符合条件的插件文件
                if (addinSources != null)
                {
                    foreach (AddinSourceProperty addinSource in addinSources)
                    {
                        if (Directory.Exists(addinSource.GetDirectoryFullPath()))
                        {
                            filePaths.AddRange(Directory.GetFiles(addinSource.GetDirectoryFullPath()));
                        }
                    }
                }

                filePaths.Sort();
            }

            /// <summary>
            /// 计算Hash值
            /// </summary>
            /// <returns></returns>
            public string Calculate()
            {
                StringBuilder builder = new StringBuilder();
                DateTime maxDateTime = DateTime.MinValue;
                foreach (string fileName in filePaths)
                {
                    FileInfo fileInfo = new FileInfo(fileName);
                    builder.Append(fileName)
                        .Append(", ").Append(Plain.Serialize(fileInfo.CreationTime))
                        .Append(", ").Append(Plain.Serialize(fileInfo.LastWriteTime))
                        .AppendLine();
                    maxDateTime = DateTimeUtil.Max(maxDateTime, fileInfo.CreationTime);
                    maxDateTime = DateTimeUtil.Max(maxDateTime, fileInfo.LastWriteTime);
                }
                builder.AppendLine(loading.Serialize());
                string hash = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, builder.ToString());
                hash = hash.Substring(0, 5) + hash.Substring(hash.Length - 5);
                return maxDateTime.ToString("yyyyMMddHHmmssfff") + "_" + hash;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static KernelProperties Create()
        {
            return new KernelProperties(EaConfigurationSection.GetCurrent());
        }

        #region 清理历史目录

        /// <summary>
        /// 清理历史目录
        /// </summary>
        internal void ClearHistoricalDir()
        {
            try
            {
                foreach (string directoryPath in Directory.GetDirectories(eraConfigDirectoryRoot, "*_*", SearchOption.TopDirectoryOnly))
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(directoryPath);
                    string[] parts = directoryInfo.Name.Split('_');
                    try
                    {
                        long era = long.Parse(parts[0]);
                        // 纪元小于当前纪元60分钟以上，执行清理（间隔60分钟是防止内核多次切换，被切换的内核正在执行回收）
                        if (era < EraManager.Ticks && new TimeSpan(EraManager.Ticks - era).TotalMinutes > 60)
                        {
                            DeleteIgnoreIoException(directoryPath);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn($"Invalid EraConfigDirectory: {directoryPath}.", ex);
                    }
                }
            }
            catch (Exception ex)
            {
                // 删除纪元配置目录时发生错误
                Logger.Warn("Delete EraConfigDirectory Failed.", ex);
            }

            try
            {
                foreach (string directoryPath in Directory.GetDirectories(eraConfigAddinsDirectoryRoot, "*_*#*_*", SearchOption.TopDirectoryOnly))
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(directoryPath);
                    string[] parts = directoryInfo.Name.Split('_');
                    try
                    {
                        long era = long.Parse(parts[0]);
                        // 纪元小于当前纪元60分钟以上，执行清理（间隔60分钟是防止内核多次切换，被切换的内核正在执行回收）
                        if (era < EraManager.Ticks && new TimeSpan(EraManager.Ticks - era).TotalMinutes > 60)
                        {
                            DeleteIgnoreIoException(directoryPath);
                        }
                    }
                    catch(Exception ex)
                    {
                        Logger.Warn($"Invalid EraConfigAddinsDirectory: {directoryPath}.", ex);
                    }
                }
            }
            catch (Exception ex)
            {
                // 删除纪元配置插件目录时发生错误
                Logger.Warn("Delete EraConfigAddinsDirectory Failed.", ex);
            }

        }

        #endregion
    }
}