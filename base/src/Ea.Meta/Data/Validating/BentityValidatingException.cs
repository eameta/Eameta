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
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Validating
{
    /// <summary>
    /// 表验证异常
    /// </summary>
    [Serializable]
    public class BentityValidatingException : ValidatingException
    {
        private readonly string key;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="dataKey"></param>
        private BentityValidatingException(string message, DataKey dataKey) : base(message)
        {
            DataKey = dataKey;
            key = dataKey.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="dataKey"></param>
        /// <param name="bfieldName"></param>
        private BentityValidatingException(string message, DataKey dataKey, string bfieldName) : base(message)
        {
            DataKey = dataKey;
            BfieldName = bfieldName;
            key = BuildKey(dataKey, bfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="dataKey"></param>
        /// <param name="bfieldName"></param>
        /// <param name="innerException"></param>
        public BentityValidatingException(string message, DataKey dataKey, string bfieldName, Exception innerException)
            : base(message, innerException)
        {
            DataKey = dataKey;
            BfieldName = bfieldName;
            key = BuildKey(dataKey, bfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected BentityValidatingException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 数据标识
        /// </summary>
        public DataKey DataKey
        {
            get;
            private set;
        }

        /// <summary>
        /// 字段名
        /// </summary>
        public string BfieldName
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override string Key => key;

        /// <summary>
        /// 
        /// </summary>
        public override string[] OtherKeys => new string[] { DataKey.ToString() };

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="message"></param>
        /// <param name="dataKey"></param>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        private static string BuildApplicationMessage(IRunningContext runningContext, string message, DataKey dataKey, string bfieldName)
        {
            Bentity bentity = runningContext.Service<IBentityService>().Get(dataKey.EntitySn);
            if (string.IsNullOrEmpty(bfieldName))
            {
                return $"【{bentity.DisplayName.Get(runningContext) ?? bentity.EntityName}】{message}";
            }
            else
            {
                Bfield bfield = bentity.Get(bfieldName);
                return String.Format("【{0}/{1}】{2}",
                    bfield.Parent.DisplayName.Get(runningContext) ?? bfield.Parent.EntityName,
                    bfield.DisplayName.Get(runningContext) ?? bfield.Name,
                    message);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public static string BuildKey(DataKey dataKey, string bfieldName)
        {
            return String.Format("{0}.{1}", dataKey, bfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="message"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public static BentityValidatingException Create(IRunningContext runningContext, string message, DataKey dataKey)
        {
            return new BentityValidatingException(BuildApplicationMessage(runningContext, message, dataKey, null), dataKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="message"></param>
        /// <param name="dataKey"></param>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public static BentityValidatingException Create(IRunningContext runningContext, string message, DataKey dataKey, string bfieldName)
        {
            return new BentityValidatingException(BuildApplicationMessage(runningContext, message, dataKey, bfieldName), dataKey, bfieldName);
        }
    }
}
