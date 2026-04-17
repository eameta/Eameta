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
    /// 声明属性序列化为单独的Xml属性（即强制简单属性按复杂属性序列化）
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public sealed class XmlElementAttribute: Attribute
    {
        private readonly bool cdata;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cdata"></param>
        public XmlElementAttribute(bool cdata)
        {
            this.cdata = cdata;
        }

        /// <summary>
        /// 采用CDATA方式存储数据
        /// </summary>
        public bool Cdata
        {
            get { return cdata; }
        }

        /// <summary>
        /// 是否为原始片段（即序列化和反序列化时直接使用，不做处理）
        /// </summary>
        public bool IsRaw
        {
            get;
            set;
        }
    }
}
