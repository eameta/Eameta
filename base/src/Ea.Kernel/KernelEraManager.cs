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
using System.Globalization;
using System.IO;
using System.Reflection;

namespace Ea
{
    /// <summary>
    /// 内核纪元管理器，存放启动平台启动纪元时间，
    /// 通过改变该纪元标识文本，就可以刷新重启平台，彻底摆脱平台旧缓存数据的干扰。
    /// </summary>
    internal sealed class KernelEraManager
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /*
         * 管理器在设计上需要注意文件访问并发冲突的问题
         */
        private readonly string directoryPath;
        private string filePath;
        private long ticks;
        private string key;
        //private string friendlyKey;
        private DateTime dateTime;

        private string eachFileName;

        /// <summary>
        /// 内核纪元管理器
        /// </summary>
        /// <param name="properties"></param>
        public KernelEraManager(KernelProperties properties)
        {
            directoryPath = Path.Combine(properties.RunDirectory, "era");
            Util.EnsureDirectory(directoryPath, false);
            Initialize(properties.StartingTime);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startingTime"></param>
        private void Initialize(DateTimeOffset startingTime)
        {
            FileInfo fileInfo = FindLatest() ?? Create(KernelStatus.Initial, startingTime);
            filePath = fileInfo.FullName;
            key = Path.GetFileNameWithoutExtension(fileInfo.Name);
            ticks = long.Parse(key ?? "0");
            dateTime = new DateTime(ticks);

            eachFileName = Path.Combine(directoryPath, ticks + ".each." + startingTime.Ticks);
            File.WriteAllText(eachFileName, startingTime.ToString("yyyy-MM-dd HH:mm:ss,fff"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <param name="startingTime"></param>
        private FileInfo Create(KernelStatus status, DateTimeOffset startingTime)
        {
            string fileName = Path.Combine(directoryPath, startingTime.Ticks + ".ticks");
            File.WriteAllText(fileName, status.ToString());
            return new FileInfo(fileName);
        }

        /// <summary>
        /// 
        /// </summary>
        public long Ticks
        {
            get { return ticks; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Key
        {
            get { return key; }
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTime DateTime
        {
            get { return dateTime; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal void NewEra()
        {
            DateTime now = DateTimeUtil.PreciseNow();
            string fileName = Path.Combine(directoryPath, now.Ticks + ".ticks");
            File.WriteAllText(fileName, KernelStatus.Initial.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal bool IsOld()
        {
            try
            {
                FileInfo latest = FindLatest();
                if (latest == null)
                {
                    return false;
                }

                long latestTicks = long.Parse(Path.GetFileNameWithoutExtension(latest.Name) ?? "0");
                return latestTicks > ticks;
            }
            catch(Exception ex)
            {
                Logger.Error("Invoke IsOld() Failed.", ex);
                return false;
            }
        }

        /// <summary>
        /// 获取该目录下最近的一个标识的文件信息
        /// </summary>
        /// <returns></returns>
        private FileInfo FindLatest()
        {
            try
            {
                string[] fileNames = Directory.GetFiles(directoryPath, "*.ticks");
                if (fileNames.Length == 0)
                {
                    return null;
                }

                long latestTicks = 0;
                string latestFileName = null;
                foreach (string fileName in fileNames)
                {
                    string ticksString = Path.GetFileNameWithoutExtension(fileName);
                    if (String.IsNullOrEmpty(ticksString))
                    {
                        continue;
                    }

                    long _ticks = long.Parse(ticksString);
                    if (_ticks <= latestTicks)
                    {
                        continue;
                    }

                    latestTicks = _ticks;
                    latestFileName = fileName;
                }

                return latestFileName == null ? null : new FileInfo(latestFileName);
            }
            catch(Exception ex)
            {
                Logger.Error("Invoke FindLatest() Failed.", ex);
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="deleteEra"></param>
        internal void Dispose(bool deleteEra)
        {
            if (eachFileName != null && File.Exists(eachFileName))
            {
                try
                {
                    File.Delete(eachFileName);
                }
                catch (IOException)
                {
                    // 忽略IO异常
                }
            }

            if (deleteEra)
            {
                try
                {
                    File.Delete(filePath);
                }
                catch (IOException)
                {
                    // 忽略IO异常
                }
            }
        }
    }
}