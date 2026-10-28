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

using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Maintain;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Data.Field;
using Ea.Web.Expressive.Normal;
using Ea.Web.Expressive.Patterned;
using Ea.Web.Mold;
using Ea.Web.Properties;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("2ea58303-22a0-47db-bc1a-bcedfacc0b2e")] //0383a52ea022db47bc1abcedfacc0b2e
    internal sealed class EdataBatchModifyConfirm : AbstractEdataBatchPage
    {
        /// <summary>
        /// 批量修改
        /// </summary>
        public const string PARM_BATCH_MODIFICATION = "batch_modification";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            string batchModificationXml = Form.GetString(PARM_BATCH_MODIFICATION);
            BatchModification batchModification = XmlUtil.Deserialize<BatchModification>(Kernel, batchModificationXml);
            current.Set(batchModification);
            current.SetMulti(batchModification.Items);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<BatchModification>().AddMulti<BatchModifyItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageTitle = Formatter.String(Resources.Type_Ea_Web_Data_Maintain_EdataBatchModifyConfirm, Bentity.DisplayName.Get(RunningContext));
            PageSubtitle = Bentity.EntityName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="body"></param>
        protected override void CreateBody(HtmlDiv body)
        {
            base.CreateBody(body);

            Table table = Table.CreateFirst();
            body.Controls.Add(table);

            table.ColumnWith<HtmlText>(GetPropertyString<Entity>(nameof(Entity.Name)), htmlText =>
                {
                    htmlText.AddDataBinding<BatchModifyItem>((control, bmi) =>
                        {
                            EntityField entityField = Bentity.Entity.Fields[bmi.FieldName];
                            htmlText.Value = GetDisplayName(entityField);
                        });
                }).AddHeadStyle(HtmlStyle.Width, 17);

            table.ColumnBoolean<BatchModifyItem>(GetString<Expression>(), nameof(BatchModifyItem.EnableExpression), BooleanMeaning.YesNo, BgCssName.BgPrimary, BgCssName.BgSecondary)
                .AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 5);

            table.ColumnWith<HtmlText>(GetString(UsualText.Value), htmlText =>
                {
                    htmlText.AddDataBinding<BatchModifyItem>((control, bmi) =>
                    {
                        if (bmi.EnableExpression)
                        {
                            htmlText.Value = bmi.Expression.ToString();
                        }
                        else
                        {
                            htmlText.Value = bmi.Value;
                        }
                    });
                });

            ButtonsBar bottom = CreateFoot(Controls);

            new EdataBatchProcessingButton<BatchModificationBatchProcessing>()
                .AddDataBinding((dataContext, control) =>
                {
                    EdataBatchProcessingButton<BatchModificationBatchProcessing> button = control.As<EdataBatchProcessingButton<BatchModificationBatchProcessing>>();
                    QueryConditions qc = dataContext.Get<QueryConditions>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();

                    BatchModification batchModification = dataContext.Get<BatchModification>();
                    BatchModificationBatchProcessing task = EdataBatchProcessing.Create<BatchModificationBatchProcessing>(control.RunningContext, t => t.Modification = batchModification);
                    button.TaskId = task.Id;
                })
                .Append(new HtmlText("执行批量修改"))
                .AppendTo(bottom.Right);
        }
    }
}