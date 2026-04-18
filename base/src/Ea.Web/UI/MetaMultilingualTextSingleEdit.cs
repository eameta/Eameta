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
using System.Globalization;
using System.Threading;
using Ea.Data;
using Ea.Globalization;
using Ea.Meta;

namespace Ea.Web.UI
{
    /// <summary>
    /// 多语言文本的单区域文化编辑控件
    /// </summary>
    public sealed class MetaMultilingualTextSingleEdit<TData> : Control
    {
        private readonly HtmlInputString textInput;
        private readonly HtmlInputString cultureInput;

        /// <summary>
        /// 
        /// </summary>
        public MetaMultilingualTextSingleEdit()
        {
            Controls.Add(textInput = new HtmlInputString());
            Controls.Add(cultureInput = new HtmlInputString(HtmlInputType.Hidden));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public MetaMultilingualTextSingleEdit(string propertyName): this()
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractText PlaceHolder
        {
            get => textInput.PlaceHolder;
            set => textInput.PlaceHolder = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public CultureInfo CultureInfo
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

            EnsureChildControls();

            TData target = DataContext.Get<TData>(DataName);
            MetaMultilingualText metaMultilingualText = Eval.Do<MetaMultilingualText>(Kernel, target, PropertyName);
            textInput.InitialValue = metaMultilingualText.DesigningGetMeta(RunningContext, CultureInfo);
            cultureInput.InitialValue = CultureInfo.Name;
            if (PlaceHolder == null)
            {
                string candidate = metaMultilingualText.DesigningGetCandidate(RunningContext, CultureInfo);
                if (!string.IsNullOrEmpty(candidate))
                {
                    textInput.PlaceHolder = candidate;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            TData target = DataContext.Get<TData>(DataName);
            MetaMultilingualText metaMultilingualText = Eval.Do<MetaMultilingualText>(Kernel, target, PropertyName);
            if (textInput.TryGetPostBackValue(out string value) && !string.IsNullOrEmpty(value))
            {
                CultureInfo cultureInfo = CultureInfo.GetCultureInfo(cultureInput.GetCurrentValue());
                metaMultilingualText.Designings.Set(new CultureText(cultureInfo, value));
            }
        }
    }
}