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
using Ea.Expressive;
using Ea.Extensive;
using Ea.Xml;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ControlXmlInformationPool
    {
        private readonly Dictionary<Type, ControlXmlInformation> dictionary = new Dictionary<Type, ControlXmlInformation>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal ControlXmlInformationPool(Kernel kernel)
        {
            Expression expression = ExtensionExpression.AttributeSimpleClass(typeof (Control), XmlClass.XmlSerializableAttributeType, false);
            foreach (Type controlType in kernel.Extension.Get(AddinTypes.Web, expression).Types)
            {
                dictionary.Add(controlType, new ControlXmlInformation(kernel, controlType));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controlType"></param>
        /// <returns></returns>
        internal ControlXmlInformation Get(Type controlType)
        {
            Debug.Assert(controlType != null);
            return dictionary[controlType];
        }
    }
}
