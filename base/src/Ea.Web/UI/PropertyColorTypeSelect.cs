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

using Ea.UI;
using Ea.Web.Data.Field;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyColorTypeSelect<TData>: AbstractHtmlSelect<ColorType>
    {
        private bool optionsInitialized;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyColorTypeSelect(string propertyName)
        {
            PropertyName = propertyName;
            SortEnable = false;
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
        private void EnsureOptions()
        {
            if (optionsInitialized || Options.Count > 0)
            {
                return;
            }

            foreach (ColorType optionValue in Enum.GetValues(typeof(ColorType)))
            {
                ControlDataItem<ColorType> cdi = new ControlDataItem<ColorType>(GetString(optionValue) ?? optionValue.ToString(), optionValue);
                string cssName = Css.CssName.ToString(RunningContext, BgCssNameUtil.GetTextCssName(optionValue));
                cdi.Content = $"<span class=\"badge {cssName}\">{GetString(optionValue)}</span>";
                Options.Add(cdi);
            }
            optionsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void OnBeforeGetCurrentValue()
        {
            base.OnBeforeGetCurrentValue();
            EnsureOptions();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureOptions();

            TData target = DataContext.Get<TData>(DataName);
            object value = Eval.Do(Kernel, target, PropertyName);
            if (value != null)
            {
                InitialValue = (ColorType)value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            TData target = DataContext.Get<TData>(DataName);

            ColorType value;
            if (!TryGetPostBackValue(out value))
            {
                if (NonselectOptionEnable)
                {
                    Eval.SetProperty(Kernel, target, PropertyName, null);
                }
                return;
            }

            Eval.SetProperty(Kernel, target, PropertyName, value);
        }
    }
}
