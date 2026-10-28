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
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ControlValuePropertyAnatomy
    {
        private readonly ControlAnatomy controlAnatomy;
        private readonly XmlProperty xmlProperty;
        private readonly Type designerDataType2;
        private readonly Type designerDataType3;
        private readonly Type designerDeclaringType;
        private readonly object designerData1;
        private readonly object designerData2;
        private readonly object designerData3;
        private readonly bool instantSaving;
        private readonly bool individualityProperty;
        readonly bool isAdvanced;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controlAnatomy"></param>
        /// <param name="xmlProperty"></param>
        internal ControlValuePropertyAnatomy(ControlAnatomy controlAnatomy, XmlProperty xmlProperty)
        {
            this.controlAnatomy = controlAnatomy;
            this.xmlProperty = xmlProperty;

            object[] attrs = xmlProperty.PropertyInfo.GetCustomAttributes(typeof (PropertyDesignerAttribute), false);
            if (attrs.Length > 0)
            {
                PropertyDesignerAttribute designerAttribute = (PropertyDesignerAttribute) attrs[0];
                designerDataType2 = designerAttribute.DataType2;
                designerDataType3 = designerAttribute.DataType3;
                designerDeclaringType = designerAttribute.DeclaringType;
                designerData1 = designerAttribute.Data1;
                designerData2 = designerAttribute.Data2;
                designerData3 = designerAttribute.Data3;
                instantSaving = designerAttribute.InstantSaving;
                DesignerIgnoreDynamicPredict = designerAttribute.IgnoreDynamicPredict;
            }
            isAdvanced = xmlProperty.PropertyInfo.GetCustomAttributes(typeof(AdvancedPropertyAttribute), false).Length > 0;
            individualityProperty = xmlProperty.PropertyInfo.GetCustomAttributes(typeof(IndividualityPropertyAttribute), false).Length > 0;
        }

        /// <summary>
        /// 是否是简单属性
        /// </summary>
        public bool IsSimple
        {
            get
            {
                return designerDataType2 == null
                         && designerDeclaringType == null
                         && designerData1 == null
                         && designerData2 == null
                         && designerData3 == null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlProperty XmlProperty
        {
            get { return xmlProperty; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type DesignerDeclaringType
        {
            get { return designerDeclaringType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type DesignerDataType2
        {
            get { return designerDataType2; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type DesignerDataType3
        {
            get { return designerDataType3; }
        }

        /// <summary>
        /// 
        /// </summary>
        public object DesignerData1
        {
            get { return designerData1; }
        }

        /// <summary>
        /// 
        /// </summary>
        public object DesignerData2
        {
            get { return designerData2; }
        }

        /// <summary>
        /// 
        /// </summary>
        public object DesignerData3
        {
            get { return designerData3; }
        }

        /// <summary>
        /// 立即保存（复杂属性弹出编辑，编辑时立即保存）
        /// </summary>
        public bool InstantSaving
        {
            get { return instantSaving; }
        }

        /// <summary>
        /// 仅作为个人设计信息（值来自个人习惯，属性不进入元数据）
        /// </summary>
        public bool IsIndividualityProperty
        {
            get { return individualityProperty; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type DesignerIgnoreDynamicPredict
        {
            get;
            private set;
        }

        /// <summary>
        /// 高级属性
        /// </summary>
        public bool IsAdvanced
        {
            get => isAdvanced;
        }

        /// <summary>
        /// 获取属性对应的接口类型
        /// </summary>
        /// <returns></returns>
        public Type GetInterfaceType()
        {
            Type interfaceType;
            if (controlAnatomy.TryGetPropertyInterface(XmlProperty.Name, out interfaceType))
            {
                return interfaceType;
            }
            return null;
        }
    }
}
