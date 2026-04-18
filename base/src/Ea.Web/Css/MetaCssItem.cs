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
using System.Diagnostics;
using System.Runtime.InteropServices;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Css
{
    /// <summary>
    /// 元数据型样式项（用于控件样式）
    /// </summary>
    [MetaModelRequires(typeof(MetaFile))]
    [XmlSerializable]
    [GuidAttribute("f3d67403-c545-45af-8e67-feba9210c179")] //0374d6f345c5af458e67feba9210c179
    public sealed class MetaCssItem: PrimaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string NAME_PREFIX = "eam-";

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = WebUtil.META_PATH_ROOT_CSS + MetaUtil.PATH_SEPARATOR + "Meta";

        private Comb controlTypeId;
        private string designPrompt;
        private string content;

        private string name;

        /// <summary>
        /// 
        /// </summary>
        public Comb ControlTypeId
        {
            get { return controlTypeId; }
            set { controlTypeId = value; }
        }

        /// <summary>
        /// 样式内容
        /// </summary>
        [XmlElement(true)]
        public string Content
        {
            get { return content; }
            set { content = value; }
        }

        /// <summary>
        /// 设计提示
        /// </summary>
        public string DesignPrompt
        {
            get { return designPrompt; }
            set { designPrompt = value; }
        }

        /// <summary>
        /// 样式名称
        /// </summary>
        [XmlIgnore]
        public string Name
        {
            get { return name; }
            internal set { name = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(Id));
        }
    }
}
