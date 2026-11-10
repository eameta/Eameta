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
using System.Threading;

namespace Ea.Logging
{
    /// <summary>
    /// 审核日志异常诊断：仅在检测到异常条件时写入，正常路径不产生 IO。
    /// </summary>
    public static class AuditDiagnose
    {
        private const string FILE_NAME = "audit-diagnose.txt";
        private const long MAX_FILE_SIZE = 2L * 1024 * 1024;
        private const int MAX_BACKUPS = 3;

        private static readonly object sync = new object();

        /// <summary>
        /// 写入一条诊断
        /// </summary>
        /// <param name="source"></param>
        /// <param name="message"></param>
        public static void Write(string source, string message)
        {
            try
            {
                string directory = EaConfigurationSection.GetCurrent().Log.GetDirectoryFullPath();
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, FILE_NAME);
                lock (sync)
                {
                    Roll(path);
                    File.AppendAllText(path,
                        $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{Thread.CurrentThread.ManagedThreadId}] {source} {message}{Environment.NewLine}",
                        Encoding.UTF8);
                }
            }
            catch
            {
                // 诊断写入失败不影响主流程
            }
        }

        /// <summary>
        /// 按大小轮转
        /// </summary>
        /// <param name="path"></param>
        private static void Roll(string path)
        {
            FileInfo info = new FileInfo(path);
            if (!info.Exists || info.Length < MAX_FILE_SIZE)
            {
                return;
            }

            string oldest = path + "." + MAX_BACKUPS;
            if (File.Exists(oldest))
            {
                File.Delete(oldest);
            }

            for (int i = MAX_BACKUPS - 1; i >= 1; i--)
            {
                string source = path + "." + i;
                string target = path + "." + (i + 1);
                if (File.Exists(target))
                {
                    File.Delete(target);
                }
                if (File.Exists(source))
                {
                    File.Move(source, target);
                }
            }

            File.Move(path, path + ".1");
        }
    }
}
