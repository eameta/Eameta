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
    [GuidAttribute("f3d67403-34d8-4885-b2bc-0ec04502245c")] //0374d6f3d8348548b2bc0ec04502245c
    public sealed class NecessaryCss : AbstractSingletonMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = WebUtil.META_PATH_ROOT_CSS + MetaUtil.PATH_SEPARATOR + "Necessary";

        private string content;
        private string hash;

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
        public string Hash
        {
            get { return hash; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return META_PATH;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        protected override void OnMetaItemSetted(MetaItem metaItem)
        {
            base.OnMetaItemSetted(metaItem);
            hash = metaItem.Hash;
        }
    }
}