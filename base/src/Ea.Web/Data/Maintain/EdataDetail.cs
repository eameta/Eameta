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
using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Primitive;
using Ea.Web.Properties;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(PARAM_ID, typeof(Comb), true)]
    [GuidAttribute("01d77403-1923-4dc3-ab3c-3bcbada03e02")] //0374d7012319c34dab3c3bcbada03e02
    sealed class EdataDetail: AbstractEdataPage
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ID = "id";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(Inquiry.Get(RunningContext, Bentity.EntityName, QueryString.Get<Comb>(PARAM_ID)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Edata>(Bentity.ToSpecs());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageTitle = Formatter.String(Resources.Type_Ea_Web_Data_Maintain_EdataDetail, Bentity.DisplayName.Get(RunningContext));
            PageSubtitle = Bentity.EntityName;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlA.Create<EdataModify>(RunningContext, GetString(UsualText.Modify))
                .AddDataBinding<Edata>(delegate(AbstractHtmlA a, Edata data)
                                                  {
                                                      a.AddParameter(PARAM_ENTITY, data.EntityName)
                                                          .AddParameter(EdataModify.PARAM_ID, data.Id);
                                                  })
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                .AppendTo(head.Right);

            new DeleteButton()
                .SetFollowupAction(ButtonFollowupAction.Return)
                .SetContent(GetString(UsualText.Delete))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnDanger)
                .AppendTo(head.Right);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            body.Controls.Add(cellPanel);

            foreach(EntityField field in Bentity.Entity.Fields)
            {
                CreateRow(cellPanel, field);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        /// <param name="field"></param>
        private static void CreateRow(OneDimCellPanel cellPanel, EntityField field)
        {
            EntityFieldDisplayNameText displayNameText = new EntityFieldDisplayNameText();
            displayNameText.EntityName = field.Parent.Name;
            displayNameText.FieldName = field.Name;
            bool isLongText = false;
            if (field.DataType is StringType && field.DataType.Length > 500)
            {
                isLongText = true;
                cellPanel.CreateFormTitleTop(displayNameText);
            }
            else
            {
                cellPanel.CreateFormTitle(displayNameText);
            }

            EntityFieldText text = new EntityFieldText();
            text.EntityName = field.Parent.Name;
            text.FieldName = field.Name;
            text.EnableCrLf = isLongText;
            text.EnableComment = true;
            cellPanel.CreateFormContent(text);
        }

        #region 内嵌类 - 删除按钮

        /// <summary>
        /// 删除按钮
        /// </summary>
        private sealed class DeleteButton: HtmlButton
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                base.OnPostBackEventRaised(eventArgument);

                Edata data = DataContext.Get<Edata>();
                Transact("数据维护.删除", trc => EdataDeleteCommand.Execute(trc, data.DataKey));
            }
        }

        #endregion
    }
}
