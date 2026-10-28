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
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 
    /// </summary>
    public class MsSqlConnectionString : AbstractConnectionString
    {
        /// <summary>
        /// 
        /// </summary>
        public override DatabaseType DatabaseType => DatabaseType.MsSql;

        /// <summary>
        /// 
        /// </summary>
        public override int Port
        {
            get;
            set;
        } = 1433;

        /// <summary>
        /// 
        /// </summary>
        public override int PortDefault => 1433;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyValues"></param>
        protected override void LoadImpl(NameValueCollection keyValues)
        {
            if (keyValues[nameof(Server)] != null)
            {
                Server = keyValues[nameof(Server)];
                keyValues.Remove(nameof(Server));
            }

            const string UserIdName = "User Id";
            if (keyValues[UserIdName] != null)
            {
                UserId = keyValues[UserIdName];
                keyValues.Remove(UserIdName);
            }

            if (keyValues[nameof(Password)] != null)
            {
                Password = keyValues[nameof(Password)];
                keyValues.Remove(nameof(Password));
            }

            const string DatabaseName2 = "Initial Catalog";
            if (keyValues[nameof(Database)] != null)
            {
                Database = keyValues[nameof(Database)];
                keyValues.Remove(nameof(Database));
            }
            else if (keyValues[DatabaseName2] != null)
            {
                Database = keyValues[DatabaseName2];
                keyValues.Remove(DatabaseName2);
            }

            const string CommandTimeoutName = "CommandTimeout";
            if (!string.IsNullOrEmpty(keyValues[CommandTimeoutName]))
            {
                ConnectionTimeout = int.Parse(keyValues[CommandTimeoutName]);
                keyValues.Remove(CommandTimeoutName);
            }

            const string ConnectionTimeoutName = "Timeout";
            const string ConnectionTimeoutName2 = "Connection Timeout";
            if (!string.IsNullOrEmpty(keyValues[ConnectionTimeoutName]))
            {
                ConnectionTimeout = int.Parse(keyValues[ConnectionTimeoutName]);
                keyValues.Remove(ConnectionTimeoutName);
            }
            else if (!string.IsNullOrEmpty(keyValues[ConnectionTimeoutName2]))
            {
                ConnectionTimeout = int.Parse(keyValues[ConnectionTimeoutName2]);
                keyValues.Remove(ConnectionTimeoutName2);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="withUserId"></param>
        /// <param name="withPassword"></param>
        /// <returns></returns>
        protected override string ToString(StringBuilder builder, bool withUserId, bool withPassword)
        {
            if (Port > 0 && Port != 1433)
            {
                builder.AppendFormat("Server={0},{1};", Server, Port);
            }
            else
            {
                builder.AppendFormat("Server={0};", Server);
            }

            if (withUserId)
            {
                builder.AppendFormat("User Id={0};", UserId);
            }
            if (withPassword)
            {
                builder.AppendFormat("Password={0};", Password);
            }
            builder.AppendFormat("Database={0};", Database);
            if (CommandTimeout > 0)
            {
                builder.AppendFormat("CommandTimeout={0};", CommandTimeout);
            }
            if (ConnectionTimeout > 0)
            {
                builder.AppendFormat("Timeout={0};", ConnectionTimeout);
            }
            return builder.ToString();
        }
    }
}
