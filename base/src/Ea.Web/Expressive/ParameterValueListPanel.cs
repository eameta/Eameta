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

using Ea.Data;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Expressive.MetaParameters;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 参数批量显示面板
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Other)]
    [GuidAttribute("3e187703-3fa8-4439-8e96-a171db572088")] //0377183ea83f39448e96a171db572088
    public sealed class ParameterValueListPanel: Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public ParameterValueListPanel(): base(DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public bool? IsUser
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            PagingInfo pagingInfo = null;
            ICollection<AbstractMetaParameter> parameters = Service<IMetaParameterService>().GetParameters(IsUser, ref pagingInfo);

            current.SetMulti(parameters);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<AbstractMetaParameter>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            Table table = Table.CreateFirst();
            table.FrozenEnable = true;
            table.FrozenLeftColCount = 4;
            table.FrozenRightColCount = 1;

            table.ColumnDisplayName<AbstractMetaParameter>(GetString(UsualMetaModel.ModuleGroup), nameof(AbstractMetaParameter.Module) + "." + nameof(Module.Group)).AddAllCss(TextCssName.TextCenter);
            table.ColumnDisplayName<AbstractMetaParameter>(GetString(UsualMetaModel.Module), nameof(AbstractMetaParameter.Module)).AddAllCss(TextCssName.TextCenter);
            table.ColumnWith<NameView>(GetString(UsualText.DisplayName), null);
            table.ColumnEvalResource<AbstractMetaParameter>(GetString(UsualText.Type), null).AddAllCss(TextCssName.TextCenter);
            table.ColumnWith<ValueView>(GetString(UsualText.Value), null);
            table.ColumnWith<SetHyperlink>(GetString(UsualText.Modify), null).AddAllCss(TextCssName.TextCenter);

            table.AppendTo(Controls);
        }

        #region 参数名

        /// <summary>
        /// 
        /// </summary>
        private sealed class NameView : Control
        {
            private readonly HtmlSpan span;

            /// <summary>
            /// 
            /// </summary>
            public NameView()
            {
                Controls.Add(span = new HtmlSpan());
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                AbstractMetaParameter metaParameter = DataContext.Get<AbstractMetaParameter>();

                object defaultValue = metaParameter.GetDefaultValue(RunningContext);
                object value = metaParameter.GetValue(RunningContext, CreateExpressionContext());
                bool isChanged = !Equals(defaultValue, value);

                span.SetContent(metaParameter.GetDisplayName(RunningContext));
                if (isChanged)
                {
                    span.AddCss(TextCssName.FontWeightBold);
                }
            }
        }

        #endregion

        #region 参数值查看

        /// <summary>
        /// 
        /// </summary>
        private sealed class ValueView: Control, INamingContainer
        {
            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                AbstractMetaParameter metaParameter = DataContext.Get<AbstractMetaParameter>();
                string valueDisplayText = metaParameter.GetValueDisplayText(RunningContext, CreateExpressionContext());
                Controls.Add(new HtmlText(valueDisplayText ?? String.Empty));
            }
        }

        #endregion

        #region 参数值设置链接

        /// <summary>
        /// 
        /// </summary>
        private sealed class SetHyperlink: AbstractHtmlA
        {
            public SetHyperlink()
            {
                AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline);
                SetContent(new EnumText(UsualText.Modify));
            }

            /// <summary>
            /// 
            /// </summary>
            protected override void PreRendering()
            {
                base.PreRendering();

                AbstractMetaParameter metaParameter = DataContext.Get<AbstractMetaParameter>();
                Type pageType;
                if (!AbstractMetaParameterValueModify.GetModifyFactory(Kernel).TryFind(metaParameter.GetType(), out pageType))
                {
                    Visible = false;
                    return;
                }

                SetModal(ModalSize.Large, ModalReturnAction.RefreshOpener);

                SetResponder(pageType).AddParameter(AbstractMetaParameterValueModify.PARAM_PARAMETER, metaParameter.Id);
            }
        }

        #endregion
    }
}
