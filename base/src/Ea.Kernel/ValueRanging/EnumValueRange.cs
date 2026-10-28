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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f17f6e03-d604-4e3b-9ff7-9913f6d8ae84")] //036e7ff104d63b4e9ff79913f6d8ae84
    public sealed class EnumValueRange: ValueRange
    {
        private Type enumType;
        private TypedEnum initial;
        private TypedEnum[] items;
        private string[] itemTexts;

        /// <summary>
        /// 枚举类型
        /// </summary>
        public Type EnumType
        {
            get { return enumType; }
            set { enumType = value; }
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public TypedEnum Initial
        {
            get { return initial; }
            set { initial = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void SetInitial(object value)
        {
            if (value == null)
            {
                Initial = null;
            }
            else
            {
                Initial = new TypedEnum(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public object GetInitial()
        {
            return initial != null ? initial.Value : null;
        }

        /// <summary>
        /// 选项值
        /// </summary>
        public TypedEnum[] Items
        {
            get { return items; }
            set { items = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string[] ItemTexts
        {
            get { return itemTexts; }
            set { itemTexts = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="values"></param>
        public void SetItems(Kernel kernel, ICollection<object> values)
        {
            if (values == null)
            {
                Items = null;
                ItemTexts = null;
                return;
            }

            TypedEnum[] targets = new TypedEnum[values.Count];
            string[] targetTexts = new string[values.Count];
            int index = 0;
            foreach(object value in values)
            {
                targets[index] = new TypedEnum(value);
                targetTexts[index] = kernel.Resource.GetString(value);
                index++;
            }

            Items = targets;
            ItemTexts = targetTexts;
        }
    }
}
