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
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractConnectionString
    {
        /// <summary>
        /// 
        /// </summary>
        public abstract DatabaseType DatabaseType
        {
            get;
        }

        /// <summary>
        /// 服务器
        /// </summary>
        public string Server
        {
            get;
            set;
        }

        /// <summary>
        /// 端口
        /// </summary>
        public virtual int Port
        {
            get;
            set;
        }

        /// <summary>
        /// 默认端口
        /// </summary>
        public abstract int PortDefault
        {
            get;
        }

        /// <summary>
        /// 数据库名
        /// </summary>
        public string Database
        {
            get;
            set;
        }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserId
        {
            get;
            set;
        }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password
        {
            get;
            set;
        }

        #region SSL相关

        /// <summary>
        /// 
        /// </summary>
        public string SslMode
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SslRootCertificateFile
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SslCertificateFile
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SslKeyFile
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SslPassword
        {
            get;
            set;
        }

        #endregion

        /// <summary>
        /// 连接超时时长
        /// </summary>
        public int ConnectionTimeout
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int CommandTimeout
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Others
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="connectionString"></param>
        public void Load(string connectionString)
        {
            ArgumentValidation.CheckEmpty(nameof(connectionString), connectionString);
            NameValueCollection keyValuePairs = new NameValueCollection(StringComparer.OrdinalIgnoreCase);
            try
            {
                foreach (string keyValueString in connectionString.Split(';'))
                {
                    if (string.IsNullOrWhiteSpace(keyValueString))
                    {
                        continue;
                    }

                    string[] segments = keyValueString.Trim().Split('=');
                    keyValuePairs[segments[0]] = segments[1];
                }
            }
            catch(Exception ex)
            {
                throw new ValidatingException($"数据库连接字符串格式异常！", ex);
            }
            LoadImpl(keyValuePairs);

            if (keyValuePairs.Count > 0)
            {
                StringBuilder othersBuilder = new StringBuilder();
                foreach (string key in keyValuePairs.Keys)
                {
                    othersBuilder.Append(key).Append("=").Append(keyValuePairs[key]).Append(";");
                }
                Others = othersBuilder.ToString();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyValues"></param>
        protected abstract void LoadImpl(NameValueCollection keyValues);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="withUserId"></param>
        /// <param name="withPassword"></param>
        /// <returns></returns>
        public virtual string ToString(bool withUserId, bool withPassword)
        {
            StringBuilder builder = new StringBuilder();
            ToString(builder, withUserId, withPassword);
            if (!string.IsNullOrEmpty(Others))
            {
                builder.Append(Others);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="withUserId"></param>
        /// <param name="withPassword"></param>
        /// <returns></returns>
        protected abstract string ToString(StringBuilder builder, bool withUserId, bool withPassword);

        /// <summary>
        /// 尝试连接
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool TryConnect(IRunningContext runningContext)
        {
            AbstractDriver driver = AbstractDriver.Create(runningContext.Kernel, DatabaseType);
            using (IDbConnection connection = driver.CreateConnection())
            {
                connection.ConnectionString = ToString(true, true);
                connection.Open();
                connection.Close();
            }
            return true;
        }
    }
}
