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
    /// 标准页样式（MDI就是标准页）
    /// </summary>
    [MetaModelRequires(typeof(MetaFile))]
    [XmlSerializable]
    [GuidAttribute("e57c9803-5743-468b-b01c-63051bb33973")] //03987ce543578b46b01c63051bb33973
    public sealed class MdiCss : AbstractSingletonMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = WebUtil.META_PATH_ROOT_CSS + MetaUtil.PATH_SEPARATOR + "Mdi";

        private const string DEFAULT_CONTENT = @".${
    padding-bottom: 0.5rem;
}";

        private string hash = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        [XmlElement(true)]
        public string Content
        {
            get;
            set;
        } = DEFAULT_CONTENT;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetContent()
        {
            if (string.IsNullOrEmpty(Content))
            {
                return Content;
            }
            return Content.Replace(".$", $".page-Mdi");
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