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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Expressive;
using Ea.Text;
using Ea.Web.Properties;
using Ea.Web.UI;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(PARAM_PARENT, typeof(Comb), false)]
    [QueryString(PARAM_ENTITY, typeof(int), true)]
    [QueryString(WebUtil.QUERY_PARAM_Q, typeof(ExpressionCompressed), false)]
    [GuidAttribute("93056d03-9525-448d-bb0d-4c173ca1fc59")] //036d059325958d44bb0d4c173ca1fc59
    public sealed class TreeChildrenReorder : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_PARENT = "Parent";
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ENTITY = "Entity";

        private HtmlInputString ordinalsInput;
        private HtmlUl ul;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Bentity bentity = GetBentity(QueryString.Get<int>(PARAM_ENTITY));
            Comb parentId = QueryString.Get<Comb>(PARAM_PARENT, Comb.Empty);
            current.Set(bentity);
            current.Set(parentId);

            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(bentity.EntityName)
                .Add(VariableExpression.Eq(bentity.Entity.Tree.ParentSicite.LocalIdFieldName, parentId))
                .AddOrder(Order.Asc(bentity.Entity.Tree.TreecodeFieldName));

            if (QueryString.TryGet(WebUtil.QUERY_PARAM_Q, out ExpressionCompressed expressionCompressed))
            {
                criteria.Add(expressionCompressed.Value, true);
                current.Set(expressionCompressed.Value??Expression.Empty);
            }
            else
            {
                current.Set(Expression.Empty);
            }

            current.SetMulti(criteria.List());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Bentity>().Add<Comb>().Add<Expression>().AddMulti<Edata>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .JQuery(ul)
                .Append(".eaSortable();");
            Script.RegisterAfterJs(jsBuilder);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlButton.CreatePrimary(GetString(UsualText.Save))
                .AppendTo<HtmlButton>(head.Right)
                .SetFollowupAction(ButtonFollowupAction.Return)
                .AddSubmit(Submit);

            HtmlDiv body = CreateBody(Controls);
            body.Controls.Add(ordinalsInput = new HtmlInputString(HtmlInputType.Hidden));
            ordinalsInput.IsShowClientId = true;
            HtmlDiv containerFluid = new HtmlDiv().AddCss(LayoutCssName.ContainerFluid).AppendTo<HtmlDiv>(body.Controls);
            HtmlDiv row = new HtmlDiv().AddCss(LayoutCssName.Row).AppendTo<HtmlDiv>(containerFluid.Controls);

            // 调整操作区
            HtmlDiv leftPanel = new HtmlDiv()
                .AddCss(LayoutCssName.Col7)
                .AppendTo<HtmlDiv>(row.Controls);

            // 各个选项
            ul = new HtmlUl(true).SetIsShowClientId(true).AppendTo<HtmlUl>(leftPanel.Controls);
            ul.AddAttribute("data-ordinals", ordinalsInput.ClientId)
                .AddCss(TypographyCssName.ListUnstyled, TypographyCssName.ListSortable);
            ul.ItemGroupCreate += ItemGroupCreate;

            // 使用说明
            HtmlDiv rightPanel = new HtmlDiv()
                .AddCss(LayoutCssName.Col5)
                .AppendTo<HtmlDiv>(row.Controls);

            rightPanel.Append(new HtmlH5().SetContent(GetString(UsualText.DirectionForUse)));
            HtmlOl directionForUseOl = new HtmlOl().AppendTo<HtmlOl>(rightPanel.Controls);
            foreach(string line in new TextLineEnumerable(Resources.TypeRes_Ea_Web_UI_Data_TreeChildrenReorder_DirectionForUseItems))
            {
                directionForUseOl.Append(new HtmlLi().SetContent(line));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        void ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            HtmlLi li = new HtmlLi(groupIndex);
            container.Add(li);
            li.AddDataBinding<Edata>(delegate(Control control, Edata data)
                                                 {
                                                     control.As<HtmlLi>()
                                                         .SetContent(data.GetToken(control.Kernel))
                                                         .AddCss(UsualCssName.Active);
                                                 });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="eventArgs"></param>
        private void Submit(object sender, ButtonEventArgs eventArgs)
        {
            Bentity bentity = DataContext.Get<Bentity>();
            Comb parentId = DataContext.Get<Comb>();
            Expression condition = DataContext.Get<Expression>();
            JsonArray ordinalsJson = JsonObject.Deserialize(ordinalsInput.GetPostBackValue()).As<JsonArray>();
            int[] ordinals = CUtil.Convert<JsonObject, int>(ordinalsJson,
                                                                            delegate(JsonObject ordinalJson)
                                                                                {
                                                                                    //
                                                                                    return Convert.ToInt32(ordinalJson.As<JsonValue>().Value);
                                                                                }).ToArray();
            List<Edata> children = bentity.Entity.Tree.ReorderChildren(RunningContext.Actuator<IDao>(), parentId, condition, ordinals);
            Transact($"调整树形数据的子级数据顺序：父节点“{bentity.EntityName}.{parentId}”。", delegate(ITransactionalRunningContext runningContext)
                            {
                                foreach(Edata child in children)
                                {
                                    EdataModifyCommand.Execute(runningContext, child);
                                }
                            });
        }
    }
}