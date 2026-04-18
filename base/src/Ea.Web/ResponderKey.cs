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
using Ea.Xml;

namespace Ea.Web
{
    /// <summary>
    /// 响应者完全标识
    /// </summary>
    public struct ResponderKey: IXmlIgnoreDynamic
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly ResponderKey Empty = new ResponderKey(Comb.Empty, Comb.Empty);

        private readonly Comb moldId;
        private readonly Comb responderId;

        /// <summary>
        /// 响应者完全标识
        /// </summary>
        /// <param name="moldId"></param>
        /// <param name="responderId"></param>
        public ResponderKey(Comb moldId, Comb responderId)
        {
            this.moldId = moldId;
            this.responderId = responderId;
        }

        /// <summary>
        /// 模板标识
        /// </summary>
        public Comb MoldId
        {
            get { return moldId; }
        }

        /// <summary>
        /// 响应者标识
        /// </summary>
        public Comb ResponderId
        {
            get { return responderId; }
        }

        /// <summary>
        /// 是否为空
        /// </summary>
        public bool IsEmpty
        {
            get { return moldId == Comb.Empty || responderId == Comb.Empty; }
        }

        /// <summary>
        /// 是否是单模板响应者（单模板响应者的模板标识与响应者标识相同）
        /// </summary>
        public bool IsSingle
        {
            get { return moldId == responderId; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj is null || !(obj is ResponderKey target))
            {
                return false;
            }

            if (moldId == target.moldId && responderId == target.responderId)
            {
                return true;
            }

            return target.IsEmpty && IsEmpty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return moldId.GetHashCode() ^ responderId.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Concat(Plain.Serialize(moldId), Formatter.COMMA, Plain.Serialize(responderId));
        }

        /// <summary>
        /// 重载操作符==
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator ==(ResponderKey op1, ResponderKey op2)
        {
            return op1.Equals(op2);
        }

        /// <summary>
        /// 重载操作符!=
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator !=(ResponderKey op1, ResponderKey op2)
        {
            return !op1.Equals(op2);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static ResponderKey Parse(string text)
        {
            ArgumentValidation.CheckEmpty("text", text);
            return InternalParse(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static ResponderKey InternalParse(string text)
        {
            string[] segmengts = text.Split(Formatter.COMMA_CHAR);
            return new ResponderKey(Plain.DeserializeComb(segmengts[0]), Plain.DeserializeComb(segmengts[1]));
        }

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<ResponderKey>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, ResponderKey value)
            {
                return value.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override ResponderKey Deserialize(Kernel kernel, string text)
            {
                return InternalParse(text);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => IsEmpty;
        }
    }
}