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

using Ea.Xml;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Deployment
{
    /// <summary>
    /// 应用包导入进度
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("de6d6f03-abef-4285-975c-aaca13ef23ff")] //036f6ddeefab8542975caaca13ef23ff
    public sealed class ApplicationPackageImportProgress
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private const string FILE_NAME = "ImportProgress.xml";

        private readonly ConcurrentQueue<string> unreadedLogs = new ConcurrentQueue<string>();
        private string logs = String.Empty;

        /// <summary>
        /// 应用包导入进度
        /// </summary>
        public ApplicationPackageImportProgress()
        {
            StartingTime = DateTimeUtil.PreciseNow();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        public void EnqueueLog(string log)
        {
            TimeSpan timeSpan = DateTimeUtil.PreciseNow() - StartingTime;
            log = String.Format("{0} {1}", Formatter.TimeSecond(timeSpan), log);
            unreadedLogs.Enqueue(log);
            logs += log;
            logs += Environment.NewLine;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        public bool TryDequeueLog(out string log)
        {
            return unreadedLogs.TryDequeue(out log);
        }

        /// <summary>
        /// 起始时间
        /// </summary>
        public DateTime StartingTime
        {
            get;
            set;
        }

        /// <summary>
        /// 是否结束
        /// </summary>
        public bool IsCompleted
        {
            get;
            set;
        }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess
        {
            get;
            set;
        }

        /// <summary>
        /// 日志
        /// </summary>
        [XmlElement(true)]
        public string Logs
        {
            get { return logs; }
            set { logs = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="id"></param>
        internal void WriteToFile(Kernel kernel, Comb id)
        {
            string filePath = GetFilePath(kernel, id);
            FileUtil.MutexWrite(filePath, XmlUtil.Serialize(kernel, this), Encoding.UTF8);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        internal static ApplicationPackageImportProgress ReadFromFile(Kernel kernel, Comb id)
        {
            string filePath = GetFilePath(kernel, id);
            ApplicationPackageImportProgress progress = null;
            FileUtil.Mutex(filePath, () =>
            {
                if (File.Exists(filePath))
                {
                    string xml = File.ReadAllText(filePath);
                    progress = XmlUtil.Deserialize<ApplicationPackageImportProgress>(kernel, xml);
                }
            });
            if (progress != null)
            {
                return progress;
            }
            // 这里不能抛出异常，可能这个时候尚未开始导入
            // 因为导入是异步方式执行的
            Logger.Info($"Cannot found progress file \"{filePath}\".");
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private static string GetFilePath(Kernel kernel, Comb id)
        {
            return Path.Combine(kernel.TempDir.GetDirectoryPath(id), FILE_NAME);
        }
    }
}
