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

using Ea.PlainSerialization;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("08207903-abbd-4c6f-b8be-3acfdb2d4882")] //03792008bdab6f4cb8be3acfdb2d4882
    public sealed class EntityIndexField
    {
        /// <summary>
        /// 字段名
        /// </summary>
        public string FieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 是否降序
        /// </summary>
        public bool IsDesc
        {
            get;
            set;
        }

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<EntityIndexField>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, EntityIndexField value)
            {
                return value.IsDesc ? value.FieldName + " DESC" : value.FieldName;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override EntityIndexField Deserialize(Kernel kernel, string text)
            {
                string[] arguments = text.Split(' ');
                if (arguments.Length == 1)
                {
                    return new EntityIndexField() { FieldName = arguments[0] };
                }
                if (arguments.Length == 2 && arguments[1] == "DESC")
                {
                    return new EntityIndexField() { FieldName = arguments[0], IsDesc = true };
                }

                throw new ArgumentException(text);
            }
        }

        #endregion

    }
}
