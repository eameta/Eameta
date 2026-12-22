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
using Ea.Data.Expressive.Patterned;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Json;
using Ea.Web.UI;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyExpressionEdit<TData> : PropertyExpressionEdit
    {
        const string JS = @"(function(btn, textarea, options){
  let insertPos = -1;
  function insert(expression, offset){
    let v = textarea.val();
    if(insertPos >= 0 && expression){
      textarea.val(v.slice(0, insertPos) + expression + v.slice(insertPos));
      insertPos += expression.length + (offset || 0);
    }else{
      textarea.val(v + expression);
      insertPos = textarea.val().length;
    }
  }
  var expressionInsert = new Ea.ExpressionInsert(options, insert);
  btn.on('click', function(){
    insertPos = textarea.get(0).selectionStart;
    expressionInsert.open();
  });
})";

        const string TOGGLE_JS = @"(function(usualSelect, insertBtn, editArea){
    function toggle(){
        if (usualSelect.val()==='nonselectxiwtgpa5i8az9uyxe'){
            insertBtn.show();
            editArea.show();
        }else{
            insertBtn.hide();
            editArea.hide();
        }
    }
    usualSelect.change(toggle);
    toggle();
})";

        private readonly HtmlSelect<string> usualExpressionSelect;
        private readonly bool disableUsual;
        private readonly HtmlDiv container;
        private readonly HtmlTextArea textArea;
        private List<DisplayNamedExpressions> usualExpressions;
        private List<IParameter> usualParameters;

        private readonly HtmlClientButton insertButton;
        private readonly HtmlA helperEntry;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyExpressionEdit(string propertyName) : this(propertyName, false)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="disableUsual"></param>
        public PropertyExpressionEdit(string propertyName, bool disableUsual)
        {
            PropertyName = propertyName;
            this.disableUsual = disableUsual;

            if (!disableUsual)
            {
                Controls.Add(usualExpressionSelect = new HtmlSelect<string>());
                usualExpressionSelect.NonselectOptionEnable = true;
                usualExpressionSelect.IsShowClientId = true;
                usualExpressionSelect.SortEnable = false;
                usualExpressionSelect.AddCss(SizingCssName.WAuto);
            }

            // 插入表达式
            insertButton = new HtmlClientButton()
                .SetIcon(Iconic.Bicons.BoxArrowDown)
                .SetContentPosition(HtmlContentPosition.SpaceEnd)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline, SpacingCssName.MS2)
                .SetIsShowClientId(true)
                .AppendTo<HtmlClientButton>(Controls);

            // 帮助
            helperEntry = new HtmlA()
                .SetEnableHistory(false)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnLink, BtnCssName.BtnInline, SpacingCssName.MS2)
                .AppendTo<HtmlA>(Controls);

            Controls.Add(container = new HtmlDiv());
            container.IsShowClientId = true;
            container.AddCss(SpacingCssName.MT1);

            container.Controls.Add(textArea = new HtmlTextArea());
            textArea.IsShowClientId = true;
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
        /// 
        /// </summary>
        public string EmptyExpressionText
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PropertyExpressionEdit<TData> SetDataName(string value)
        {
            DataName = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource EditExpressionResource
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PropertyExpressionEdit<TData> SetEditExpressionResource(ExpressionResource value)
        {
            EditExpressionResource = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public List<DisplayNamedExpressions> UsualExpressions
        {
            get { return usualExpressions ??= new List<DisplayNamedExpressions>(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void AddDefaultVariableFields(IRunningContext runningContext)
        {
            DataItemResource dataItemResource;
            if (EditExpressionResource.Variables.TryGet(string.Empty, out dataItemResource))
            {
                Bentity bentity;
                if (!dataItemResource.TryGetSpec(out bentity))
                {
                    bentity = runningContext.Service<IBentityService>().Get(dataItemResource.GetSpec<Entity>().Name);
                }

                foreach (Bfield bfield in bentity.Fields)
                {
                    foreach (EntityField field in bfield.EntityFields)
                    {
                        UsualExpressions.Add(new DisplayNamedExpressions(bfield.DisplayName.Get(runningContext), field.ToExpression()));
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public List<IParameter> UsualParameters
        {
            get { return usualParameters ??= new List<IParameter>(); }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            TData target = DataContext.Get<TData>(DataName);
            Expression expression = Eval.Do<Expression>(Kernel, target, PropertyName);

            textArea.InitialValue = Expression.IsNullOrEmpty(expression) ? null : VariableExpression.ToAlias(expression, EditExpressionResource).ToString();

            if (EditExpressionResource == null && target is IMetaModel metaModel)
            {
                EditExpressionResource = metaModel.ExpressionResource;
            }

            if (EditExpressionResource == null)
            {
                SetVisible(false);
                return;
            }

            // 插入按钮
            insertButton.SetContent(GetString(UsualText.Insert));
            Script.RegisterAfterJs(new JavascriptBuilder(JS).Append("(")
                .JQuery(insertButton)
                .Comma().JQuery(textArea)
                .Comma().Append(new JsonObject()
                                    .Add("expressionResource", CreateExpressionResourceJson(RunningContext, EditExpressionResource))
                                    .Add("specialStandards", CreateParameters(RunningContext, EditExpressionResource)))
                .Append(");"));

            // 帮助
            helperEntry.SetResponder<ExpressionReferPage>().AddParameter(ExpressionReferPage.PARAM_RESOURCE, EditExpressionResource)
                .SetModal(ModalSize.ExtraLarge, ModalReturnAction.None).SetContent(GetString(UsualText.Help));

            // 常用表达式
            if (!disableUsual)
            {
                usualExpressionSelect.NonselectOptionText = "自定义表达式 ..";

                // 空值
                usualExpressionSelect.AddOption(EmptyExpressionText ?? GetString(UsualText.PleaseSelectAngleBrackets), Kernel.Plain.Serialize(Expression.Empty));

                // 常用直接值
                foreach (DisplayNamedExpressions usualExpression in UsualExpressions)
                {
                    string group = usualExpression.Group ?? "常用变量";
                    string text = $"{usualExpression.DisplayName}";
                    usualExpressionSelect.Options.Add(new ControlDataItem<string>(text, Kernel.Plain.Serialize(usualExpression.Expressions), group)
                    {
                        Subtext = $"{usualExpression.Expressions[0]}"
                    });
                }

                // 参数
                foreach (IParameter parameter in UsualParameters)
                {
                    string group = GetString(parameter.ParameterType);
                    string text = $"{parameter.GetDisplayName(RunningContext)}";
                    usualExpressionSelect.Options.Add(new ControlDataItem<string>(text, ParameterExpression.PREFIX + parameter.Name, group)
                    {
                        Subtext = $"{ParameterExpression.PREFIX}{parameter.Name}"
                    });
                }

                usualExpressionSelect.InitialValue = expression == null ? Expression.Empty.ToString() : expression.ToString();

                JavascriptBuilder jsBuilder = new JavascriptBuilder(TOGGLE_JS)
                    .Append("(")
                    .JQuery(usualExpressionSelect)
                    .Comma().JQuery(insertButton)
                    .Comma().JQuery(container)
                    .Append(");");
                Script.RegisterAfterJs(jsBuilder);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool IsPostBack => base.IsPostBack && Form.Contains(textArea.UniqueId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            if (!IsPostBack)
            {
                return;
            }

            string expressionString = null;
            // 控件不显示时，不收集数据
            if (!disableUsual)
            {
                usualExpressionSelect.TryGetPostBackValue(out expressionString);
            }

            if (expressionString == null || expressionString == Expression.EmptyExpressionString)
            {
                // 自定义表达式
                textArea.TryGetPostBackValue(out expressionString);
            }

            TData target = DataContext.Get<TData>(DataName);
            if (string.IsNullOrEmpty(expressionString))
            {
                Eval.SetProperty(Kernel, target, PropertyName, null);
                return;
            }

            Expression expression = ExpressionParser.Parse(Kernel, expressionString);
            if (Expression.IsNullOrEmpty(expression))
            {
                Eval.SetProperty(Kernel, target, PropertyName, null);
            }
            else
            {
                Eval.SetProperty(Kernel, target, PropertyName, VariableExpression.ToAlias(expression, EditExpressionResource));
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class PropertyExpressionEdit : Control
    {
        #region 创建参数表达式Json

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public static JsonArray CreateParameters(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            JsonArray root = new JsonArray();
            foreach ((IParameter, string) pamameter in SortedDataItemResources.GetParameters(expressionResource))
            {
                root.Add(new JsonObject()
                            .AddValue("displayName", pamameter.Item1.GetDisplayName(runningContext))
                            .AddValue("group", runningContext.GetString(pamameter.Item1.ParameterType))
                            .AddValue("expression", ParameterExpression.PREFIX + pamameter.Item1.Name));
            }
            return root;
        }

        #endregion

        #region 创建表达式资源Json

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public static JsonObject CreateExpressionResourceJson(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            JsonObject root = new JsonObject();
            string defaultEntityName = null, defaultSourcePrefix = null;

            // 序列化内容
            root.AddValue("serialization", runningContext.Kernel.Plain.Serialize(expressionResource));

            SortedDataItemResources sdirs = new(expressionResource);

            // 查询量
            JsonArray queriables = new JsonArray();
            foreach ((DataItemResource, string) queriable in sdirs.GetQueriables())
            {
                queriables.Add(BuildVariableSource(runningContext, queriable.Item1, expressionResource));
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
                variables.Add(BuildVariableSource(runningContext, variable.Item1, expressionResource));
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
                                              .Add("joins", GetJoins(runningContext, defaultEntityName))
                                              .Add("bfields", GetBfields(runningContext, expressionResource, defaultSourcePrefix, defaultEntityName, null)));
            }

            return root;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dir"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        private static JsonObject BuildVariableSource(IRunningContext runningContext, DataItemResource dir, ExpressionResource expressionResource)
        {
            string entityName = dir.GetSpec<Entity>().Name;
            Bentity bentity = runningContext.Service<IBentityService>().Get(entityName);
            return new JsonObject()
                .AddValue("name", dir.GetAliasOrGlobalName(expressionResource))
                .AddValue("entity", entityName)
                .AddValue("displayName", string.Format("{0} {1}", bentity.DisplayName.Get(runningContext), dir.DisplayName.Get(runningContext)));
        }

        #endregion

        #region 方法及内嵌类 - 获取常用关系、表达式模式等

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        internal static JsonArray GetJoins(IRunningContext runningContext, string entityName)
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
        internal static JsonArray GetBfields(IRunningContext runningContext, ExpressionResource expressionResource, string sourcePrefix, string entityName, string joinPrefix)
        {
            string targetEntityName = entityName;
            if (!string.IsNullOrEmpty(joinPrefix))
            {
                JoinSequence joinSequence = JoinSequence.Parse(runningContext.Service<IEntityService>().Configurator, entityName, joinPrefix);
                targetEntityName = joinSequence.EndEntity.Name;
            }

            Bentity bentity = runningContext.Service<IBentityService>().Get(targetEntityName);
            JsonArray results = new JsonArray();
            foreach (Bfield bfield in bentity.Fields)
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
            JsonArray results = new JsonArray();
            bool isMultiple = bfield.EntityFields.Count > 1;
            int counter = 0;
            foreach (EntityField entityField in bfield.EntityFields)
            {
                counter++;
                results.Add(new JsonObject()
                                    .AddValue("displayName", isMultiple ? $"子项{counter}" : "子项")
                                    .AddValue("template", entityField.ToExpression(sourcePrefix, joinPrefix).ToString()));
            }
            return results;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        [QueryString(PARAM_ENTITY, typeof(string), true)]
        [QueryString(PARAM_SOURCE_PREFIX, typeof(string), true)]
        [QueryString(PARAM_RELATION_PREFIX, typeof(string), false)]
        [GuidAttribute("7a628a03-a39b-45e6-9162-b79f533b89eb")] //038a627a9ba3e6459162b79f533b89eb
        internal sealed class GetBentityExpressionInfo : AbstractHttpHandler
        {
            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_ENTITY = "Entity";

            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_SOURCE_PREFIX = "SourcePrefix";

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

    }
}