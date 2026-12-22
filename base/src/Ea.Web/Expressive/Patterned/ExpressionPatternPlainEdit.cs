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
using System.Text;
using Ea.Expressive;
using Ea.Json;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ExpressionPatternPlainEdit : AbstractExpressionPatternEdit<IExpressionPattern>
    {
        const string JS = @"(function(btn, input, options){
  let insertPos = -1;
  function insert(expression, offset){
    let v = input.val();
    if(insertPos >= 0 && expression){
      input.val(v.slice(0, insertPos) + expression + v.slice(insertPos));
      insertPos += expression.length + (offset || 0);
    }else{
      input.val(v + expression);
      insertPos = input.val().length;
    }
  }
  var expressionInsert = new Ea.ExpressionInsert(options, insert);
  btn.on('click', function(){
    insertPos = input.get(0).selectionStart;
    expressionInsert.open();
});
})";
        private HtmlInputString input;
        private HtmlClientButton button;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();
            input.InitialValue = Expression.ToString();

            Script.RegisterAfterJs(new JavascriptBuilder(JS).Append("(")
                .JQuery(button)
                .Comma().JQuery(input)
                .Comma().Append(new JsonObject()
                                    .Add("expressionResource", CreateExpressionResourceJson(EditExpressionResource))
                                    .Add("specialStandards", CreateParameters(EditExpressionResource)))
                .Append(");"));
        }

        #region 创建参数表达式Json

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        private JsonArray CreateParameters(ExpressionResource expressionResource)
        {
            JsonArray root = new JsonArray();
            foreach ((IParameter, string) pamameter in SortedDataItemResources.GetParameters(expressionResource))
            {
                root.Add(new JsonObject()
                            .AddValue("displayName", pamameter.Item1.GetDisplayName(RunningContext))
                            .AddValue("group", GetString(pamameter.Item1.ParameterType))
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
        private JsonObject CreateExpressionResourceJson(ExpressionResource expressionResource)
        {
            JsonObject root = new JsonObject();
            string defaultEntityName = null, defaultSourcePrefix = null;

            // 序列化内容
            root.AddValue("serialization", Kernel.Plain.Serialize(expressionResource));

            SortedDataItemResources sdirs = new(expressionResource);

            // 查询量
            JsonArray queriables = new JsonArray();
            foreach ((DataItemResource, string) queriable in sdirs.GetQueriables())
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
                                              .Add("joins", PropertyExpressionEdit.GetJoins(RunningContext, defaultEntityName))
                                              .Add("bfields", PropertyExpressionEdit.GetBfields(RunningContext, expressionResource, defaultSourcePrefix, defaultEntityName, null)));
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
        protected override object[] FormCssNames
        {
            get { return new object[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateFormControls(ControlCollection container)
        {
            HtmlDiv inputGroup = new HtmlDiv()
                .AddCss(InputGroupCssName.InputGroup)
                .AppendTo<HtmlDiv>(container);

            inputGroup.Controls.Add(input = new HtmlInputString());
            input.PostBackValueEnable = false;
            input.IsShowClientId = true;

            inputGroup.Controls.Add(button = new HtmlClientButton());
            button.SetContent(GetString(UsualText.Insert));
            button.AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary);
            button.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            string expressionString;
            if (input.TryGetPostBackValue(out expressionString))
            {
                expression = ExpressionParser.Parse(Kernel, expressionString);
                return expression != null;
            }

            expression = null;
            return false;
        }
    }
}
