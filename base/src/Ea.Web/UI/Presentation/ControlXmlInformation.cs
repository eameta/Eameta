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
using System.Diagnostics;
using System.Text;
using Ea.Xml;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ControlXmlInformation
    {
        private static readonly Type ChildrenAttributeType = typeof (ChildrenAttribute);

        private readonly Dictionary<string, bool> repeatables = new Dictionary<string, bool>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="type"></param>
        internal ControlXmlInformation(Kernel kernel, Type type)
        {
            object[] classChildrenAttrs = type.GetCustomAttributes(ChildrenAttributeType, true);
            if (classChildrenAttrs.Length > 0)
            {
                foreach (ChildrenAttribute attr in classChildrenAttrs)
                {
                    if (attr.Repeatable)
                    {
                        repeatables.Add(nameof(Control.Controls), true);
                        break;
                    }
                }
            }
            else
            {
                XmlClass xmlClass = XmlClass.GetPool(kernel).Get(type);
                if (xmlClass.Properties.HasEnumerable)
                {
                    IEnumerator<XmlEnumerableProperty> enumerableEnumerator = xmlClass.Properties.GetEnumerableEnumerator();
                    enumerableEnumerator.Reset();
                    while (enumerableEnumerator.MoveNext())
                    {
                        XmlEnumerableProperty property = enumerableEnumerator.Current;
                        Debug.Assert(property != null);
                        object[] propertChildrenAttrs = property.PropertyInfo.GetCustomAttributes(ChildrenAttributeType, false);
                        if (propertChildrenAttrs.Length <= 0)
                        {
                            continue;
                        }

                        foreach (ChildrenAttribute attr in propertChildrenAttrs)
                        {
                            if (attr.Repeatable)
                            {
                                repeatables.Add(property.Name, true);
                                break;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        internal bool IsRepeatable(string propertyName)
        {
            Debug.Assert(propertyName != null);
            return repeatables.ContainsKey(propertyName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static ControlXmlInformationPool GetPool(Kernel kernel)
        {
            Debug.Assert(kernel != null);
            return kernel.ObjectPool.GetSingleton<ControlXmlInformationPool>(delegate { return new ControlXmlInformationPool(kernel); });
        }
    }
}
