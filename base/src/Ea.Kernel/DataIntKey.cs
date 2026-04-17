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
using Ea.PlainSerialization;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public struct DataIntKey
    {
        private readonly int entitySn;
        private readonly int id;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="entitySn">实体表编号</param>
        /// <param name="id">id</param>
        public DataIntKey(int entitySn, int id)
        {
            this.entitySn = entitySn;
            this.id = id;
        }

        /// <summary>
        /// 实体表编号
        /// </summary>
        public int EntitySn
        {
            get { return entitySn; }
        }

        /// <summary>
        /// 标识
        /// </summary>
        public int Id
        {
            get { return id; }
        }

        /// <summary>
        /// 是否为空（注意：这里不能判断Id值，因为Id的空值并不固定）
        /// </summary>
        public bool IsEmpty
        {
            get => entitySn == 0;
        }

        /// <summary>
        /// 重载Equals()
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj is null || !(obj is DataIntKey))
            {
                return false;
            }

            DataIntKey dataIntKey = (DataIntKey)obj;
            return (dataIntKey.entitySn == entitySn && dataIntKey.id == id);
        }

        /// <summary>
        /// 重载
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return entitySn.GetHashCode() ^ id.GetHashCode();
        }

        /// <summary>
        /// 重载操作符==
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator ==(DataIntKey op1, DataIntKey op2)
        {
            return op1.Equals(op2);
        }

        /// <summary>
        /// 重载操作符!=
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator !=(DataIntKey op1, DataIntKey op2)
        {
            return !op1.Equals(op2);
        }

        /// <summary>
        /// 格式：EntitySn.Id
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return String.Concat(EntitySn, ".", id);
        }

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<DataIntKey>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, DataIntKey value)
            {
                return value.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override DataIntKey Deserialize(Kernel kernel, string text)
            {
                int index = text.IndexOf('.');
                if (index < 0)
                {
                    throw new ArgumentException(Formatter.String(Resources.Ex_Ea_DataIntKey_InvalidFormat, text));
                }
                return new DataIntKey(Plain.DeserializeInt32(text[..index]), Plain.DeserializeInt32(text[(index + 1)..]));
            }
        }

        #endregion
    }
}
