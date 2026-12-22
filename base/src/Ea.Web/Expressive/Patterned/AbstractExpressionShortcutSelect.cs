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
using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 表达式快捷选择控件基类，用于友好表达式编辑使用
    /// </summary>
    public abstract class AbstractExpressionShortcutSelect: AbstractHtmlElementControl
    {
        private readonly HtmlSelect<string> expressionSelect;
        private readonly HtmlInputString plainInput;
        private readonly AbstractHtmlElementControl plainContainer;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractExpressionShortcutSelect(): base(HtmlTag.Div)
        {
            AddCss(LayoutCssName.Col, LayoutCssName.Row, FlexCssName.AlignItemsCenter, LayoutCssName.G1);

            Controls.Add(Create<HtmlDiv>(expressionSelect = new HtmlSelect<string>()).AddCss(LayoutCssName.ColAuto));
            expressionSelect.NonselectOptionEnable = false;
            expressionSelect.PostBackValueEnable = false;
            expressionSelect.IsShowClientId = true;
            expressionSelect.SortEnable = false;
            expressionSelect.LiveSearch = true;

            Controls.Add(plainContainer = Create<HtmlDiv>(plainInput = new HtmlInputString()).AddCss(LayoutCssName.Col));
            plainInput.PostBackValueEnable = false;
            plainInput.IsShowClientId = true;
            plainContainer.IsShowClientId = true;

            CreateOthers();
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual void CreateOthers()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ExpressionResource EditExpressionResource
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Expression InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual bool SupportAppendix
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Expression[] InitialValues
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            List<(ControlDataItem<string>, string)> advancedOptionElements = new List<(ControlDataItem<string>, string)>();
            AddAdvancedOptionElement(advancedOptionElements);

            // 直接值
            List<UsualExpression> directs = new List<UsualExpression>();
            AddDirects(directs);
            AddExpressionOptions(directs, "直接值");

            // 变量
            List<UsualExpression> variables = new List<UsualExpression>();
            AddVariables(variables);
            AddExpressionOptions(variables, "变量");

            // 查询量
            List<UsualExpression> queriables = new List<UsualExpression>();
            AddQueriables(queriables);
            AddExpressionOptions(queriables, "查询量");

            // 局部参数和全局参数
            List<UsualExpression> localParameters = new List<UsualExpression>();
            List<UsualExpression> globalParameters = new List<UsualExpression>();
            AddParameters(localParameters, globalParameters);
            AddExpressionOptions(localParameters, "局部参数");
            AddExpressionOptions(globalParameters, "全局参数");

            // 高级
            foreach((ControlDataItem<string>, string) advancedOptionElement in advancedOptionElements)
            {
                expressionSelect.Options.Add(advancedOptionElement.Item1);
            }

            if (SupportAppendix)
            {
                if (Contains(directs, InitialValues)
                     || Contains(variables, InitialValues)
                     || Contains(queriables, InitialValues)
                     || Contains(localParameters, InitialValues)
                     || Contains(globalParameters, InitialValues))
                {
                    expressionSelect.InitialValue = Kernel.Plain.Serialize(InitialValues);
                }
                else
                {
                    expressionSelect.InitialValue = GetAdvancedOptionValue();
                }
            }
            else
            {
                if (Contains(directs, InitialValue)
                     || Contains(variables, InitialValue)
                     || Contains(queriables, InitialValue)
                     || Contains(localParameters, InitialValue)
                     || Contains(globalParameters, InitialValue))
                {
                    expressionSelect.InitialValue = InitialValue.ToString();
                }
                else
                {
                    expressionSelect.InitialValue = GetAdvancedOptionValue();
                }
            }

            JavascriptBuilder js = new JavascriptBuilder("new Ea.PatternedConditionEdit.ShortcutSelect(").String(expressionSelect.ClientId).Append(")");
            foreach ((ControlDataItem<string>, string) advancedOptionElement in advancedOptionElements)
            {
                js.Append(".register(").String(advancedOptionElement.Item1.Value).CommaString(advancedOptionElement.Item2).Append(")");
            }
            Script.RegisterAfterJs(js.Append(";"));

            if (InitialValue != null)
            {
                plainInput.InitialValue = InitialValue.ToString();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual string GetAdvancedOptionValue()
        {
            return "#";
        }

        /// <summary>
        /// 加入切换的值与控件
        /// </summary>
        /// <param name="map"></param>
        protected virtual void AddAdvancedOptionElement(IList<(ControlDataItem<string>, string)> map)
        {
            map.Add((new ControlDataItem<string>("任意表达式", "#", "高级"), plainContainer.ClientId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        private static bool Contains(IEnumerable<UsualExpression> enumerable, Expression expression)
        {
            foreach(UsualExpression usualExpression in enumerable)
            {
                if (usualExpression.Expression == expression)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        /// <param name="expressions"></param>
        /// <returns></returns>
        private static bool Contains(IEnumerable<UsualExpression> enumerable, Expression[] expressions)
        {
            foreach (UsualExpression usualExpression in enumerable)
            {
                if (usualExpression.Expression == expressions[0] && usualExpression.Appendix == expressions[1])
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        /// <param name="group"></param>
        private void AddExpressionOptions(IEnumerable<UsualExpression> enumerable, string group)
        {
            List<string> values = new List<string>();
            List<UsualExpression> usualExpressions = new List<UsualExpression>();
            foreach (UsualExpression usualExpression in enumerable)
            {
                string value;
                if (SupportAppendix)
                {
                    value = Plain.Serialize(new string[] { usualExpression.Expression.ToString(), usualExpression.Appendix.ToString() });
                }
                else
                {
                    value = usualExpression.Expression.ToString();
                }

                // 后加入的优先
                if (values.Contains(value))
                {
                    int index = values.IndexOf(value);
                    values.RemoveAt(index);
                    usualExpressions.RemoveAt(index);
                }

                values.Add(value);
                usualExpressions.Add(usualExpression);
            }

            for (int i = 0; i < values.Count; i++)
            {
                UsualExpression usualExpression = usualExpressions[i];
                string value = values[i];
                expressionSelect.Options.Add(new ControlDataItem<string>(usualExpression.DisplayName, value, group) { Subtext = usualExpression.Comment });
            }
        }

        #region 加入直接值表达式

        /// <summary>
        /// 加入直接值表达式
        /// </summary>
        /// <param name="expressions"></param>
        protected virtual void AddDirects(ICollection<UsualExpression> expressions)
        {
        }

        #endregion

        #region 加入变量表达式

        /// <summary>
        /// 加入变量表达式
        /// </summary>
        /// <param name="expressions"></param>
        protected virtual void AddVariables(ICollection<UsualExpression> expressions)
        {
            foreach(DataItemResource variableSource in EditExpressionResource.Variables)
            {
                string sourcePrefix = variableSource.GlobalName;

                if (EditExpressionResource.Queriables.Contains(sourcePrefix))
                {
                    // 跳过查询量
                    continue;
                }

                // 优先用别名，是为了便于直接查看和使用表达式
                string alias;
                if ((alias = EditExpressionResource.GetAvailableAlias(variableSource)) != null)
                {
                    sourcePrefix = alias;
                }

                Entity entity = variableSource.GetSpec<Entity>();
                List<UsualExpression> expressionBuffer = new ();

                AddVariables(expressionBuffer, sourcePrefix, null, entity);
                // 正向关联
                foreach(JoinSequence joinSequence in JoinSequence.GetPositives(RunningContext, entity.Name))
                {
                    AddVariables(expressionBuffer, sourcePrefix, joinSequence.ToString(), joinSequence.EndEntity);
                }
                // 负向关联
                foreach (JoinSequence joinSequence in JoinSequence.GetNegatives(RunningContext, entity.Name))
                {
                    AddVariables(expressionBuffer, sourcePrefix, joinSequence.ToString(), joinSequence.EndEntity);
                }

                if (expressionBuffer.Count > 0)
                {
                    string dirDisplyName = variableSource.DisplayName.Get(RunningContext);
                    foreach(UsualExpression usualExpression in expressionBuffer)
                    {
                        if (string.IsNullOrEmpty(usualExpression.Comment))
                        {
                            usualExpression.Comment = dirDisplyName;
                        }
                        expressions.Add(usualExpression);
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionBuffer"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="entity"></param>
        private void AddVariables(ICollection<UsualExpression> expressionBuffer, string sourcePrefix, string joinPrefix, Entity entity)
        {
            foreach (EntityField field in entity.Fields)
            {
                AddVariable(expressionBuffer, sourcePrefix, joinPrefix, field);
            }

            foreach (EntityIntCite intCite in entity.IntCites)
            {
                AddVariable(expressionBuffer, sourcePrefix, joinPrefix, intCite);
            }

            foreach (EntitySicite sicite in entity.Sicites)
            {
                AddVariable(expressionBuffer, sourcePrefix, joinPrefix, sicite);
            }

            foreach (EntityBicite bicite in entity.Bicites)
            {
                AddVariable(expressionBuffer, sourcePrefix, joinPrefix, bicite);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected virtual void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="intCite"></param>
        protected virtual void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityIntCite intCite)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="sicite"></param>
        protected virtual void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntitySicite sicite)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bicite"></param>
        protected virtual void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityBicite bicite)
        {
        }

        #endregion

        #region 加入查询量表达式

        /// <summary>
        /// 加入查询量表达式
        /// </summary>
        /// <param name="expressions"></param>
        protected virtual void AddQueriables(ICollection<UsualExpression> expressions)
        {
            foreach (DataItemResource queriableSource in EditExpressionResource.Queriables)
            {
                string sourcePrefix = queriableSource.GlobalName;

                string alias;
                if ((alias = EditExpressionResource.GetAvailableAlias(queriableSource)) != null)
                {
                    sourcePrefix = alias;
                }

                Entity entity = queriableSource.GetSpec<Entity>();
                AddQueriables(expressions, sourcePrefix, null, entity);
                // 正向关联
                foreach (JoinSequence joinSequence in JoinSequence.GetPositives(RunningContext, entity.Name))
                {
                    AddQueriables(expressions, sourcePrefix, joinSequence.ToString(), joinSequence.EndEntity);
                }
                // 负向关联
                foreach (JoinSequence joinSequence in JoinSequence.GetNegatives(RunningContext, entity.Name))
                {
                    AddQueriables(expressions, sourcePrefix, joinSequence.ToString(), joinSequence.EndEntity);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="entity"></param>
        private void AddQueriables(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, Entity entity)
        {
            foreach (EntityField field in entity.Fields)
            {
                AddQueriable(expressions, sourcePrefix, joinPrefix, field);
            }

            foreach (EntityIntCite intCite in entity.IntCites)
            {
                AddQueriable(expressions, sourcePrefix, joinPrefix, intCite);
            }

            foreach (EntitySicite sicite in entity.Sicites)
            {
                AddQueriable(expressions, sourcePrefix, joinPrefix, sicite);
            }

            foreach (EntityBicite bicite in entity.Bicites)
            {
                AddQueriable(expressions, sourcePrefix, joinPrefix, bicite);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected virtual void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="intCite"></param>
        protected virtual void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityIntCite intCite)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="sicite"></param>
        protected virtual void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntitySicite sicite)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bicite"></param>
        protected virtual void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityBicite bicite)
        {
        }

        #endregion

        #region 加入局部和全局参数表达式

        /// <summary>
        /// 加入局部和全局参数表达式
        /// </summary>
        /// <param name="localParameters"></param>
        /// <param name="globalParameters"></param>
        protected virtual void AddParameters(ICollection<UsualExpression> localParameters, ICollection<UsualExpression> globalParameters)
        {
            foreach (IParameter parameter in EditExpressionResource.Parameters)
            {
                AddParameter(parameter.IsGlobal ? globalParameters : localParameters, parameter);
            }
        }

        /// <summary>
        /// 加入参数表达式
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="parameter"></param>
        protected virtual void AddParameter(ICollection<UsualExpression> expressions, IParameter parameter)
        {
            if (!IsMatch(parameter))
            {
                return;
            }

            ParameterExpression parameterExpression = new ParameterExpression(parameter.Name);
            expressions.Add(new UsualExpression(ParameterExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, parameterExpression), parameterExpression));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected virtual bool IsMatch(IParameter parameter)
        {
            return false;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Expression GetPostBackValue()
        {
            string expressionString;
            if (expressionSelect.TryGetPostBackValue(out expressionString))
            {
                expressionString = GetPostBackValue(expressionString);
            }

            return string.IsNullOrEmpty(expressionString) ? null : ExpressionParser.Parse(Kernel, expressionString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Expression[] GetPostBackValues()
        {
            string expressionString;
            if (expressionSelect.TryGetPostBackValue(out expressionString))
            {
                expressionString = GetPostBackValue(expressionString);
            }

            if (string.IsNullOrEmpty(expressionString))
            {
                return null;
            }

            string[] expressionStrings = Kernel.Plain.Deserialize<string[]>(expressionString);
            return new Expression[] {ExpressionParser.Parse(Kernel, expressionStrings[0]), ExpressionParser.Parse(Kernel, expressionStrings[1])};
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionString"></param>
        /// <returns></returns>
        protected virtual string GetPostBackValue(string expressionString)
        {
            if (expressionString == "#")
            {
                return plainInput.GetPostBackValue();
            }
            return expressionString;
        }


        #region 内嵌类 - 常用表达式

        /// <summary>
        /// 常用表达式
        /// </summary>
        protected sealed class UsualExpression
        {
            /// <summary>
            /// 常用表达式
            /// </summary>
            /// <param name="displayName"></param>
            /// <param name="expression"></param>
            public UsualExpression(string displayName, Expression expression)
            {
                DisplayName = displayName;
                Expression = expression;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="displayName"></param>
            /// <param name="expression"></param>
            /// <param name="appendix"></param>
            public UsualExpression(string displayName, Expression expression, Expression appendix)
            {
                DisplayName = displayName;
                Expression = expression;
                Appendix = appendix;
            }

            /// <summary>
            /// 
            /// </summary>
            public string DisplayName
            {
                get;
                private set;
            }

            /// <summary>
            /// 备注
            /// </summary>
            public string Comment
            {
                get;
                set;
            }

            /// <summary>
            /// 
            /// </summary>
            public Expression Expression
            {
                get;
                private set;
            }

            /// <summary>
            /// 
            /// </summary>
            public Expression Appendix
            {
                get;
                private set;
            }
        }

        #endregion
    }
}
