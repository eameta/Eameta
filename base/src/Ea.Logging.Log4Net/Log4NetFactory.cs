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

using System;
using System.IO;
using System.Text;
using log4net;
using log4net.Appender;
using log4net.Config;
using log4net.Repository;
using log4net.Util;

namespace Ea.Logging.Log4Net
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Log4NetFactory : ILoggerFactory
    {
        /// <summary>
        /// 
        /// </summary>
        public Log4NetFactory(): this("log4net.config")
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configFile"></param>
        public Log4NetFactory(string configFile)
        {
            FileInfo fileInfo = GetConfigFile(configFile);
            XmlConfigurator.ConfigureAndWatch(fileInfo);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        ILogger ILoggerFactory.Create(Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }
            ILog log = LogManager.GetLogger(type);
            return new Log4NetLogger(log);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private static FileInfo GetConfigFile(string fileName)
        {
            FileInfo fileInfo;
            if (Path.IsPathRooted(fileName))
            {
                fileInfo = new FileInfo(fileName);
            }
            else
            {
                fileInfo = new FileInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Path.GetFileName(fileName)));
            }
            return fileInfo;
        }

        /// <summary>
        /// 
        /// </summary>
        public void FlushBuffers()
        {
            ILoggerRepository repository = LogManager.GetRepository();
            foreach (IAppender appender in repository.GetAppenders())
            {
                BufferingAppenderSkeleton buffered = appender as BufferingAppenderSkeleton;
                if (buffered != null)
                {
                    buffered.Flush();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            StringBuilder builder = new StringBuilder();
            ILoggerRepository repository = LogManager.GetRepository();

            builder.AppendLine("--------------------")
                .AppendLine("   Repository")
                .AppendLine("--------------------")
                .AppendLine(repository.Name)
                .AppendLine().AppendLine();
            
            builder.AppendLine("--------------------")
                .AppendLine("   Appenders")
                .AppendLine("--------------------");
            foreach (IAppender appender in repository.GetAppenders())
            {
                builder.AppendFormat("{0}: {1}", appender.Name, appender.GetType()).AppendLine();
                builder.AppendLine("======").AppendLine(appender.ToString()).AppendLine();
            }
            builder.AppendLine().AppendLine();

            builder.AppendLine("--------------------")
                .AppendLine("   Loggers")
                .AppendLine("--------------------");
            foreach (log4net.Core.ILogger logger in repository.GetCurrentLoggers())
            {
                builder.AppendFormat("{0}: {1}", logger.Name, logger.GetType()).AppendLine();
            }
            builder.AppendLine().AppendLine();

            builder.AppendLine("--------------------")
                .AppendLine("   ConfigurationMessages")
                .AppendLine("--------------------");
            foreach (LogLog message in repository.ConfigurationMessages)
            {
                builder.Append(message.ToString()).AppendLine();
            }
            builder.AppendLine().AppendLine();

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetBackupFiles()
        {
            return SqliteLogPersistence.GetAllBackupFiles();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetRequestBackupFiles()
        {
            return SqliteRequestPersistence.GetAllBackupFiles();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetPerformanceBackupFiles()
        {
            return SqlitePerformancePersistence.GetAllBackupFiles();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetSqlBackupFiles()
        {
            return SqliteSqlPersistence.GetAllBackupFiles();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogFileInfo[] GetAuditBackupFiles()
        {
            return SqliteAuditPersistence.GetAllBackupFiles();
        }
    }
}