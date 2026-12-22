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
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.UI;
using Ea.Data.Expressive.Patterned;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 模式条件编辑页面
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_RESOURCE, typeof (string), false)]
    [QueryString(PARAM_EXPRESSION, typeof (Expression), false)]
    [QueryString(PARAM_CALLBACK, typeof (string), true)]
    [QueryString(PARAM_TOALIAS, typeof(bool), false)]
    [GuidAttribute("b7d37403-3a02-490b-95f4-f8d3b2bc0fa2")] //0374d3b7023a0b4995f4f8d3b2bc0fa2
    public sealed class ConditionEditPage : AbstractPageControl
    {
        const string GET_PARAMS = @"(function(callback, resourceInput, expressionInput){
$('#' + resourceInput).val(Ea.getOpener()[callback].getResource());
$('#' + expressionInput).val(Ea.getOpener()[callback].getExpression());
Ea.pb(expressionInput);
})";

        internal const string PARAM_EXPRESSION = "e";
        internal const string PARAM_RESOURCE = "r";
        internal const string PARAM_CALLBACK = "c";
        /// <summary>
        /// 转换为别名，默认为真
        /// </summary>
        internal const string PARAM_TOALIAS = "ta";

        private const string DATA_NAME_EXPRESSION = "Expression";

        private readonly HtmlInputString expressionResourceInput;
        private readonly HtmlInputString currentExpressionInput;
        private readonly HtmlInputString actionInput;
        private readonly HtmlInputString coordinatesInput;
        private DynamicArea dynamicArea;
        private HtmlDiv operationPanelContainer;
        private HtmlClientButton viewExpressionButton;
        private HtmlA viewExpressionResourceButton;
        private HtmlClientButton clearButton;
        private HtmlClientButton cancelButton;
        private FlowCellPanel treePanel;

        private Expression currentExpressionRoot;
        private ExpressionResource editExpressionResource;

        /// <summary>
        /// 逻辑表达式编辑页面
        /// </summary>
        public ConditionEditPage()
        {
            // 当前表达式资源
            Controls.Add(expressionResourceInput = new HtmlInputString(HtmlInputType.Hidden));
            expressionResourceInput.IsShowClientId = true;
            // 当前表达式
            Controls.Add(currentExpressionInput = new HtmlInputString(HtmlInputType.Hidden));
            currentExpressionInput.IsShowClientId = true;
            currentExpressionInput.PostBackValueEnable = false;
            // 要执行的动作
            Controls.Add(actionInput = new HtmlInputString(HtmlInputType.Hidden));
            actionInput.IsShowClientId = true;
            actionInput.PostBackValueEnable = false;
            // 记住当前位置
            Controls.Add(coordinatesInput = new HtmlInputString(HtmlInputType.Hidden));
            coordinatesInput.IsShowClientId = true;
            coordinatesInput.PostBackValueEnable = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>  
        private ExpressionResource GetEditExpressionResource()
        {
            if (editExpressionResource == null)
            {
                if (IsPostBack)
                {
                    editExpressionResource = Kernel.Plain.Deserialize<ExpressionResource>(expressionResourceInput.GetPostBackValue());
                }
                else
                {
                    if (QueryString.Contains(PARAM_RESOURCE))
                    {
                        editExpressionResource = QueryString.Get<ExpressionResource>(PARAM_RESOURCE);
                    }
                    else
                    {
                        // 临时替代，等待二次传递的参数
                        editExpressionResource = new ExpressionResource(null);
                    }
                }
                editExpressionResource.Initialize(RunningContext);
            }
            return editExpressionResource;
        }

        /// <summary>
        /// 
        /// </summary>
        private Expression GetCurrentExpressionRoot()
        {
            if (currentExpressionRoot == null)
            {
                if (IsPostBack)
                {
                    string expressionString = currentExpressionInput.GetPostBackValue();
                    currentExpressionRoot = string.IsNullOrEmpty(expressionString) ? Expression.Empty : Kernel.Plain.Deserialize<Expression>(expressionString);
                }
                else
                {
                    if (QueryString.Contains(PARAM_EXPRESSION))
                    {
                        currentExpressionRoot = QueryString.Get<Expression>(PARAM_EXPRESSION, Expression.Empty);
                    }
                    else
                    {
                        currentExpressionRoot = Expression.Empty;
                    }
                }
            }
            return currentExpressionRoot;
        }

        /// <summary>
        /// 是否需要二次获取参数值（即参数太长，无法通过url传参，需要通过js调用获取）
        /// </summary>
        /// <returns></returns>
        private bool IsNeedGetParams()
        {
            return !IsPostBack && !QueryString.Contains(PARAM_RESOURCE);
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
            Expression expressionRoot = GetCurrentExpressionRoot();
            current.Set(DATA_NAME_EXPRESSION, expressionRoot);

            // 预先收集由表达式模式编辑控件产生的替换任务
            EnsureChildControls();
            List<ExpressionReplacement> replacements;
            current.Set(replacements = new List<ExpressionReplacement>());
            ProdromalCollect(current);
            if (replacements.Count > 0)
            {
                expressionRoot = expressionRoot.Replace(delegate(Expression _expression)
                                                                         {
                                                                             foreach(ExpressionReplacement replacement in replacements)
                                                                             {
                                                                                 if (ReferenceEquals(_expression, replacement.Current))
                                                                                 {
                                                                                     return replacement.Replacing;
                                                                                 }
                                                                             }
                                                                             return _expression;
                                                                         });
            }

            // 需要选中的坐标
            int[] selectedCoordinates;
            Expression expression = expressionRoot;
            // 处理动作
            if (IsPostBack)
            {
                string coordinatesString = coordinatesInput.GetPostBackValue();
                selectedCoordinates = string.IsNullOrEmpty(coordinatesString) ? CUtil.EmptyInt32s : Kernel.Plain.Deserialize<int[]>(coordinatesString);
                string actionJsonString = actionInput.GetPostBackValue();
                if (!string.IsNullOrEmpty(actionJsonString))
                {
                    JsonArray actionJson = JsonNode.Parse(actionJsonString).AsArray();
                    string action = (string)actionJson[0].AsValue().Value;
                    switch (action)
                    {
                        case "insert":
                            expression = ExecuteInsert(expressionResource, expressionRoot, actionJson, ref selectedCoordinates);
                            break;

                        // 否包装
                        case "not":
                            expression = ExecuteNot(expressionResource, expressionRoot, actionJson, out selectedCoordinates);
                            break;

                        case "remove":
                            expression = ExecuteRemove(expressionResource, expressionRoot, actionJson, ref selectedCoordinates);
                            break;
                    }
                }
            }
            else
            {
                selectedCoordinates = CUtil.EmptyInt32s;
            }

            Tree<FlattenedExpression> tree = new ExpressionPatternFlatter(Kernel, expression).Flatten(RunningContext, expressionResource);
            current.Set(tree);
            current.Set(selectedCoordinates);
            current.Set(PARAM_TOALIAS, QueryString.Get<bool>(PARAM_TOALIAS, true));
        }

        #region 插入表达式到指定位置

        /// <summary>
        /// 插入表达式到指定位置
        /// </summary>
        /// <param name="resource"></param>
        /// <param name="current"></param>
        /// <param name="actionJson"></param>
        /// <param name="selectedCoordinates"></param>
        /// <returns></returns>
        private Expression ExecuteInsert(ExpressionResource resource, Expression current, JsonArray actionJson, ref int[] selectedCoordinates)
        {
            string insertExpressionString = (string)actionJson[3].AsValue().Value;
            if (string.IsNullOrEmpty(insertExpressionString))
            {
                return current;
            }
            Expression insertExpression = Kernel.Plain.Deserialize<Expression>(insertExpressionString);

            Tree<FlattenedExpression> tree = new ExpressionPatternFlatter(Kernel, current).Flatten(RunningContext, resource);
            if (tree.Value.Expression.IsEmpty)
            {
                selectedCoordinates = new int[0];
                return insertExpression;
            }

            Expression root = tree.Value.Expression;
            string coordinatesString = (string)actionJson[1].AsValue().Value;
            Expression insertTarget;
            int[] targetCoordinates;
            if (string.IsNullOrEmpty(coordinatesString))
            {
                targetCoordinates = new int[0];
                insertTarget = root;
            }
            else
            {
                targetCoordinates = Kernel.Plain.Deserialize<int[]>(coordinatesString);
                insertTarget = tree.Find(targetCoordinates).Value.Expression;
            }

            string @operator = (string) actionJson[2].AsValue().Value;
            bool newLevel;
            Expression replaced;
            switch(@operator)
            {
                case "&&":
                    newLevel = !(insertTarget.Parent is AndExpression);
                    replaced = root.Replace(delegate(Expression expression)
                                                  {
                                                      return ReferenceEquals(expression, insertTarget) ? Expression.And(insertTarget, insertExpression) : expression;
                                                  });
                    break;

                case "||":
                    newLevel = !(insertTarget.Parent is OrExpression);
                    replaced = root.Replace(delegate(Expression expression)
                                                  {
                                                      return ReferenceEquals(expression, insertTarget) ? Expression.Or(insertTarget, insertExpression) : expression;
                                                  });
                    break;

                default:
                    throw new NotSupportedException(@operator);
            }

            if (newLevel)
            {
                selectedCoordinates = new int[targetCoordinates.Length + 1];
                Array.Copy(targetCoordinates, 0, selectedCoordinates, 0, targetCoordinates.Length);
                selectedCoordinates[selectedCoordinates.Length - 1] = 1;
            }
            else
            {
                // 新加入的表达式关系与插入点表达式的关系一致，插入到同一层
                selectedCoordinates = new int[targetCoordinates.Length];
                Array.Copy(targetCoordinates, 0, selectedCoordinates, 0, targetCoordinates.Length);
                selectedCoordinates[selectedCoordinates.Length - 1] = targetCoordinates[targetCoordinates.Length - 1] + 1;
            }

            return replaced;
        }

        #endregion

        #region 删除指定位置的表达式

        /// <summary>
        /// 删除指定位置的表达式
        /// </summary>
        /// <param name="resource"></param>
        /// <param name="current"></param>
        /// <param name="actionJson"></param>
        /// <param name="selectedCoordinates"></param>
        private Expression ExecuteRemove(ExpressionResource resource, Expression current, JsonArray actionJson, ref int[] selectedCoordinates)
        {
            Tree<FlattenedExpression> tree = new ExpressionPatternFlatter(Kernel, current).Flatten(RunningContext, resource);
            if (tree.Value.Expression.IsEmpty)
            {
                selectedCoordinates = CUtil.EmptyInt32s;
                return tree.Value.Expression;
            }

            Expression root = tree.Value.Expression;
            string coordinatesString = (string)actionJson[1].AsValue().Value;

            if (string.IsNullOrEmpty(coordinatesString))
            {
                selectedCoordinates = CUtil.EmptyInt32s;
                return Expression.Empty;
            }

            int[] coordinates = Kernel.Plain.Deserialize<int[]>(coordinatesString);
            Tree<FlattenedExpression> targetTreeNode = tree.Find(coordinates);
            Expression removeTarget = targetTreeNode.Value.Expression;

            // 找出待删除节点的上级节点，并选中，需要特别考虑上级为否表达式的情况
            Tree<FlattenedExpression> treeNode = targetTreeNode.Parent;
            while(treeNode != null)
            {
                if (!(treeNode.Value.Expression is NotExpression))
                {
                    selectedCoordinates = TreeUtil.GetCoordinates(treeNode);
                    break;
                }
                treeNode = treeNode.Parent;
            }

            if (IsEquals(root, removeTarget))
            {
                selectedCoordinates = CUtil.EmptyInt32s;
                return Expression.Empty;
            }

            return root.Replace(delegate(Expression expression)
                                 {
                                     OrExpression or = expression as OrExpression;
                                     if (or != null)
                                     {
                                         if (IsEquals(or.Left, removeTarget))
                                         {
                                             return or.Right;
                                         }
                                         return IsEquals(or.Right, removeTarget) ? or.Left : expression;
                                     }

                                     AndExpression and = expression as AndExpression;
                                     if (and != null)
                                     {
                                         if (IsEquals(and.Left, removeTarget))
                                         {
                                             return and.Right;
                                         }
                                         return IsEquals(and.Right, removeTarget) ? and.Left : expression;
                                     }

                                     return expression;
                                 });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="removeTarget"></param>
        /// <returns></returns>
        private static bool IsEquals(Expression expression, Expression removeTarget)
        {
            if (ReferenceEquals(expression, removeTarget))
            {
                return true;
            }

            NotExpression not = expression as NotExpression;
            return not != null && IsEquals(not.Left, removeTarget);
        }

        #endregion

        #region 增减否包装

        /// <summary>
        /// 增减否包装
        /// </summary>
        /// <param name="resource"></param>
        /// <param name="current"></param>
        /// <param name="actionJson"></param>
        /// <param name="selectedCoordinates"></param>
        private Expression ExecuteNot(ExpressionResource resource, Expression current, JsonArray actionJson, out int[] selectedCoordinates)
        {
            Tree<FlattenedExpression> tree = new ExpressionPatternFlatter(Kernel, current).Flatten(RunningContext, resource);
            if (tree.Value.Expression.IsEmpty)
            {
                selectedCoordinates = CUtil.EmptyInt32s;
                return tree.Value.Expression;
            }

            Expression root = tree.Value.Expression;
            bool isAdd = (bool)actionJson[1].AsValue().Value;
            string coordinatesString = (string)actionJson[2].AsValue().Value;
            Expression removeTarget;
            int[] coordinates;
            if (string.IsNullOrEmpty(coordinatesString))
            {
                coordinates = new int[0];
                removeTarget = root;
            }
            else
            {
                coordinates = Kernel.Plain.Deserialize<int[]>(coordinatesString);
                removeTarget = tree.Find(coordinates).Value.Expression;
            }

            if (isAdd)
            {
                // 增加否包装
                // 坐标应增加一层
                selectedCoordinates = new int[coordinates.Length + 1];
                Array.Copy(coordinates, selectedCoordinates, coordinates.Length);
                selectedCoordinates[selectedCoordinates.Length - 1] = 0;
                if (root == removeTarget)
                {
                    return new NotExpression(root);
                }
                return root.Replace(delegate(Expression expression)
                                              {
                                                  return ReferenceEquals(expression, removeTarget) ? new NotExpression(expression) : expression;
                                              });
            }

            // 去掉否包装
            // 去掉否包装后，坐标应减少一层
            selectedCoordinates = new int[coordinates.Length - 1];
            if (selectedCoordinates.Length > 0)
            {
                Array.Copy(coordinates, selectedCoordinates, selectedCoordinates.Length);
            }
            return root.Replace(delegate(Expression expression)
                                          {
                                              NotExpression not = expression as NotExpression;
                                              if (not != null)
                                              {
                                                  if (ReferenceEquals(not.Left, removeTarget))
                                                  {
                                                      return not.Left;
                                                  }
                                              }
                                              return expression;
                                          });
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
            current.Add<Tree<FlattenedExpression>>()
                .Add<ExpressionResource>()
                .Add<int[]>()
                .Add<List<ExpressionReplacement>>()
                .Add<Expression>(DATA_NAME_EXPRESSION)
                .Add<bool>(PARAM_TOALIAS);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();
            string callback = QueryString.Get<string>(PARAM_CALLBACK);

            // 取值并回发
            if (IsNeedGetParams())
            {
                Script.RegisterAfterJs(new JavascriptBuilder(GET_PARAMS).Append("(")
                    .String(callback)
                    .CommaString(expressionResourceInput.ClientId)
                    .CommaString(currentExpressionInput.ClientId)
                    .Append(");"));
            }

            ExpressionResource expressionResource = DataContext.Get<ExpressionResource>();
            expressionResourceInput.InitialValue = Kernel.Plain.Serialize(expressionResource);

            Tree<FlattenedExpression> tree = DataContext.Get<Tree<FlattenedExpression>>();
            CreateExpressionTree(dynamicArea.Controls, expressionResource, tree);

            if (!tree.Value.Expression.IsEmpty)
            {
                currentExpressionInput.InitialValue = tree.Value.Expression.ToString();
            }
            int[] selectCoordinates = DataContext.Get<int[]>();
            coordinatesInput.InitialValue = Plain.Serialize(selectCoordinates);

            // 清空要同时清掉显示文本（displayPlain/displayHtml），与提交回调的三个参数保持一致
            clearButton.AddAttribute(HtmlAttribute.Onclick, new StringBuilder()
                                                                                .Append("Ea.getOpener().").Append(callback).Append(".val('','','');")
                                                                                .Append("Ea.closeModal();")
                                                                                .ToString());
            cancelButton.AddAttribute(HtmlAttribute.Onclick, "Ea.closeModal();");

            // 查看表达式
            viewExpressionButton.AddAttribute(HtmlAttribute.Onclick, new JavascriptBuilder().Append("Ea.sourceViewer(")
                .JQuery(currentExpressionInput).Append(".val()")
                .CommaString("查看表达式")
                .Append(");").ToString());
            // 查看表达式资源
            viewExpressionResourceButton.SetResponder<ExpressionReferPage>().AddParameter(ExpressionReferPage.PARAM_RESOURCE, expressionResource)
                .SetModal(ModalSize.ExtraLarge, ModalReturnAction.None);

            // 特殊样板条件
            JsonArray specialsJson = new JsonArray();
            foreach(ISpecialExpressionPattern pattern in Kernel.Extension.CreateInstances<ISpecialExpressionPattern>())
            {
                try
                {
                    Expression specialExpression = pattern.CreateStandard(RunningContext, expressionResource);
                    if (specialExpression != null)
                    {
                        specialsJson.Add(new JsonObject()
                            .AddValue("displayName", Resource.GetString(pattern.GetType()) ?? (Resource.GetString(specialExpression.GetType()) ?? pattern.GetType().Name))
                            .AddValue("expression", specialExpression.ToString()));
                    }
                }
                catch
                {
                    continue;
                }
            }
            specialsJson.Sort((jo1, jo2) =>
            {
                return string.Compare(jo1.AsObject().GetValue<string>("displayName"), jo2.AsObject().GetValue<string>("displayName"));
            });

            JavascriptBuilder jsBuilder = new JavascriptBuilder().Append("Ea.PatternedConditionEdit.Page(")
                // 操作面板容器
                .String(operationPanelContainer.ClientId)
                // 动作输入
                .CommaString(actionInput.ClientId)
                // 坐标输入
                .CommaString(coordinatesInput.ClientId)
                // 表达式树呈现容器控件
                .CommaString(treePanel == null ? string.Empty : treePanel.ClientId)
                // 表达式资源
                .Comma(CreateExpressionResourceJson(expressionResource))
                // 特殊条件样板
                .Comma(specialsJson)
                // 表达式是否为空
                .Comma(JsUtil.ToJs(tree.Value.Expression.IsEmpty))
                // 当前选中坐标
                .CommaString(JsUtil.Escape(Plain.Serialize(selectCoordinates)))
                .RightBracketSemicolon();
            Script.RegisterAfterJs(jsBuilder.ToString());

            Script.RegisterModalCallback($"f{ClientId}", QueryString.Get<string>(PARAM_CALLBACK), "val", 3);
        }

        #region 创建表达式资源Json

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        private JsonObject CreateExpressionResourceJson(ExpressionResource expressionResource)
        {
            JsonObject root = new JsonObject();
            string defaultEntityName = null, defaultSourcePrefix = null;

            // 序列化内容
            root.AddValue("serialization", Kernel.Plain.Serialize(expressionResource));

            SortedDataItemResources sdirs = new(expressionResource);

            // 查询量
            JsonArray queriables = new JsonArray();
            foreach((DataItemResource, string) queriable in sdirs.GetQueriables())
            {
                queriables.Add(BuildVariableSource(queriable.Item1, expressionResource));
                if (defaultEntityName == null)
                {
                    defaultEntityName = queriable.Item1.GetSpec<Entity>().Name;
                    defaultSourcePrefix = queriable.Item2;
                }
            }
            root.Add("queriables", queriables);

            // 变量
            JsonArray variables = new JsonArray();
            foreach ((DataItemResource, string) variable in sdirs.GetVariables())
            {
                variables.Add(BuildVariableSource(variable.Item1, expressionResource));
                if (defaultEntityName == null)
                {
                    defaultEntityName = variable.Item1.GetSpec<Entity>().Name;
                    defaultSourcePrefix = variable.Item2;
                }
            }
            root.Add("variables", variables);

            if (!String.IsNullOrEmpty(defaultEntityName))
            {
                root.Add("default", new JsonObject()
                                              .Add("joins", GetJoins(RunningContext, defaultEntityName))
                                              .Add("bfields", GetBfields(RunningContext, expressionResource, defaultSourcePrefix, defaultEntityName, null)));
            }

            return root;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dir"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        private JsonObject BuildVariableSource(DataItemResource dir, ExpressionResource expressionResource)
        {
            string entityName = dir.GetSpec<Entity>().Name;
            return new JsonObject()
                .AddValue("name", dir.GetAliasOrGlobalName(expressionResource))
                .AddValue("entity", entityName)
                .AddValue("displayName", string.Format("{0} {1}", GetBentity(entityName).DisplayName.Get(RunningContext), dir.DisplayName.Get(RunningContext)));
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            // 参考
            viewExpressionResourceButton = new HtmlA();
            viewExpressionResourceButton.SetContent(GetString(UsualText.Ref))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnInfo)
                .AppendTo(head.Right);
            // 获取表达式
            viewExpressionButton = new HtmlClientButton();
            viewExpressionButton.SetContent("获取表达式", HtmlContentPosition.SpaceEnd)
                .SetIcon(Iconic.Icons.Eye)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnInfo)
                .AppendTo(head.Right);
            // 确定按钮
            new HtmlButton()
                .SetFollowupAction(ButtonFollowupAction.None)
                .AddSubmit(OkSubmit)
                .SetContent(GetString(UsualText.Ok), HtmlContentPosition.SpaceEnd)
                .SetIcon(Iconic.Icons.Checkmark)
                .SetContentPosition(HtmlContentPosition.SpaceEnd)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo(head.Right);
            // 清空按钮
            clearButton = new HtmlClientButton();
            clearButton.IsShowClientId = true;
            clearButton.SetContent(GetString(UsualText.Clear), HtmlContentPosition.SpaceEnd)
                .SetIcon(Iconic.Icons.Trash)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnWarning)
                .AppendTo(head.Right);
            // 取消按钮
            cancelButton = new HtmlClientButton();
            cancelButton.IsShowClientId = true;
            cancelButton.SetContent(GetString(UsualText.Cancel))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary)
                .AppendTo(head.Right);


            HtmlDiv body = CreateBody(Controls);

            body.Controls.Add(dynamicArea = new DynamicArea());

            // 操作面板
            body.Controls.Add(operationPanelContainer = new HtmlDiv());
            operationPanelContainer.IsShowClientId = true;
            operationPanelContainer.AddCss(ConditionEditPageCssName.OperationPanel);

            // 底部面板
            HtmlDiv centerPanel = new HtmlDiv().AddCss(ConditionEditPageCssName.BottomPanel).AppendTo<HtmlDiv>(body.Controls);
            // 确定按钮
            new HtmlButton()
                .SetFollowupAction(ButtonFollowupAction.None)
                .AddSubmit(OkSubmit)
                .SetContent(GetString(UsualText.Ok), HtmlContentPosition.SpaceEnd)
                .SetIcon(Iconic.Icons.Checkmark)
                .SetContentPosition(HtmlContentPosition.SpaceEnd)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo(centerPanel.Controls);

            if (!IsPostBack)
            {
                return;
            }

            ExpressionResource expressionResource = GetEditExpressionResource();
            Expression expression = GetCurrentExpressionRoot();
            Tree<FlattenedExpression> tree = new ExpressionPatternFlatter(Kernel, expression).Flatten(RunningContext, expressionResource);
            CreateExpressionTree(dynamicArea.Controls, expressionResource, tree);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void OkSubmit(object sender, ButtonEventArgs args)
        {
            ExpressionResource expressionResource = DataContext.Get<ExpressionResource>(); 
            Tree<FlattenedExpression> tree = DataContext.Get<Tree<FlattenedExpression>>();
            Expression expression;
            if (DataContext.Get<bool>(PARAM_TOALIAS))
            {
                expression = VariableExpression.ToAlias(tree.Value.Expression, expressionResource);
            }
            else
            {
                // 不使用别名，比如内嵌条件
                expression = tree.Value.Expression;
            }
            string expressionString = expression.IsEmpty ? string.Empty : expression.ToString();

            HttpContext.WriteJson4Func($"f{ClientId}",
                new JsonArray()
                    .Add(expressionString)
                    .Add(expression?.GetDisplayPlain(RunningContext, expressionResource))
                    .Add(expression?.GetDisplayHtml(RunningContext, expressionResource))
                    );

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="expressionResource"></param>
        /// <param name="tree"></param>
        private void CreateExpressionTree(ControlCollection container, ExpressionResource expressionResource, Tree<FlattenedExpression> tree)
        {
            if (container.Count > 0)
            {
                container.Clear();
            }

            if (tree.Value.Expression.IsEmpty)
            {
                return;
            }

            treePanel = new FlowCellPanel();
            container.Add(Create<HtmlDiv>(treePanel).AddCss(ConditionEditPageCssName.ExpressionTreePanel));
            treePanel.IsShowClientId = true;
            treePanel.AddCss(ConditionEditPageCssName.ExpressionTree);

            TreePanelHelper helper = new TreePanelHelper(Kernel, expressionResource, tree);
            treePanel.Columns = Formatter.Repeat("*", helper.MaxLevel + 1, Formatter.COMMA);

            foreach(Tree<FlattenedExpression> treeNode in tree)
            {
                helper.CreateCell(Kernel, treePanel, treeNode);
            }
        }

        #region 表达式树构造辅助类

        /// <summary>
        /// 表达式树构造辅助类
        /// </summary>
        private sealed class TreePanelHelper
        {
            private readonly int maxLevel;
            private readonly ExpressionResource expressionResource;
            private readonly Dictionary<Tree<FlattenedExpression>, int> leaves = new Dictionary<Tree<FlattenedExpression>, int>();
            private readonly ProductFactory editFactory;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="expressionResource"></param>
            /// <param name="tree"></param>
            public TreePanelHelper(Kernel kernel, ExpressionResource expressionResource, Tree<FlattenedExpression> tree)
            {
                editFactory = ProductFactory.GetCached<AbstractExpressionPatternEdit>(kernel, AddinTypes.Web);
                this.expressionResource = expressionResource;
                foreach (Tree<FlattenedExpression> item in tree)
                {
                    int level = TreeUtil.GetLevel(item);
                    if (maxLevel < level)
                    {
                        maxLevel = level;
                    }
                    CalculateLeaves(item);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="item"></param>
            private void CalculateLeaves(Tree<FlattenedExpression> item)
            {
                if (item.Children.Count > 0)
                {
                    leaves[item] = 0;
                    return;
                }

                Tree<FlattenedExpression> parent = item.Parent;
                while (parent != null)
                {
                    leaves[parent] = leaves[parent] + 1;
                    parent = parent.Parent;
                }
            }

            /// <summary>
            /// 
            /// </summary>
            public int MaxLevel
            {
                get { return maxLevel; }
            }

            /// <summary>
            /// 创建浮动格
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="cellPanel"></param>
            /// <param name="treeNode"></param>
            public void CreateCell(Kernel kernel, FlowCellPanel cellPanel, Tree<FlattenedExpression> treeNode)
            {
                int[] coordinates = TreeUtil.GetCoordinates(treeNode);

                if (treeNode.Children.Count > 0)
                {
                    CreateLogicalExpression(cellPanel, treeNode, coordinates);
                }
                else
                {
                    CreateExpressionEditable(kernel, cellPanel, treeNode, coordinates);
                }
            }

            /// <summary>
            /// 创建逻辑表达式单元格
            /// </summary>
            /// <param name="flexPanel"></param>
            /// <param name="treeNode"></param>
            /// <param name="coordinates"></param>
            private void CreateLogicalExpression(FlowCellPanel flexPanel, Tree<FlattenedExpression> treeNode, int[] coordinates)
            {
                FlowCell cell = CreateCell();
                flexPanel.Body.Add(cell);

                cell.Rowspan = leaves[treeNode];
                SetCellAttributes(cell, treeNode.Value.Expression, coordinates);

                SetLogicalExpression((LogicalExpression)treeNode.Value.Expression, cell);
            }

            /// <summary>
            /// 创建表达式编辑单元格
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="flexPanel"></param>
            /// <param name="treeNode"></param>
            /// <param name="coordinates"></param>
            private void CreateExpressionEditable(Kernel kernel, FlowCellPanel flexPanel, Tree<FlattenedExpression> treeNode, int[] coordinates)
            {
                FlowCell cell = CreateCell();
                flexPanel.Body.Add(cell);
                cell.AddCss(ConditionEditPageCssName.CellPattern);

                SetCellAttributes(cell, treeNode.Value.Expression, coordinates);
                cell.Colspan = MaxLevel - TreeUtil.GetLevel(treeNode) + 1;

                cell.Controls.Add(CreateEdit(kernel, treeNode.Value));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="flattenedExpression"></param>
            /// <returns></returns>
            private Control CreateEdit(Kernel kernel, FlattenedExpression flattenedExpression)
            {
                Type editType;
                AbstractExpressionPatternEdit edit;
                if (flattenedExpression.Pattern != null && editFactory.TryFind(flattenedExpression.Pattern.GetType(), out editType))
                {
                    edit = kernel.CreateInstance<AbstractExpressionPatternEdit>(editType);
                }
                else
                {
                    edit = new ExpressionPatternPlainEdit();
                }
                edit.Set(expressionResource, flattenedExpression.Expression, flattenedExpression.Pattern);
                return edit;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="logicalExpression"></param>
            /// <param name="cell"></param>
            private static void SetLogicalExpression(LogicalExpression logicalExpression, FlowCell cell)
            {
                if (logicalExpression is AndExpression)
                {
                    cell.Controls.Add(new HtmlText("与"));
                    cell.AddCss(ConditionEditPageCssName.CellAnd);
                }
                else if (logicalExpression is OrExpression)
                {
                    cell.Controls.Add(new HtmlText("或"));
                    cell.AddCss(ConditionEditPageCssName.CellOr);
                }
                else
                {
                    cell.Controls.Add(new HtmlText("否"));
                    cell.AddCss(ConditionEditPageCssName.CellNot);
                }
            }

            /// <summary>
            /// 设置插入点属性
            /// </summary>
            /// <param name="cell"></param>
            /// <param name="expression"></param>
            /// <param name="coordinates"></param>
            private static void SetCellAttributes(FlowCell cell, Expression expression, int[] coordinates)
            {
                cell.AddAttribute("coordinates", Plain.Serialize(coordinates));
                if (expression.Parent is NotExpression)
                {
                    cell.AddAttribute("unwrap-not", "1");
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            private static FlowCell CreateCell()
            {
                FlowCell cell = new FlowCell();
                cell.IsShowClientId = true;
                return cell;
            }
        }

        #endregion

        #region 内嵌类 - 动态区域隔离容器

        /// <summary>
        /// 动态区域隔离容器
        /// </summary>
        private sealed class DynamicArea: Control, INamingContainer
        {
        }

        #endregion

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
                joinSequencesJson.Add(new JsonObject()
                                                      .AddValue("joinPrefix", joinSequence.ToString())
                                                      .AddValue("displayName", JoinSequenceUtil.GetDisplayName(runningContext, joinSequence)));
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
                JsonArray patterns = GetPatterns(runningContext, expressionResource, sourcePrefix, joinPrefix, bfield);
                if (patterns.Count > 0)
                {
                    results.Add(new JsonObject()
                                        .AddValue("name", bfield.Name)
                                        .AddValue("displayName", bfield.GetDesigningDisplayName(runningContext))
                                        .Add("patterns", patterns));
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        private static JsonArray GetPatterns(IRunningContext runningContext, ExpressionResource expressionResource, string sourcePrefix, string joinPrefix, Bfield bfield)
        {
            BfieldExpressionPatternManager patternManager = BfieldExpressionPatternManager.GetInstance(runningContext.Kernel);
            JsonArray results = new JsonArray();
            foreach (Duality<IBfieldExpressionPattern, Expression> pattern in patternManager.Match(runningContext, expressionResource, sourcePrefix, joinPrefix, bfield))
            {
                results.Add(new JsonObject()
                                    .AddValue("displayName", runningContext.Kernel.Resource.GetString(pattern.One.GetType()) ?? pattern.One.GetType().FullName)
                                    .AddValue("template", pattern.Two.ToString()));
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        [QueryString(PARAM_SOURCE_PREFIX, typeof(string), true)]
        [QueryString(PARAM_ENTITY, typeof(string), true)]
        [QueryString(PARAM_RELATION_PREFIX, typeof(string), false)]
        [GuidAttribute("b7d37403-8242-43a4-9ebb-3abdbfa2fb96")] //0374d3b74282a4439ebb3abdbfa2fb96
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
                ExpressionResource expressionResource = Kernel.Plain.Deserialize<ExpressionResource>(ReadPostInput()).Initialize(RunningContext);

                JsonObject results = new JsonObject();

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

                ReturnPlain(results.ToJsonString());
            }
        }

        #endregion
    }
}