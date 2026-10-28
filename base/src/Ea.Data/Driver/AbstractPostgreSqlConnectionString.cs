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
    public abstract class AbstractPostgreSqlConnectionString : AbstractConnectionString
    {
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

            if (keyValues[nameof(Port)] != null)
            {
                Port = int.Parse(keyValues[nameof(Port)]);
                keyValues.Remove(nameof(Port));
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

            if (keyValues[nameof(Database)] != null)
            {
                Database = keyValues[nameof(Database)];
                keyValues.Remove(nameof(Database));
            }

            if (keyValues[nameof(SslMode)] != null)
            {
                SslMode = keyValues[nameof(SslMode)];
                keyValues.Remove(nameof(SslMode));
            }

            const string RootCertificateName = "RootCertificate";
            if (keyValues[RootCertificateName] != null)
            {
                SslRootCertificateFile = keyValues[RootCertificateName];
                keyValues.Remove(RootCertificateName);
            }

            const string SslCertificateName = "SslCertificate";
            if (keyValues[SslCertificateName] != null)
            {
                SslCertificateFile = keyValues[SslCertificateName];
                keyValues.Remove(SslCertificateName);
            }

            const string SslKeyName = "SslKey";
            if (keyValues[SslKeyName] != null)
            {
                SslKeyFile = keyValues[SslKeyName];
                keyValues.Remove(SslKeyName);
            }

            if (!string.IsNullOrEmpty(keyValues[nameof(CommandTimeout)]))
            {
                CommandTimeout = int.Parse(keyValues[nameof(CommandTimeout)]);
                keyValues.Remove(nameof(CommandTimeout));
            }

            const string TimeoutName = "Timeout";
            if (!string.IsNullOrEmpty(keyValues[TimeoutName]))
            {
                ConnectionTimeout = int.Parse(keyValues[TimeoutName]);
                keyValues.Remove(TimeoutName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="withUserId"></param>
        /// <param name="withPassword"></param>
        /// <returns></returns>
        protected override string ToString(StringBuilder builder, bool withUserId, bool withPassword)
        {
            builder.AppendFormat("Server={0};", Server)
                .AppendFormat("Port={0};", Port);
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

            if (!string.IsNullOrEmpty(SslMode))
            {
                builder.AppendFormat("SslMode={0};", SslMode)
                    .Append("TrustServerCertificate=true;")
                    .AppendFormat("RootCertificate={0};", SslRootCertificateFile)
                    .AppendFormat("SslCertificate={0};", SslCertificateFile)
                    .AppendFormat("SslKey={0};", SslKeyFile)
                    .AppendFormat("SslPassword={0};", SslPassword);
            }

            return builder.ToString();
        }
    }
}
