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
using System.Data;
using System.Text;
using System.Text.Json.Nodes;
using System.Xml;
using Ea.Data.Driver;
using Ea.Data.Engine;
using Ea.Security;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DatabaseConnectionString
    {
        private string value;
        private string debug;

        /// <summary>
        /// 
        /// </summary>
        public DatabaseConnectionString()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isPlain"></param>
        /// <param name="plain"></param>
        /// <param name="protected"></param>
        /// <param name="iv"></param>
        /// <param name="debug"></param>
        public DatabaseConnectionString(bool isPlain, string plain, string @protected, string iv, string debug)
        {
            IsPlain = isPlain;
            Plain = plain;
            Protected = @protected;
            Iv = iv;
            this.debug = debug;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonRoot"></param>
        public DatabaseConnectionString(JsonObject jsonRoot)
        {
            IsPlain = jsonRoot.ContainsKey(nameof(IsPlain)) ? jsonRoot[nameof(IsPlain)].GetValue<bool>() : true;
            Plain = jsonRoot.ContainsKey(nameof(Plain)) ? jsonRoot[nameof(Plain)].GetValue<string>() : null;
            Protected = jsonRoot.ContainsKey(nameof(Protected)) ? jsonRoot[nameof(Protected)].GetValue<string>() : null;
            Iv = jsonRoot.ContainsKey(nameof(Iv)) ? jsonRoot[nameof(Iv)].GetValue<string>() : null;
        }

        /// <summary>
        /// 创建用于调试的连接字符串（即不含密码敏感信息）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string BuildDebug(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            StringBuilder builder = new StringBuilder(value.Length);
            string[] parts = value.Split(';');
            foreach(string part in parts)
            {
                if (string.IsNullOrWhiteSpace(part) 
                    || part.Contains("password=", StringComparison.OrdinalIgnoreCase)
                    || part.Contains("pwd=", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                builder.Append(part).Append(";");
            }
            return builder.ToString();
        }

        /// <summary>
        /// 是否采用直白的连接字符串
        /// </summary>
        public bool IsPlain
        {
            get;
            set;
        }

        /// <summary>
        /// 直白的连接字符串
        /// </summary>
        public string Plain
        {
            get;
            set;
        }

        /// <summary>
        /// 加密连接字符串
        /// </summary>
        public string Protected
        {
            get;
            set;
        }

        /// <summary>
        /// 加密向量
        /// </summary>
        public string Iv
        {
            get;
            set;
        }

        /// <summary>
        /// 当前使用的连接字符串（适用于非加密和加密情况）
        /// </summary>
        public string GetValue()
        {
            if (value == null)
            {
                try
                {
                    value = IsPlain ? Plain : AesCrypt.Decrypt(Iv, Protected);
                }
                catch (Exception ex)
                {
                    value = null;
                    Error = EaException.MessageAndStack(ex);
                }
            }
            return value;
        }

        /// <summary>
        /// 调试信息（即去掉了密码部分的连接字符串）
        /// </summary>
        public string GetDebug()
        {
            if (debug == null)
            {
                debug = BuildDebug(GetValue());
            }
            return debug;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Error
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool GetIsNull()
        {
            return string.IsNullOrEmpty(GetValue());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="plain"></param>
        /// <returns></returns>
        public static DatabaseConnectionString CreatePlain(string plain)
        {
            return new DatabaseConnectionString(true, plain, null, null, null);
        }
    }
}