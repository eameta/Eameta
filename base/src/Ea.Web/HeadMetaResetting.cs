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

using Ea.Globalization;
using Ea.Text;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("99439003-90d5-4ddc-be0f-7dcea545a20c")] //03904399d590dc4dbe0f7dcea545a20c
    [ControlTag(ControlTag.Nav)]
    public sealed class HeadMetaResetting: Control
    {
        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool NameEvaluable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractText Content
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool ContentEvaluable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            // Name
            string name = Name;
            if (!string.IsNullOrEmpty(name))
            {
                if (NameEvaluable && !IsDesigningControl)
                {
                    name = new DynamicText(name).Evaluate(RunningContext, CreateExpressionContext());
                }
            }

            // Content
            string content = Content?.Get(RunningContext);
            if (!string.IsNullOrEmpty(content))
            {
                if (ContentEvaluable && !IsDesigningControl)
                {
                    content = new DynamicText(content).Evaluate(RunningContext, CreateExpressionContext());
                }
            }

            if (!string.IsNullOrEmpty(name))
            {
                Page.HeadMetaItems.Set(name, content);
            }
        }
    }
}
