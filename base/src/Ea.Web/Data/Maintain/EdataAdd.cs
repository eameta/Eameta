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
    [GuidAttribute("00d77403-ccb9-4a0d-a1be-6ada1c333807")] //0374d700b9cc0d4aa1be6ada1c333807
    internal sealed class EdataAdd : AbstractEdataPage
    {
        private readonly HtmlInputComb idInput;

        /// <summary>
        /// 
        /// </summary>
        public EdataAdd()
        {
            Controls.Add(idInput = new HtmlInputComb(HtmlInputType.Hidden, Comb.NewComb()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            Edata data = new Edata(Bentity.Entity);
            if (Bentity.Entity.HasIdField)
            {
                data.SetId(idInput.GetCurrentValue());
            }
            current.Set(data);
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
            PageTitle = Formatter.String(Resources.Type_Ea_Web_Data_Maintain_EdataAdd, Bentity.DisplayName.Get(RunningContext));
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
            if (data.Entity.HasIdField)
            {
                Transact($"数据维护.新增：{data.EntityName}.{data.Id}", trc => EdataAddCommand.Execute(RunningContext, data));
            }
            else
            {
                // 无标识表直接新增
                Transact($"数据维护.新增：{data.EntityName}", trc => trc.Actuator<IDao>().Save(data));
            }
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