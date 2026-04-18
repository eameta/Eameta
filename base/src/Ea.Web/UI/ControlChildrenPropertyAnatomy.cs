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
using System.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ControlChildrenPropertyAnatomy
    {
        private readonly ControlAnatomy controlAnatomy;
        private readonly XmlEnumerableProperty property;
        private readonly IList<ControlTypeDescription> childTypes;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controlAnatomy"></param>
        /// <param name="property"></param>
        internal ControlChildrenPropertyAnatomy(ControlAnatomy controlAnatomy, XmlEnumerableProperty property)
        {
            this.controlAnatomy = controlAnatomy;
            this.property = property;

            object[] childrenAttrs = property.PropertyInfo.GetCustomAttributes(typeof(ChildrenAttribute), false); // 属性上特征的不继承，类型上特征的继承
            if (childrenAttrs.Length > 0)
            {
                childTypes = new List<ControlTypeDescription>();
                foreach (ChildrenAttribute attr in childrenAttrs)
                {
                    if (attr.IsDefault)
                    {
                        IsDefault = true;
                    }
                    if(attr.Type == null)
                    {
                        childTypes = null;
                        break;
                    }
                    childTypes.Add(new ControlTypeDescription(attr.Type, attr.Inherited));
                }
                if (childTypes != null)
                {
                    childTypes = ((List<ControlTypeDescription>) childTypes).AsReadOnly();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlEnumerableProperty Property
        {
            get { return property; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string GetDisplayName(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.Resource.GetPropertyString(controlAnatomy.Type, property.Name) ?? property.Name;
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<ControlTypeDescription> ChildTypes
        {
            get { return childTypes; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsDefault
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="targetType"></param>
        /// <returns></returns>
        internal bool IsMatch(Kernel kernel, Type targetType)
        {
            if (childTypes != null)
            {
                foreach (ControlTypeDescription ctd in childTypes)
                {
                    if (ctd.IsMatch(targetType))
                    {
                        return true;
                    }
                }
                return false;
            }
            return !ControlAnatomy.GetPool(kernel).Get(targetType).HasSpecialParent;
        }
    }
}
