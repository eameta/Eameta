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
using Ea.Data;
using Ea.PlainSerialization;
using Ea.Properties;
using ProtoBuf;

namespace Ea
{
    /// <summary>
    /// 数据键
    /// </summary>
    [ProtoContract]
    [TypeAbbreviation(nameof(DataKey))]
    public struct DataKey
    {
        /// <summary>
        /// 空值
        /// </summary>
        public static readonly DataKey Empty = new DataKey();

        [ProtoMember(1)]
        private readonly int entitySn;
        [ProtoMember(2)]
        private readonly Comb id;

        private string toStringCache;
        private byte[] toByteArrayCache;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="entitySn">实体表编号</param>
        /// <param name="id">id</param>
        public DataKey(int entitySn, Comb id)
        {
            if (entitySn <= 0)
            {
                this.entitySn = 0;
                this.id = Comb.Empty;
            }
            else
            {
                this.entitySn = entitySn;
                this.id = id;
            }

            toStringCache = null;
            toByteArrayCache = null;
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
        public readonly Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 是否为空值（EntitySn或Id任一为空）
        /// </summary>
        public readonly bool IsEmpty
        {
            get { return entitySn == 0 || id.IsEmpty; }
        }

        /// <summary>
        /// 是否EntitySn为空
        /// </summary>
        public readonly bool IsEntityEmpty
        {
            get => entitySn == 0;
        }

        /// <summary>
        /// 是否Id项为空
        /// </summary>
        public readonly bool IsIdEmpty
        {
            get => id.IsEmpty;
        }

        /// <summary>
        /// 重载Equals()
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override readonly bool Equals(object obj)
        {
            if (obj is null || obj is not DataKey dataKey)
            {
                return false;
            }

            return dataKey.entitySn == entitySn && dataKey.id == id;
        }

        /// <summary>
        /// 重载
        /// </summary>
        /// <returns></returns>
        public override readonly int GetHashCode()
        {
            if (entitySn <= 0 || id == Comb.Empty)
            {
                return 0;
            }
            return entitySn.GetHashCode() ^ id.GetHashCode();
        }

        /// <summary>
        /// 重载操作符==
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator ==(DataKey op1, DataKey op2)
        {
            return op1.Equals(op2);
        }

        /// <summary>
        /// 重载操作符!=
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator !=(DataKey op1, DataKey op2)
        {
            return !op1.Equals(op2);
        }

        /// <summary>
        /// 格式：EntitySn.Id
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return toStringCache ??= String.Concat(EntitySn, ".", Plain.Serialize(id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public byte[] ToByteArray()
        {
            if (toByteArrayCache == null)
            {
                byte[] bytes = new byte[20];
                Array.Copy(BitConverter.GetBytes(EntitySn), bytes, 4);
                Array.Copy(Id.ToByteArray(), 0, bytes, 4, 16);
                toByteArrayCache = bytes;
            }
            return toByteArrayCache;
        }

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer: AbstractPlainSerializer<DataKey>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, DataKey value)
            {
                return value.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override DataKey Deserialize(Kernel kernel, string text)
            {
                return Plain.InternalDeserializeDataKey(text);
            }
        }

        #endregion
    }
}