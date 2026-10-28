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
    public sealed class PropertyInt32Select<TData>: Control
    {
        readonly static int[] USUAL_VALUE = new int[] { 1, 0, -1, int.MaxValue, int.MinValue };

        private readonly HtmlSelect<int> select;
        private readonly HtmlInputInt32 input;

        /// <summary>
        /// 
        /// </summary>
        public PropertyInt32Select()
        {
            HtmlDiv group = new HtmlDiv().AddCss(InputGroupCssName.InputGroup).AppendTo<HtmlDiv>(Controls);

            group.Controls.Add(select = new HtmlSelect<int>());
            select.EnhancePluginEnable = false;
            select.AddCss(FormCssName.FormSelect, FlexCssName.FlexGrow0, SizingCssName.WAuto);

            group.Controls.Add(input = new HtmlInputInt32());
            input.IsShowClientId = true;
            //select.NonselectValueHandler = delegate { return input.GetPostBackValue(); };
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyInt32Select(string propertyName): this()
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
        /// 常用值
        /// </summary>
        public int[] UsualValues
        {
            get;
            set;
        } = USUAL_VALUE;

        /// <summary>
        /// 常用值对应文本获取方法（最大值和最小值有默认文本，使用默认文本就返回null）
        /// </summary>
        public Func<int, string> UsualTextGetter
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

            select.NonselectOptionEnable = true;
            select.NonselectOptionText = GetString(UsualText.Specified);

            foreach (int usualValue in UsualValues)
            {
                string text = null;
                if (UsualTextGetter != null)
                {
                    text = UsualTextGetter(usualValue);
                }

                if (text == null)
                {
                    if (usualValue == int.MaxValue)
                    {
                        text = GetString(UsualText.Max);
                    }
                    else if (usualValue == int.MinValue)
                    {
                        text = GetString(UsualText.Min);
                    }
                    else
                    {
                        text = usualValue.ToString();
                    }
                }

                select.Options.Add(new ControlDataItem<int>(text, usualValue));
            }
            select.AddAttribute(HtmlAttribute.Onchange, string.Format("$('#{0}').toggle(this.value=='{1}')", input.ClientId, WebUtil.SELECT_NONSELECT_OPTION_VALUE));

            TData target = DataContext.Get<TData>(DataName);
            int initialValue = Eval.Do<int>(Kernel, target, PropertyName);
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
            int value;
            if (!select.TryGetPostBackValue(out value))
            {
                value = input.GetPostBackValue();
            }

            TData target = DataContext.Get<TData>(DataName);
            Eval.SetProperty(Kernel, target, PropertyName, value);
        }

        #endregion
    }
}
