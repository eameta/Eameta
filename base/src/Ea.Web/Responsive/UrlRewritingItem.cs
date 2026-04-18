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
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Ea.Data;
using Ea.Meta;
using Ea.Web.Properties;
using Ea.Xml;
using FormatWith;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof (ResponderExtension))]
    [XmlSerializable]
    [GuidAttribute("41d77403-3fd6-44f0-bb9e-4f92f61300f8")] //0374d741d63ff044bb9e4f92f61300f8
    public sealed class UrlRewritingItem : SecondaryMetaModel
    {
        string pattern;

        /// <summary>
        /// 页面标识
        /// </summary>
        public ResponderKey ResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 正则表达式
        /// </summary>
        public string Regex
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Replace
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Pattern
        {
            get => pattern;
            set
            {
                pattern = value;
                PatternParameters = (pattern ?? string.Empty).GetFormatParameters();
                PatternParameterHashSet = new HashSet<string>(PatternParameters);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IEnumerable<string> PatternParameters
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        private HashSet<string> PatternParameterHashSet
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool ContainsPatternParameter(string parameter)
        {
            return PatternParameterHashSet.Contains(parameter);
        }

        #region SecondaryMetaModelPathSegment 方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(UrlRewriting.Items), ResponderKey.ToString());
        }

        #endregion
    }
}