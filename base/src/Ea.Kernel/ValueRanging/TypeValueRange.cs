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
    [GuidAttribute("a0806e03-df18-4e22-824a-b7d4ac08efd6")] //036e80a018df224e824ab7d4ac08efd6
    public sealed class TypeValueRange: ValueRange
    {
        private Type initial;
        private Type getterType;
        private Type[] items;
        private string[] itemTexts;

        /// <summary>
        /// 初始值
        /// </summary>
        public Type Initial
        {
            get { return initial; }
            set { initial = value; }
        }

        /// <summary>
        /// 可选类型获取器类型，实现<see cref="ITypeValueRangeTypeGetter"/>。
        /// </summary>
        public Type GetterType
        {
            get { return getterType; }
            set { getterType = value; }
        }

        /// <summary>
        /// 选项值
        /// </summary>
        public Type[] Items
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
        public void SetItems(Kernel kernel, ICollection<Type> values)
        {
            if (values == null)
            {
                Items = null;
                ItemTexts = null;
                return;
            }

            Type[] targets = new Type[values.Count];
            string[] targetTexts = new string[values.Count];
            int index = 0;
            foreach(Type value in values)
            {
                targets[index] = value;
                targetTexts[index] = kernel.Resource.GetString(value);
                index++;
            }

            Items = targets;
            ItemTexts = targetTexts;
        }
    }
}
