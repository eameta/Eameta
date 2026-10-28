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

using Ea.Data.Properties;
using System;
using System.Runtime.Serialization;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 数据库连接异常
    /// </summary>
    [Serializable]
    public class ConnectionException : QueryException
    {
        private readonly string connectionString;

        /// <summary>
        /// 数据库连接异常
        /// </summary>
        public ConnectionException()
        {
        }

        /// <summary>
        /// 数据库连接异常
        /// </summary>
        /// <param name="message"></param>
        public ConnectionException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// 数据库连接异常
        /// </summary>
        /// <param name="innerException"></param>
        public ConnectionException(Exception innerException)
            : base(innerException.Message, innerException)
        {
        }

        /// <summary>
        /// 数据库连接异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ConnectionException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// 数据库连接异常
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        /// <param name="connectionString"></param>
        public ConnectionException(string message, Exception inner, string connectionString)
            : base(message, inner)
        {
            this.connectionString = connectionString;
        }
        
        /// <summary>
        /// 数据库连接异常
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected ConnectionException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 连接字符串
        /// </summary>
        public string ConnectionString
        {
            get { return connectionString; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="connectingString"></param>
        /// <returns></returns>
        internal static EaException CreateOpen(Exception ex, DatabaseConnectionString connectingString)
        {
            if (connectingString.GetIsNull())
            {
                return new ConnectionNullException(Resources.Ex_Ea_Data_Engine_ConnectionNullException, ex);
            }
            else
            {
                return new ConnectionException(Resources.Ex_Ea_Data_Engine_DaoFactoryImpl_OpenFail, ex, connectingString.GetValue());
            }
        }
    }
}