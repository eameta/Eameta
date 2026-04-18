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

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
    public class EnumCssNameAttribute: Attribute
    {
        private readonly EnumCssType cssType;
        private readonly string guidString;
        private readonly string cssName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cssType"></param>
        /// <param name="arg"></param>
        public EnumCssNameAttribute(EnumCssType cssType, string arg)
        {
            this.cssType = cssType;
            switch(cssType)
            {
                case EnumCssType.Meta:
                    guidString = arg;
                    break;

                case EnumCssType.Inbuilt:
                    cssName = arg;
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public EnumCssType CssType
        {
            get { return cssType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string CombString
        {
            get { return guidString; }
        }

        /// <summary>
        /// 固定名字
        /// </summary>
        public string FixedName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string CssName
        {
            get { return cssName; }
        }
    }
}
