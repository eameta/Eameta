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
    [GuidAttribute("7f439003-91f1-4394-b870-413013ff827b")] //0390437ff1919443b870413013ff827b
    [ControlTag(ControlTag.Nav)]
    public sealed class PageTitleResetting: Control
    {
        /// <summary>
        /// 
        /// </summary>
        public AbstractText Title
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool TitleEvaluable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractText Subtitle
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool SubtitleEvaluable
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

            // 标题
            if (Title != null)
            {
                string title = Title.Get(RunningContext);
                if (!string.IsNullOrEmpty(title))
                {
                    if (TitleEvaluable && !IsDesigningControl)
                    {
                        title = new DynamicText(title).Evaluate(RunningContext, CreateExpressionContext());
                    }
                    Page.Title = title;
                }
            }

            // 子标题
            if (Subtitle != null)
            {
                string subtitle = Subtitle.Get(RunningContext);
                if (!string.IsNullOrEmpty(subtitle))
                {
                    if (SubtitleEvaluable && !IsDesigningControl)
                    {
                        subtitle = new DynamicText(subtitle).Evaluate(RunningContext, CreateExpressionContext());
                    }
                    Page.Subtitle = subtitle;
                }
            }
        }
    }
}
