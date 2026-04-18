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

using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractConditionEdit : Control
    {
        private readonly HtmlInputString expressionInput;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractConditionEdit(): base(DataResourceCreatingType.Inherit)
        {
            Controls.Add(expressionInput = new HtmlInputString(HtmlInputType.Hidden));
            expressionInput.IsShowClientId = true;
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public Expression InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式资源
        /// </summary>
        public ExpressionResource EditExpressionResource
        {
            get;
            set;
        }

        /// <summary>
        /// 采用别名
        /// </summary>
        public bool ToAlias
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            ConditionEditOptions options = new ConditionEditOptions(ClientId);
            current.Set(options);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ConditionEditOptions>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            expressionInput.InitialValue = (InitialValue ?? Expression.Empty).ToString();
            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("new Ea.PatternedConditionEdit(")
                .String(ClientId)
                .CommaString(expressionInput.ClientId)
                .CommaString(Kernel.Plain.Serialize(EditExpressionResource))
                .Comma(BuildOptions())
                .Append(");");
            Script.RegisterAfterJs(jsBuilder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual JsonDictionary BuildOptions()
        {
            return new JsonDictionary()
                .Add("toAlias", ToAlias);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public Expression GetPostBackValue(Expression defaultValue)
        {
            string expressionString;
            if (expressionInput.TryGetPostBackValue(out expressionString))
            {
                return ExpressionParser.Parse(Kernel, expressionString);
            }
            return defaultValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out Expression expression)
        {
            string expressionString;
            if (expressionInput.TryGetPostBackValue(out expressionString))
            {
                expression = ExpressionParser.Parse(Kernel, expressionString);
                return true;
            }

            expression = null;
            return false;
        }
    }
}