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

namespace Ea
{
    /// <summary>
    /// 元模型标识，可用于查找元模型
    /// </summary>
    public sealed class MetaModelKey
    {
        private readonly string primary;
        private readonly string secondary;
        private readonly bool isDesigning;

        /// <summary>
        /// 元模型标识，可用于查找元模型
        /// </summary>
        /// <param name="primary"></param>
        /// <param name="secondary"></param>
        /// <param name="isDesigning"></param>
        public MetaModelKey(string primary, string secondary, bool isDesigning)
        {
            this.primary = primary;
            this.secondary = secondary;
            this.isDesigning = isDesigning;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Primary
        {
            get { return primary; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Secondary
        {
            get { return secondary; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsDesigning
        {
            get { return isDesigning; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public MetaModelKey ToPrimary()
        {
            return new MetaModelKey(Primary, null, IsDesigning);
        }

        /// <summary>
        /// 去掉设计时标志（比如用于分析依赖时）
        /// </summary>
        /// <returns></returns>
        public MetaModelKey WithoutDesigning()
        {
            return new MetaModelKey(Primary, Secondary, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="includeIsDesigning"></param>
        /// <returns></returns>
        public bool Equals(MetaModelKey target, bool includeIsDesigning)
        {
            if (ReferenceEquals(this, target))
            {
                return true;
            }

            return target.Primary == Primary
                && target.Secondary == Secondary
                && (!includeIsDesigning || target.IsDesigning == IsDesigning);
        }

        /// <summary>
        /// 重载Equals()
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj is null || !(obj is MetaModelKey metaModelKey))
            {
                return false;
            }

            return (metaModelKey.Primary == Primary && metaModelKey.Secondary == Secondary && metaModelKey.IsDesigning == IsDesigning);
        }

        /// <summary>
        /// 重载
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return (string.IsNullOrEmpty(Secondary) ? Primary.GetHashCode() : Primary.GetHashCode() ^ Secondary.GetHashCode()) ^ IsDesigning.GetHashCode();
        }

        /// <summary>
        /// 重载操作符==
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator ==(MetaModelKey op1, MetaModelKey op2)
        {
            return Equals(op1, op2);
        }

        /// <summary>
        /// 重载操作符!=
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator !=(MetaModelKey op1, MetaModelKey op2)
        {
            return !Equals(op1, op2);
        }

        /// <summary>
        /// 格式：Primary\\Secondary
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            if (IsDesigning)
            {
                return string.IsNullOrEmpty(Secondary)
                    ? String.Concat(MetaUtil.PATH_DESIGNING_SYMBOL, Primary)
                    : String.Concat(MetaUtil.PATH_DESIGNING_SYMBOL, Primary, MetaUtil.PATH_SEPARATOR, MetaUtil.PATH_SEPARATOR, Secondary);
            }
            return string.IsNullOrEmpty(Secondary)
                         ? Primary
                         : String.Concat(Primary, MetaUtil.PATH_SEPARATOR, MetaUtil.PATH_SEPARATOR, Secondary);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static MetaModelKey Deserialize(string text)
        {
            bool isDesigning;
            if (text.StartsWith(MetaUtil.PATH_DESIGNING_SYMBOL))
            {
                isDesigning = true;
                text = text.Substring(MetaUtil.PATH_DESIGNING_SYMBOL.Length);
            }
            else
            {
                isDesigning = false;
            }
            int splitterIndex = text.IndexOf(@"\\", StringComparison.InvariantCulture);
            return splitterIndex < 0
                         ? new MetaModelKey(text, null, isDesigning)
                         : new MetaModelKey(text.Substring(0, splitterIndex), text.Substring(splitterIndex + 2), isDesigning);
        }

        #region 简单序列化器

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer: AbstractPlainSerializer<MetaModelKey>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, MetaModelKey value)
            {
                return value.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override MetaModelKey Deserialize(Kernel kernel, string text)
            {
                return MetaModelKey.Deserialize(text);
            }
        }

        #endregion
    }
}
