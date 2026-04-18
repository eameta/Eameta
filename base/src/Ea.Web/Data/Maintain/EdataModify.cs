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
using Ea.Web.Properties;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(PARAM_ID, typeof(Comb), true)]
    [GuidAttribute("01d77403-d4b9-40bf-bd10-63f777717ac6")] //0374d701b9d4bf40bd1063f777717ac6
    internal sealed class EdataModify : AbstractEdataPage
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
            PageTitle = Formatter.String(Resources.Type_Ea_Web_Data_Maintain_EdataModify, Bentity.DisplayName.Get(RunningContext));
            PageSubtitle = Bentity.EntityName;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            body.Controls.Add(cellPanel);
            foreach (EntityField field in Bentity.Entity.Fields)
            {
                CreateRow(cellPanel, field);
            }

            ButtonsBar bottom = CreateFoot(Controls);

            HtmlButton.CreatePrimary(GetString(UsualText.Save))
                .AddSubmit(Submit)
                .AppendTo(bottom.Right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void Submit(object sender, ButtonEventArgs args)
        {
            Collect();
            Edata data = DataContext.Get<Edata>();
            Transact("数据维护.修改", trc => EdataModifyCommand.Execute(trc, data));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        /// <param name="field"></param>
        private void CreateRow(OneDimCellPanel cellPanel, EntityField field)
        {
            EntityFieldDisplayNameText displayNameText = new EntityFieldDisplayNameText();
            displayNameText.EntityName = field.Parent.Name;
            displayNameText.FieldName = field.Name;
            OneDimCell titleCell = cellPanel.CreateFormTitle(displayNameText);
            if (field.IsMultiple())
            {
                titleCell.AddCss(OneDimCellCssName.TitleTop);
            }

            EntityFieldEdit edit = new EntityFieldEdit();
            edit.EntityName = field.Parent.Name;
            edit.FieldName = field.Name;
            cellPanel.CreateFormContent(edit);
        }
    }
}