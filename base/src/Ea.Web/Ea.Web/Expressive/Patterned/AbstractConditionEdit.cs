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