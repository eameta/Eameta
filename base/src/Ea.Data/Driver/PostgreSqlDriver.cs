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

using Ea.Data.Engine;
using Ea.Data.Primitive;
using Ea.Data.Schema;
using Ea.Data.SqlCommand;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 支持 PostgreSQL 
    /// </summary>
    internal class PostgreSqlDriver : AbstractPostgreSqlDriver
    {
        /// <summary>
        /// 创建 <see cref="PostgreSqlDriver"/> 对象的新实例。
        /// </summary>
        internal PostgreSqlDriver(): base("Npgsql", "Npgsql.NpgsqlConnection", "Npgsql.NpgsqlCommand")
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="outputFilePath"></param>
        /// <exception cref="Exception"></exception>
        public override void BackupDatabase(IDao dao, string userName, string password, string outputFilePath)
        {
            string databaseName = dao.Connection.Database;

            var processStartInfo = new ProcessStartInfo
            {
                FileName = "pg_dump",
                Arguments = $"-U {userName} -W -F c -b -v -f \"{outputFilePath}\" {databaseName}",
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (var process = Process.Start(processStartInfo))
            {
                process.StandardInput.WriteLine(password); // 发送密码给pg_dump  
                process.StandardInput.Close();

                string standardOutput = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                string standardError = process.StandardError.ReadToEnd();

                if (process.ExitCode != 0)
                {
                    throw new Exception($"Failed to backup database. Exit code: {process.ExitCode} {standardError}");
                }
            }
        }
    }
}