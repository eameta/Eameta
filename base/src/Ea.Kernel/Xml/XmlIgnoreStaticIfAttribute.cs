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

namespace Ea.Xml
{
    /// <summary>
    /// 静态忽略相关属性，静态是指根据类型信息即可做出的判断，而不需要判断实例值
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public class XmlIgnoreStaticIfAttribute: Attribute
    {
        private readonly Type predictType;

        /// <summary>
        /// 有条件忽略相关属性
        /// </summary>
        /// <param name="predictType">实现 <see cref="IXmlIgnoreStaticPredict"/> 接口的判断器</param>
        public XmlIgnoreStaticIfAttribute(Type predictType)
        {
            this.predictType = predictType;
        }

        /// <summary>
        /// 实现 <see cref="IXmlIgnoreStaticPredict"/> 接口的判断器
        /// </summary>
        public Type PredictType
        {
            get { return predictType; }
        }
    }
}
