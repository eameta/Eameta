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
                EntityFieldTextArea textArea = new EntityFieldTextArea();
                textArea.EntityName = field.Parent.Name;
                textArea.FieldName = field.Name;
                cellPanel.CreateFormContent(textArea);
                titleCell.AddCss(OneDimCellCssName.TitleTop);
                return;
            }

            EntityFieldInput input = new EntityFieldInput();
            input.EntityName = field.Parent.Name;
            input.FieldName = field.Name;
            cellPanel.CreateFormContent(input);
        }
    }
}