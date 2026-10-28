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
using System.Runtime.InteropServices;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(MetaFile))]
    [XmlSerializable]
    [GuidAttribute("f1d67403-abad-447d-b7cc-35f7e4ff9904")] //0374d6f1adab7d44b7cc35f7e4ff9904
    public sealed class EnumCssItem: PrimaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = WebUtil.META_PATH_ROOT_CSS + MetaUtil.PATH_SEPARATOR + "Enum";

        private string content;

        /// <summary>
        /// 
        /// </summary>
        public EnumCssItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="content"></param>
        internal EnumCssItem(Comb id, string content)
        {
            Id = id;
            this.content = content;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlElement(true)]
        public string Content
        {
            get { return content; }
            set { content = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public EnumCssItem Clone()
        {
            return new EnumCssItem(Id, Content);
        }
    }
}
