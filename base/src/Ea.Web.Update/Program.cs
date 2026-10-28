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

using System.Reflection;
using System.Text;
using System.Xml;

namespace Ea.Web.Update
{
    /// <summary>
    /// 升级程序
    /// </summary>
    public class Program
    {
        /// <summary>
        /// 配置文件
        /// </summary>
        internal const string WEB_CONFIG_NAME = "web.config";

        /// <summary>
        /// 切换至升级程序时给升级程序的信息（升级程序将读取该信息）
        /// </summary>
        private const string SWITCH_TO_UPDATE = "switch-to-update-task.txt";
        /// <summary>
        /// 升级日志目录
        /// </summary>
        const string LOG_DIR_NAME = "switch-to-update-log";
        /// <summary>
        /// 升级日志文件名模版
        /// </summary>
        const string LOG_FILE_NAME = "{0}.txt";

        static string? logFileName;

        /// <summary>
        /// 重启应用程序池标记文件名
        /// </summary>
        const string RESTART_APPPOOL_FLAG_FILE_NAME = "RESTART_APP_POOL.txt";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        public static void Main(string[] args)
        {
            string? webPath;
            string? targetPath;
            try
            {
                Uri uri = new(Assembly.GetExecutingAssembly().Location);
                webPath = Path.GetDirectoryName(uri.LocalPath);
                targetPath = webPath == null ? null : Directory.GetParent(webPath)?.FullName;
                if (webPath == null || targetPath == null)
                {
                    Log("无法获取目标目录！");
                    return;
                }
            }
            catch (Exception ex)
            {
                Log($"发生未知错误：{ex.Message}");
                return;
            }

            // 清理历史日志
            /*
            try
            {
                foreach (FileInfo fileInfo in new DirectoryInfo(webPath).GetFiles(string.Format(LOG_FILE_NAME, "*")))
                {
                    fileInfo.Delete();
                    Log($"清理历史日志：{fileInfo.FullName}。");
                }
            }
            catch(Exception ex)
            {
                Log($"清理历史日志时发生异常：{ex.Message}。");
            }*/

            try
            {
                Do(targetPath);
            }
            catch(Exception ex)
            {
                Log($"执行升级时发生异常：{ex.Message}。");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetPath"></param>
        private static void Do(string targetPath)
        {
            if (File.Exists(logFileName))
            {
                File.Delete(logFileName);
            }

            string unzipPath = File.ReadAllText(SWITCH_TO_UPDATE);

            string sourceWebPath = Path.Combine(unzipPath, "web");
            string targetWebPath = Path.Combine(targetPath, "web");
            string targetRobotsTxtFilePath = Path.Combine(Path.Combine(targetWebPath, "wwwroot"), "robots.txt");
            bool hasRobotsTxt = File.Exists(targetRobotsTxtFilePath);

            try
            {
                // 处理文件复制
                try
                {
                    Log("开始复制主程序文件");
                    CopyFilesTo(sourceWebPath, targetWebPath, null);
                    Log("结束复制主程序文件");
                }
                finally
                {
                    // 确保删除robots.txt
                    if (!hasRobotsTxt && File.Exists(targetRobotsTxtFilePath))
                    {
                        File.Delete(targetRobotsTxtFilePath);
                    }
                }

                string sourceAddinsPath = Path.Combine(unzipPath, "addins");
                string targetAddinsPath = Path.Combine(targetPath, "addins");
                Log("开始复制插件文件");
                CopyFilesTo(sourceAddinsPath, targetAddinsPath, null);
                Log("结束复制插件文件");
            }
            catch(Exception ex)
            {
                // 写入重启应用程序池的标记文件，通知应用管理中心重启应用程序池
                File.WriteAllText(RESTART_APPPOOL_FLAG_FILE_NAME, ex.Message);
                // 继续抛出错误，中止运行库升级，等待应用管理中心重启应用程序池
                throw;
            }

            // 恢复web.config
            Log("开始恢复web.config");
            try
            {
                RecoverWebConfig();
            }
            catch (Exception ex)
            {
                Log(ex.ToString());
            }
            Log("结束恢复web.config");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <param name="targetDirectory"></param>
        /// <param name="relativePath"></param>
        private static void CopyFilesTo(string sourceDirectory, string? targetDirectory, string? relativePath)
        {
            if (targetDirectory == null)
            {
                throw new ArgumentNullException(nameof(targetDirectory));
            }

            DirectoryInfo sourceDirectoryInfo = new DirectoryInfo(sourceDirectory);
            foreach (DirectoryInfo sourceSubDir in sourceDirectoryInfo.GetDirectories())
            {
                CopyFilesTo(sourceSubDir.FullName, targetDirectory, PathCombine(relativePath, sourceSubDir.Name));
            }

            string targetBaseDirectory = PathCombine(targetDirectory, relativePath);
            if (!Directory.Exists(targetBaseDirectory))
            {
                Directory.CreateDirectory(targetBaseDirectory);
            }

            foreach (FileInfo sourceFileInfo in sourceDirectoryInfo.GetFiles())
            {
                string targetFilePath = Path.Combine(targetBaseDirectory, sourceFileInfo.Name);
                MoveFile(sourceFileInfo, targetFilePath);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourceFileInfo"></param>
        /// <param name="targetFilePath"></param>
        private static void MoveFile(FileInfo sourceFileInfo, string targetFilePath)
        {
            try
            {
                Log($"开始移动{sourceFileInfo.FullName}到{targetFilePath}");
                File.Move(sourceFileInfo.FullName, targetFilePath, true);
                Log($"结束移动{sourceFileInfo.FullName}到{targetFilePath}");
            }
            catch (Exception ex)
            {
                // 记录错误
                // 比如：移动System.Text.Encoding.CodePages.dll文件时，报异常：System.UnauthorizedAccessException: Access to the path is denied.
                File.WriteAllText(sourceFileInfo.FullName + ".txt", ex.Message);
                Log($"移动文件发生异常（从{sourceFileInfo.FullName}到{targetFilePath}）：{ex.GetType().FullName} {ex.Message}");
                // 发生错误就中断，避免升级不彻底
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path1"></param>
        /// <param name="path2"></param>
        /// <returns></returns>
        private static string PathCombine(string? path1, string? path2)
        {
            if (string.IsNullOrEmpty(path1))
            {
                return path2??string.Empty;
            }
            else if (string.IsNullOrEmpty(path2))
            {
                return path1;
            }
            return Path.Combine(path1, path2);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        private static void Log(string message)
        {
            StringBuilder builder = new StringBuilder()
                .Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                .Append("\t")
                .Append(message)
                .AppendLine();

            string logDirPath = Path.Combine(Directory.GetCurrentDirectory(), LOG_DIR_NAME);
            if (!Directory.Exists(logDirPath))
            {
                Directory.CreateDirectory(logDirPath);
            }

            if (logFileName == null)
            {
                logFileName = Path.Combine(logDirPath, string.Format(LOG_FILE_NAME, DateTime.Now.ToString("yyMMddTHHmmss")));
            }

            File.AppendAllText(logFileName, builder.ToString());
        }

        /// <summary>
        /// 恢复web.config
        /// </summary>
        private static void RecoverWebConfig()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(WEB_CONFIG_NAME);

            XmlElement? aspNetCore = xmlDoc.SelectSingleNode("configuration/location/system.webServer/aspNetCore") as XmlElement;
            if (aspNetCore == null)
            {
                // 调整web.config文件失败
                Log("调整web.config文件失败");
                return;
            }

            XmlAttribute? argumentsAttr = aspNetCore.Attributes["arguments"];
            if (argumentsAttr == null)
            {
                argumentsAttr = xmlDoc.CreateAttribute("arguments");
                aspNetCore.Attributes.Append(argumentsAttr);
            }
            argumentsAttr.Value = @".\Ea.Web.dll";

            xmlDoc.Save(WEB_CONFIG_NAME);
        }
    }
}
