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
    public sealed class MySqlConnectionString : AbstractConnectionString
    {
        /// <summary>
        /// 
        /// </summary>
        public override DatabaseType DatabaseType => DatabaseType.MySql;

        /// <summary>
        /// 
        /// </summary>
        public override int Port
        {
            get;
            set;
        } = 3306;

        /// <summary>
        /// 
        /// </summary>
        public override int PortDefault => 3306;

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

            if (!string.IsNullOrEmpty(keyValues[nameof(Port)]))
            {
                Port = int.Parse(keyValues[nameof(Port)]);
                keyValues.Remove(nameof(Port));
            }

            const string UidName = "Uid";
            if (keyValues[UidName] != null)
            {
                UserId = keyValues[UidName];
                keyValues.Remove(UidName);
            }

            const string PwdName = "Pwd";
            if (keyValues[PwdName] != null)
            {
                Password = keyValues[PwdName];
                keyValues.Remove(PwdName);
            }

            if (keyValues[nameof(Database)] != null)
            {
                Database = keyValues[nameof(Database)];
                keyValues.Remove(nameof(Database));
            }

            const string ConnectionTimeoutName = "Connection Timeout";
            if (!string.IsNullOrEmpty(keyValues[ConnectionTimeoutName]))
            {
                ConnectionTimeout = int.Parse(keyValues[ConnectionTimeoutName]);
                keyValues.Remove(ConnectionTimeoutName);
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
            builder.AppendFormat("Server={0};", Server);

            if (Port > 0 && Port != 3306)
            {
                builder.AppendFormat("Port={0};", Port);
            }

            if (withUserId)
            {
                builder.AppendFormat("Uid={0};", UserId);
            }
            if (withPassword)
            {
                builder.AppendFormat("Pwd={0};", Password);
            }

            builder.AppendFormat("Database={0};", Database);
            if (CommandTimeout > 0)
            {
                builder.AppendFormat("default command timeout={0};", CommandTimeout);
            }
            if (ConnectionTimeout > 0)
            {
                builder.AppendFormat("Connection Timeout={0};", ConnectionTimeout);
            }
            return builder.ToString();
        }
    }
}
