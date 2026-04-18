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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyStringSelect<TData>: AbstractHtmlElementControl
    {
        private string propertyName;
        private string dataName;
        private readonly HtmlSelect<string> select;
        private readonly HtmlInputString input;

        /// <summary>
        /// 
        /// </summary>
        public PropertyStringSelect(): base(HtmlTag.Div)
        {
            AddCss(InputGroupCssName.InputGroup);

            Controls.Add(select = new HtmlSelect<string>());
            select.SortEnable = false;
            select.EnhancePluginEnable = false;

            Controls.Add(input = new HtmlInputString());
            input.IsShowClientId = true;
            select.NonselectValueHandler = delegate { return input.GetPostBackValue(); };
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyStringSelect(string propertyName): this()
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get { return propertyName; }
            set { propertyName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get { return dataName; }
            set { dataName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlSelect<string> Select
        {
            get => select;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            select.NonselectOptionEnable = true;
            select.NonselectOptionText = "指定值";

            select.AddAttribute(HtmlAttribute.Onchange, string.Format("$('#{0}').toggle(this.value=='{1}')", input.ClientId, WebUtil.SELECT_NONSELECT_OPTION_VALUE));

            TData target = DataContext.Get<TData>(dataName);
            string initialValue = Eval.Do<string>(Kernel, target, PropertyName);
            if (select.Options.Contains(initialValue))
            {
                select.InitialValue = initialValue;
                input.AddStyle(HtmlStyle.Display, HtmlStyleValue.NONE);
            }

            input.InitialValue = initialValue;
        }

        #region IDataCollect 接口

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            string value;
            if (!select.TryGetPostBackValue(out value))
            {
                return;
            }

            TData target = DataContext.Get<TData>(dataName);
            Eval.SetProperty(Kernel, target, propertyName, value);
        }

        #endregion
    }
}
