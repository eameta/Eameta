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

namespace Ea.Xml
{
    /// <summary>
    /// 动态条件忽略相关属性，需要实现 <see cref="IXmlIgnoreDynamicPredict"/> 接口的判断器
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class XmlIgnoreDynamicAttribute : Attribute
    {
        private readonly Type predictType;

        /// <summary>
        /// 动态条件忽略相关属性，需要实现 <see cref="IXmlIgnoreDynamicPredict"/> 接口的判断器
        /// </summary>
        /// <param name="predictType"></param>
        public XmlIgnoreDynamicAttribute(Type predictType)
        {
            this.predictType = predictType;
        }

        /// <summary>
        /// 实现 <see cref="IXmlIgnoreDynamicPredict"/> 接口的判断器
        /// </summary>
        public Type PredictType
        {
            get { return predictType; }
        }
    }
}