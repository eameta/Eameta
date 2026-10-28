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

using Antlr.Runtime;
using Antlr.Runtime.Tree;
using Ea.Properties;
using Ea.Text;
using System;
using System.Text;
using System.Text.RegularExpressions;
using static Ea.Expressive.Expression;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式分析器
    /// </summary>
    public static class ExpressionParser
    {
        /*
         *  运算符优先级
         *  =========================================
         *                        结合性    优先级
         *  -----------------------------------------
         *  function(函数)  右到左    1级
         *  !, -(负号)        右到左    2级
         *  *, /                左到右    3级
         *  +, -                左到右    4级
         *  <, >, <=, >=     左到右    5级
         *  ==, !=             左到右    6级
         *  &&                  左到右    7级
         *  ||                  左到右    8级
         *  -----------------------------------------
         *  如果父表达式的优先级高于子表达式的优先级，
         *  则应该将子表达式用括号扩起来，以提高子表达式的优先级，保证计算顺序的正确性
         */

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="expressionString"></param>
        /// <returns></returns>
        public static Expression Parse(Kernel kernel, string expressionString)
        {
            return string.IsNullOrEmpty(expressionString) ? null : InnerParse(kernel, expressionString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="expressionString"></param>
        /// <returns></returns>
        public static Expression TryParse(Kernel kernel, ref string expressionString)
        {
            if (!String.IsNullOrEmpty(expressionString))
            {
                try
                {
                    return InnerParse(kernel, expressionString);
                }
                catch
                {
                    expressionString = null;
                }
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="expressionString"></param>
        /// <returns></returns>
        private static Expression InnerParse(Kernel kernel, string expressionString)
        {
            try
            {
                ICharStream charStream = new ANTLRStringStream(expressionString);
                AntlrExpressionLexer lexer = new AntlrExpressionLexer(charStream);

                CommonTokenStream tokens = new CommonTokenStream(lexer);
                AntlrExpressionParser parser = new AntlrExpressionParser(tokens);
                parser.TreeAdaptor = new CommonTreeAdaptor();
                AstParserRuleReturnScope<CommonTree, IToken> expressionReturn = parser.expression();

                CommonTree tree = expressionReturn.Tree;
                Expression expression = Create(kernel, null, tree);
                // 记录原始表达式文本（含注释与空白），供无损序列化往返使用
                expression.RawText = expressionString;
                return expression;
            }
            catch(Expression.ExpressionParsePositionException ex)
            {
                // 分析详细错误
                throw new ExpressiveParseException(ex.Message, ex) { Markdown = BuildExceptionMessage(expressionString, ex) };
            }
            catch(Exception ex)
            {
                throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Expressive_ExpressionParser_ParseError, expressionString), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionString"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        private static string BuildExceptionMessage(string expressionString, Expression.ExpressionParsePositionException ex)
        {
            int lineNo = 0;
            string previous = null;
            string current = null;
            foreach (string line in new TextLineEnumerable(expressionString))
            {
                lineNo++;
                previous = current;
                current = line;
                if (lineNo >= ex.Line)
                {
                    break;
                }
            }

            StringBuilder builder = new StringBuilder().AppendLine("```");
            if (previous != null)
            {
                builder.AppendLine(previous);
            }
            builder.AppendLine(current);
            builder.Append(new string('-', ex.CharPositionInLine)).Append('^').AppendLine();
            builder.AppendLine("```");

            builder.AppendLine(ex.Message);
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="tree"></param>
        /// <param name="parent"></param>
        /// <returns></returns>
        private static Expression Create(Kernel kernel, Expression parent, CommonTree tree)
        {
            try
            {
                Expression expression = TokenMapping.Create(kernel, tree.Token, tree);
                expression.ParseChildren(kernel, parent, tree, Create);
                return expression;
            }
            catch (ExpressiveParseException ex)
            {
                Expression.ExpressionParsePositionException eppe;
                if (TrySyntaxError(tree, Resources.Ex_Ea_Expressive_ExpressionParser_SyntaxError, ex, out eppe))
                {
                    // 可以分析细节信息，然后封装后抛出
                    throw eppe;
                }
                throw new ExpressiveParseException(Resources.Ex_Ea_Expressive_ExpressionParser_SyntaxError);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private static class TokenMapping
        {
            private static readonly Type[] Operators;
            private static readonly Func<IToken, Expression>[] Operands;

            static TokenMapping()
            {
                // 操作符
                Operators = new Type[50];
                Operators[AntlrExpressionLexer.ADD] = typeof (AddExpression);
                Operators[AntlrExpressionLexer.ANDAND] = typeof (AndExpression);
                Operators[AntlrExpressionLexer.NOT] = typeof (NotExpression);
                Operators[AntlrExpressionLexer.DIV] = typeof (DivideExpression);
                Operators[AntlrExpressionLexer.EQEQ] = typeof (EqExpression);
                Operators[AntlrExpressionLexer.GE] = typeof (GeExpression);
                Operators[AntlrExpressionLexer.GT] = typeof (GtExpression);
                Operators[AntlrExpressionLexer.LE] = typeof (LeExpression);
                Operators[AntlrExpressionLexer.LT] = typeof (LtExpression);
                Operators[AntlrExpressionLexer.MOD] = typeof(ModExpression);
                Operators[AntlrExpressionLexer.MUL] = typeof (MultipleExpression);
                Operators[AntlrExpressionLexer.NE] = typeof (NeExpression);
                Operators[AntlrExpressionLexer.OROR] = typeof (OrExpression);
                Operators[AntlrExpressionLexer.SUB] = typeof (SubtractExpression);
                Operators[AntlrExpressionLexer.MINUS] = typeof(MinusExpression);

                // 操作数
                Operands = new Func<IToken, Expression>[50];
                Operands[AntlrExpressionLexer.BOOL_FALSE] = CreateFalse;
                Operands[AntlrExpressionLexer.BOOL_TRUE] = CreateTrue;
                Operands[AntlrExpressionLexer.NULLNULL] = CreateNull;
                Operands[AntlrExpressionLexer.EMPTY] = CreateEmpty;
                Operands[AntlrExpressionLexer.FLOAT] = CreateSingle;
                Operands[AntlrExpressionLexer.DOUBLE] = CreateDouble;
                Operands[AntlrExpressionLexer.DECIMAL] = CreateDecimal;
                Operands[AntlrExpressionLexer.INT] = CreateInt32;
                Operands[AntlrExpressionLexer.UINT] = CreateUInt32;
                Operands[AntlrExpressionLexer.LONG] = CreateInt64;
                Operands[AntlrExpressionLexer.ULONG] = CreateUInt64;
                Operands[AntlrExpressionLexer.P] = CreateParameter;
                Operands[AntlrExpressionLexer.STRING] = CreateString;
                Operands[AntlrExpressionLexer.VAR] = CreateVariable;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static FalseExpression CreateFalse(IToken token)
            {
                return new FalseExpression();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static TrueExpression CreateTrue(IToken token)
            {
                return new TrueExpression();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static NullExpression CreateNull(IToken token)
            {
                return new NullExpression();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static Expression CreateEmpty(IToken token)
            {
                return Expression.Empty;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static SingleExpression CreateSingle(IToken token)
            {
                return new SingleExpression(float.Parse(TrimEndChar(token.Text, "f")));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="tokenText"></param>
            /// <returns></returns>
            private static SingleExpression CreateSingle(string tokenText)
            {
                return new SingleExpression(float.Parse(TrimEndChar(tokenText, "f")));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static DoubleExpression CreateDouble(IToken token)
            {
                return new DoubleExpression(double.Parse(TrimEndChar(token.Text, "d")));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="tokenText"></param>
            /// <returns></returns>
            private static DoubleExpression CreateDouble(string tokenText)
            {
                return new DoubleExpression(double.Parse(TrimEndChar(tokenText, "d")));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static DecimalExpression CreateDecimal(IToken token)
            {
                return new DecimalExpression(decimal.Parse(TrimEndChar(token.Text, "m")));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="tokenText"></param>
            /// <returns></returns>
            private static DecimalExpression CreateDecimal(string tokenText)
            {
                return new DecimalExpression(decimal.Parse(TrimEndChar(tokenText, "m")));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static Int32Expression CreateInt32(IToken token)
            {
                return new Int32Expression(Int32.Parse(token.Text));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="tokenText"></param>
            /// <returns></returns>
            private static Int32Expression CreateInt32(string tokenText)
            {
                return new Int32Expression(Int32.Parse(tokenText));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static UInt32Expression CreateUInt32(IToken token)
            {
                return new UInt32Expression(UInt32.Parse(TrimEndChar(token.Text, "u")));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static Int64Expression CreateInt64(IToken token)
            {
                return new Int64Expression(Int64.Parse(TrimEndChar(token.Text, "l")));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="tokenText"></param>
            /// <returns></returns>
            private static Int64Expression CreateInt64(string tokenText)
            {
                return new Int64Expression(Int64.Parse(TrimEndChar(tokenText, "l")));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static UInt64Expression CreateUInt64(IToken token)
            {
                return new UInt64Expression(UInt64.Parse(TrimEndChar(token.Text, "ul")));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="text"></param>
            /// <param name="end"></param>
            /// <returns></returns>
            private static string TrimEndChar(string text, string end)
            {
                if (text.EndsWith(end, StringComparison.InvariantCultureIgnoreCase))
                {
                    return text.Substring(0, text.Length - end.Length);
                }
                return text;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static StringExpression CreateString(IToken token)
            {
                string text = token.Text;
                // 去首尾引号
                text = text[1..^1];
                return new StringExpression(StringExpression.Unescape(text));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static VariableExpression CreateVariable(IToken token)
            {
                string text = token.Text;
                return new VariableExpression(text[2..^1]);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="token"></param>
            /// <returns></returns>
            private static ParameterExpression CreateParameter(IToken token)
            {
                return new ParameterExpression(token.Text[1..]);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="token"></param>
            /// <param name="tree"></param>
            /// <returns></returns>
            internal static Expression Create(Kernel kernel, IToken token, CommonTree tree)
            {
                ExpressionParsePositionException eppe;

                if (token == null)
                {
                    if (TrySyntaxError(tree, Resources.Ex_Ea_Expressive_ExpressionParser_SyntaxError, null, out eppe))
                    {
                        // 可以分析细节信息，然后封装后抛出
                        throw eppe;
                    }
                    throw new ExpressiveParseException(Resources.Ex_Ea_Expressive_ExpressionParser_SyntaxError);
                }

                // 优先按操作符的情况处理
                Type expressionType = Operators[token.Type];
                if (expressionType != null)
                {
                    if (expressionType == typeof(MinusExpression))
                    {
                        // 处理负数的情况（操作数前有负号）
                        if (tree.ChildCount == 1)
                        {
                            ITree child = tree.Children[0];
                            // 下级类型是如下操作数时，采用特殊的负数解析
                            switch (child.Type)
                            {
                                case AntlrExpressionParser.FLOAT:
                                    tree.Children.Clear();
                                    return CreateSingle("-" + child.Text);
                                case AntlrExpressionParser.DECIMAL:
                                    tree.Children.Clear();
                                    return CreateDecimal("-" + child.Text);
                                case AntlrExpressionParser.DOUBLE:
                                    tree.Children.Clear();
                                    return CreateDouble("-" + child.Text);
                                case AntlrExpressionParser.INT:
                                    tree.Children.Clear();
                                    return CreateInt32("-" + child.Text);
                                case AntlrExpressionParser.LONG:
                                    tree.Children.Clear();
                                    return CreateInt64("-" + child.Text);

                            }
                        }
                    }

                    return kernel.CreateInstance<Expression>(expressionType);
                }

                // 其次按操作数的情况处理
                Func<IToken, Expression> handler = Operands[token.Type];
                if (handler != null)
                {
                    return handler(token);
                }

                if (token.Type == AntlrExpressionLexer.IN)
                {
                    return new InExpression();
                }

                if (token.Type == AntlrExpressionLexer.LIKE)
                {
                    return new LikeExpression();
                }

                // 最后按函数处理
                if (token.Type == AntlrExpressionLexer.ID)
                {
                    // 强类型操作数借用函数的写法，因此需要予以区别处理
                    if (tree.Children != null && tree.Children.Count > 0)
                    {
                        string valueString = tree.Children[0].Text;
                        switch (token.Text)
                        {
                            case CombExpression.TOKEN:
                                return new CombExpression(Comb.Parse(valueString.Substring(1, valueString.Length - 2)));

                            case DateTimeExpression.TOKEN:
                                return new DateTimeExpression(Plain.DeserializeDateTime(valueString.Substring(1, valueString.Length - 2)));

                            case DateTimeOffsetExpression.TOKEN:
                                return new DateTimeOffsetExpression(Plain.DeserializeDateTimeOffset(valueString.Substring(1, valueString.Length - 2)));

                            case DecimalExpression.TOKEN:
                                return new DecimalExpression(Plain.DeserializeDecimal(valueString));

                            case Int32Expression.TOKEN:
                                return new Int32Expression(Plain.DeserializeInt32(valueString));

                            case Int16Expression.TOKEN:
                                return new Int16Expression(Plain.DeserializeInt16(valueString));

                            case Int64Expression.TOKEN:
                                return new Int64Expression(Plain.DeserializeInt64(valueString));

                            case UInt16Expression.TOKEN:
                                return new UInt16Expression(Plain.DeserializeUInt16(valueString));

                            case UInt32Expression.TOKEN:
                                return new UInt32Expression(Plain.DeserializeUInt32(valueString));

                            case UInt64Expression.TOKEN:
                                return new UInt64Expression(Plain.DeserializeUInt64(valueString));

                            case DoubleExpression.TOKEN:
                                return new DoubleExpression(Plain.DeserializeDouble(valueString));

                            case SingleExpression.TOKEN:
                                return new SingleExpression(Plain.DeserializeSingle(valueString));

                            case StringExpression.TOKEN:
                                return new StringExpression(valueString[1..^1]);
                        }
                    }

                    return FunctionExpressionRegistry.Get(kernel).Create(kernel, tree, token.Text);
                }

                string message = Formatter.String(Resources.Ex_Ea_Expressive_ExpressionParser_Create_Fail, token);
                if (TrySyntaxError(tree, message, null, out eppe))
                {
                    // 可以分析细节信息，则封装后抛出
                    throw eppe;
                }
                throw new ExpressiveParseException(message);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tree"></param>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        internal static bool TrySyntaxError(CommonTree tree, string message, Exception innerException, out Expression.ExpressionParsePositionException ex)
        {
            if (tree.Token != null)
            {
                ex = new ExpressionParsePositionException(message, tree.Token.Line, tree.Token.CharPositionInLine, innerException);
                return true;
            }

            if (tree.Line > 0 && tree.CharPositionInLine > 0)
            {
                ex = new ExpressionParsePositionException(message, tree.Line, tree.CharPositionInLine, innerException);
                return true;
            }

            // 分析其它错误，如：<unexpected: [@4,18:18='',<32>,1:18], resync=>
            string stringTree = tree.ToStringTree();
            if (stringTree.Contains('['))
            {
                stringTree = stringTree.Substring(stringTree.IndexOf('[') + 1);
                if (stringTree.Contains("]"))
                {
                    stringTree = stringTree.Substring(0, stringTree.IndexOf(']'));
                    string[] treeSegments = stringTree.Split(',');
                    if (treeSegments.Length == 4)
                    {
                        string[] positions = treeSegments[3].Split(':');
                        if (positions.Length == 2)
                        {
                            int line = int.Parse(positions[0]);
                            int charPositionInLine = int.Parse(positions[1]);
                            ex = new Expression.ExpressionParsePositionException(Resources.Ex_Ea_Expressive_ExpressionParser_SyntaxError + tree.ToStringTree(), line, charPositionInLine, innerException);
                            return true;
                        }
                    }
                }
            }

            ex = null;
            return false;
        }
    }
}