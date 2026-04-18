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
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Json;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 排序表达式编辑页面
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_RESOURCE, typeof (string), true)]
    [QueryString(PARAM_EXPRESSION, typeof (Expression), false)]
    [QueryString(PARAM_CALLBACK, typeof (string), true)]
    [GuidAttribute("0c5d6e03-7e1d-4188-9534-c58deb851940")] //036e5d0c1d7e88419534c58deb851940
    public sealed class OrdersEditPage : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_EXPRESSION = "e";
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_RESOURCE = "r";
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_CALLBACK = "c";

        private readonly HtmlInputString currentOrdersInput;
        private readonly HtmlInputString actionInput;
        private HtmlDiv operationPanelContainer;
        private HtmlA viewExpressionResourceButton;
        private HtmlClientButton clearButton;
        private HtmlClientButton cancelButton;

        private OrderCollection currentOrders;
        private ExpressionResource editExpressionResource;

        /// <summary>
        /// 排序表达式编辑页面
        /// </summary>
        public OrdersEditPage()
        {
            // 当前表达式
            Controls.Add(currentOrdersInput = new HtmlInputString(HtmlInputType.Hidden));
            currentOrdersInput.PostBackValueEnable = false;
            // 要执行的动作
            Controls.Add(actionInput = new HtmlInputString(HtmlInputType.Hidden));
            actionInput.IsShowClientId = true;
            actionInput.PostBackValueEnable = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private ExpressionResource GetEditExpressionResource()
        {
            if (editExpressionResource == null)
            {
                editExpressionResource = QueryString.Get<ExpressionResource>(PARAM_RESOURCE);
                editExpressionResource.Initialize(RunningContext);
            }
            return editExpressionResource;
        }

        /// <summary>
        /// 
        /// </summary>
        private OrderCollection GetCurrentOrders()
        {
            if (currentOrders == null)
            {
                string expressionString = IsPostBack ? currentOrdersInput.GetPostBackValue() : QueryString.Get<string>(PARAM_EXPRESSION);
                currentOrders = string.IsNullOrEmpty(expressionString) ? new OrderCollection() : Kernel.Plain.Deserialize<OrderCollection>(expressionString);
            }
            return currentOrders;
        }

        #region 数据上下文处理

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            ExpressionResource expressionResource = GetEditExpressionResource();
            current.Set(expressionResource);
            OrderCollection orders = GetCurrentOrders();

            // 需要选中的坐标
            Order order = (orders == null || orders.Count == 0) ? null : orders[0];
            // 处理动作
            if (IsPostBack)
            {
                string actionJsonString = actionInput.GetPostBackValue();
                if (!string.IsNullOrEmpty(actionJsonString))
                {
                    JsonArray actionJson = JsonObject.Deserialize(actionJsonString).As<JsonArray>();
                    string action = (string)actionJson[0].As<JsonValue>().Value;
                    switch (action)
                    {
                        case "insert":
                            ExecuteInsert(expressionResource, orders, actionJson);
                            break;
                    }
                }
            }

            current.SetMulti(orders);
            current.Set(orders);
        }

        #region 插入表达式到指定位置

        /// <summary>
        /// 插入表达式到指定位置
        /// </summary>
        /// <param name="resource"></param>
        /// <param name="current"></param>
        /// <param name="actionJson"></param>
        /// <returns></returns>
        private void ExecuteInsert(ExpressionResource resource, OrderCollection current, JsonArray actionJson)
        {
            string insertExpressionString = (string)actionJson[1].As<JsonValue>().Value;
            if (string.IsNullOrEmpty(insertExpressionString))
            {
                return;
            }

            Expression insertExpression = Kernel.Plain.Deserialize<Expression>(insertExpressionString);
            OrderDirection direction = Plain.DeserializeEnum<OrderDirection>((string)actionJson[2].As<JsonValue>().Value);
            current.Add(new Order(insertExpression, direction));
        }

        #endregion

        #endregion

        #region 数据资源

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ExpressionResource>().Add<OrderCollection>().AddMulti<Order>();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            OrderCollection orders = DataContext.Get<OrderCollection>();
            currentOrdersInput.InitialValue = orders.ToString();

            // 查看表达式资源
            viewExpressionResourceButton.SetResponder<ExpressionReferPage>().AddParameter(ExpressionReferPage.PARAM_RESOURCE, DataContext.Get<ExpressionResource>())
                .SetModal(ModalSize.ExtraLarge, ModalReturnAction.None);

            string callback = QueryString.Get<string>(PARAM_CALLBACK);
            clearButton.AddAttribute(HtmlAttribute.Onclick, new StringBuilder()
                                                                                .Append("Ea.getOpener().").Append(callback).Append(".val('','');")
                                                                                .Append("Ea.closeModal();")
                                                                                .ToString());
            cancelButton.AddAttribute(HtmlAttribute.Onclick, "Ea.closeModal();");

            JavascriptBuilder jsBuilder = new JavascriptBuilder("Ea.OrdersEdit.Page(")
                // 操作面板容器
                .String(operationPanelContainer.ClientId)
                // 动作输入
                .CommaString(actionInput.ClientId)
                // 表达式资源
                .Comma(CreateExpressionResourceJson(DataContext.Get<ExpressionResource>()))
                .Append(");");
            Script.RegisterAfterJs(jsBuilder.ToString());

            Script.RegisterModalCallback($"f{ClientId}", QueryString.Get<string>(PARAM_CALLBACK), "val", 2);
        }

        #region 创建表达式资源Json

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        private JsonDictionary CreateExpressionResourceJson(ExpressionResource expressionResource)
        {
            JsonDictionary root = new JsonDictionary();
            string defaultEntityName = null, defaultSourcePrefix = null;

            // 序列化内容
            root.Add("serialization", Kernel.Plain.Serialize(expressionResource));

            // 查询量
            JsonArray queriables = new JsonArray();
            foreach(DataItemResource queriable in expressionResource.Queriables)
            {
                queriables.Add(BuildVariableSource(queriable));
                if (defaultEntityName == null)
                {
                    defaultEntityName = queriable.GetSpec<Entity>().Name;
                    defaultSourcePrefix = queriable.GlobalName;
                }
            }
            root.Add("queriables", queriables);

            if (!String.IsNullOrEmpty(defaultEntityName))
            {
                root.Add("default", new JsonDictionary()
                                              .Add("joins", GetJoins(RunningContext, defaultEntityName))
                                              .Add("bfields", GetBfields(RunningContext, expressionResource, defaultSourcePrefix, defaultEntityName, null)));
            }

            return root;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        private JsonDictionary BuildVariableSource(DataItemResource dir)
        {
            return new JsonDictionary()
                .Add("name", dir.GlobalName)
                .Add("entity", dir.GetSpec<Entity>().Name)
                .Add("displayName", GetBentity(dir.GetSpec<Entity>().Name).DisplayName.Get(RunningContext));
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            // 查看帮助
            viewExpressionResourceButton = new HtmlA();
            viewExpressionResourceButton.SetContent(GetString(UsualText.Help))
                .AddCss(BtnCssName.Btn)
                .AppendTo(head.Right);

            // 清空按钮
            clearButton = new HtmlClientButton();
            clearButton.IsShowClientId = true;
            clearButton.SetContent(GetString(UsualText.Clear))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnWarning)
                .AppendTo(head.Right);
            // 取消按钮
            cancelButton = new HtmlClientButton();
            cancelButton.IsShowClientId = true;
            cancelButton.SetContent(GetString(UsualText.Cancel))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary)
                .AppendTo(head.Right);

            HtmlDiv body = CreateBody(Controls);

            Table grid = Table.CreateFirst();
            body.Controls.Add(grid);

            grid.ColumnWith<PropertyExpressionView<Order>>(GetString(UsualText.Item), delegate(PropertyExpressionView<Order> view) {
                view.PropertyName = nameof(Order.Expression);
                view.AddDataBinding<Order>(delegate (Control control, Order order)
                    {
                        control.As<PropertyExpressionView<Order>>().EditExpressionResource = GetEditExpressionResource();
                    });
                }).AddAllCss(TextCssName.TextCenter);
            grid.ColumnEvalResource<Order>(GetString(UsualText.Direction), nameof(Order.Direction)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnWith<HtmlButton>(GetString(UsualText.Delete), button =>
                {
                    button.SetFollowupAction(ButtonFollowupAction.None)
                        .SetContent(GetString(UsualText.Delete))
                        .AddCss(BtnCssName.Btn, BtnCssName.BtnDanger, BtnCssName.BtnInline)
                        .AddDataBinding((dataContext, control) =>
                        {
                            button.Argument = dataContext.IndexInParent.ToString();
                        });
                    button.Submit += OnDelete;
                }).AddAllCss(TextCssName.TextCenter).AddHeadStyle(HtmlStyle.Width, 6);

            // 操作面板
            body.Controls.Add(operationPanelContainer = new HtmlDiv());
            operationPanelContainer.IsShowClientId = true;
            operationPanelContainer.AddCss(SpacingCssName.P2);

            // 底部面板
            HtmlDiv centerPanel = new HtmlDiv().AddCss(SpacingCssName.P2, TextCssName.TextCenter).AppendTo<HtmlDiv>(body.Controls);
            // 确定按钮
            new HtmlButton()
                .SetFollowupAction(ButtonFollowupAction.None)
                .AddSubmit(OnSubmit)
                .SetIcon(Iconic.Icons.Checkmark)
                .SetContent(GetString(UsualText.Ok))
                .SetContentPosition(HtmlContentPosition.SpaceEnd)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo(centerPanel.Controls);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void OnDelete(object sender, ButtonEventArgs args)
        {
            OrderCollection orders = DataContext.Get<OrderCollection>();
            orders.RemoveAt(Plain.DeserializeInt32(args.Argument));
            DirtyDataContext();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void OnSubmit(object sender, ButtonEventArgs args)
        {
            ExpressionResource expressionResource = DataContext.Get<ExpressionResource>();
            OrderCollection orders = DataContext.Get<OrderCollection>();
            orders = VariableExpression.ToAlias(orders, expressionResource);
            string expressionString = orders.ToString();

            HttpContext.WriteJson4Func($"f{ClientId}",
                new JsonArray()
                    .Add(expressionString)
                    .Add(ExpressionDisplayTextPlain.Get(RunningContext, expressionResource, orders, ExpressionDisplayOptions.Default)));
        }

        #region 方法及内嵌类 - 获取常用关系、表达式模式等

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        private static JsonArray GetJoins(IRunningContext runningContext, string entityName)
        {
            JsonArray joinSequencesJson = new JsonArray();
            foreach (JoinSequence joinSequence in JoinSequence.FindCandidates(runningContext, entityName, false))
            {
                joinSequencesJson.Add(new JsonDictionary()
                                                      .Add("joinPrefix", joinSequence.ToString())
                                                      .Add("displayName", JoinSequenceUtil.GetDisplayName(runningContext, joinSequence)));
            }
            return joinSequencesJson;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="entityName"></param>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        private static JsonArray GetBfields(IRunningContext runningContext, ExpressionResource expressionResource, string sourcePrefix, string entityName, string joinPrefix)
        {
            string targetEntityName = entityName;
            if (!string.IsNullOrEmpty(joinPrefix))
            {
                JoinSequence joinSequence = JoinSequence.Parse(runningContext.Service<IEntityService>().Configurator, entityName, joinPrefix);
                targetEntityName = joinSequence.EndEntity.Name;
            }

            Bentity bentity = runningContext.Service<IBentityService>().Get(targetEntityName);
            JsonArray results = new JsonArray();
            foreach(Bfield bfield in bentity.Fields)
            {
                if (bfield is AbstractNativeBfield nativeBfield && nativeBfield.EntityFields.Count == 1)
                {
                    results.Add(new JsonDictionary()
                        .Add("expression", new VariableExpression(new VariableName(sourcePrefix, joinPrefix, nativeBfield.EntityFields[0].Name)).ToString())
                        .Add("displayName", bfield.GetDesigningDisplayName(runningContext)));
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        [QueryString(PARAM_SOURCE_PREFIX, typeof(string), true)]
        [QueryString(PARAM_ENTITY, typeof(string), true)]
        [QueryString(PARAM_RELATION_PREFIX, typeof(string), false)]
        [GuidAttribute("115d6e03-bee7-472c-aada-fd24f3479012")] //036e5d11e7be2c47aadafd24f3479012
        internal sealed class GetBentityExpressionInfo: AbstractHttpHandler
        {
            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_SOURCE_PREFIX = "SourcePrefix";

            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_ENTITY = "Entity";

            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_RELATION_PREFIX = "JoinPrefix";

            /// <summary>
            /// 
            /// </summary>
            protected override void ProcessRequest()
            {
                string sourcePrefix = QueryString.Get<string>(PARAM_SOURCE_PREFIX);
                string entityName = QueryString.Get<string>(PARAM_ENTITY);
                ExpressionResource expressionResource = Kernel.Plain.Deserialize<ExpressionResource>(ReadPostInput());

                JsonDictionary results = new JsonDictionary();

                string joinPrefix;
                if (QueryString.TryGet(PARAM_RELATION_PREFIX, out joinPrefix))
                {
                    results.Add("bfields", GetBfields(RunningContext, expressionResource, sourcePrefix, entityName, joinPrefix));
                }
                else
                {
                    JsonArray joinSequencesJson = GetJoins(RunningContext, entityName);
                    results.Add("joins", joinSequencesJson)
                        .Add("bfields", GetBfields(RunningContext, expressionResource, sourcePrefix, entityName, string.Empty));
                }

                ReturnPlain(results.ToString());
            }
        }

        #endregion
    }
}