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
using System.Web;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(MetaFile))]
    [XmlSerializable]
    [GuidAttribute("c2949d03-6362-4f83-aff7-d424cfed899c")] //039d94c26263834faff7d424cfed899c
    public sealed class AnyCss : PrimaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = WebUtil.META_PATH_ROOT_CSS + MetaUtil.PATH_SEPARATOR + "Any";

        /// <summary>
        /// 
        /// </summary>
        [XmlElement(true)]
        public string Content
        {
            get;
            set;
        }

        /// <summary>
        /// 压缩后内容
        /// </summary>
        public string Compressed
        {
            get;
            private set;
        }

        /// <summary>
        /// 目标模块，可选多个
        /// </summary>
        public Comb[] ModuleIds
        {
            get;
            set;
        }

        /// <summary>
        /// 目标页面，可选多个
        /// </summary>
        public ResponderKey[] ResponderKeys
        {
            get;
            set;
        }

        /// <summary>
        /// 依赖的 AnyCss 的Id，可选多个
        /// </summary>
        public Comb[] DependsOn
        {
            get;
            set;
        }

        /// <summary>
        /// 顺序数
        /// </summary>
        [XmlIgnore]
        internal int Ordinal
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Compressed = CssMin.Minify(Content);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Id);
        }
    }
}