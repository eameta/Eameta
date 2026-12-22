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
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using Ea.Data;
using Ea.Net;
using Ea.Web;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式模式识别及扁平化工具
    /// </summary>
    /// <remarks>
    /// <list type="number">
    /// <item>识别其中的表达式模式。</item>
    /// <item>展平逻辑表达式（将相同多层的逻辑表达式处理为平行关系）。</item>
    /// </list>
    /// </remarks>
    public sealed class ExpressionPatternFlatter
    {
        private readonly Expression root;
        private readonly ExpressionPatternManager patternManager;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        internal ExpressionPatternFlatter(Expression root)
        {
            ArgumentValidation.CheckNull(nameof(root), root);
            this.root = root;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="root"></param>
        public ExpressionPatternFlatter(Kernel kernel, Expression root)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(root), root);
            this.root = root;
            patternManager = ExpressionPatternManager.GetInstance(kernel);
        }

        /// <summary>
        /// 扁平化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public Tree<FlattenedExpression> Flatten(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            Tree<FlattenedExpression> result = new Tree<FlattenedExpression>(new FlattenedExpression(root));
            Recursive(runningContext, expressionResource, result);
            return result;
        }

        #region 友好文本（HTML）

        /// <summary>
        /// 获取表达式的友好文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="displayOptions">显示选项，空引用时按默认选项处理</param>
        /// <returns></returns>
        internal string GetDisplayHtml(IRunningContext runningContext, ExpressionResource expressionResource, ExpressionDisplayOptions displayOptions)
        {
            displayOptions ??= ExpressionDisplayOptions.Default;
            Tree<FlattenedExpression> tree = Flatten(runningContext, expressionResource);
            EncodingStringWriter esw = new EncodingStringWriter(Encoding.UTF8);
            HtmlWriter writer = new HtmlWriter(esw);
            ProcessDisplayHtml(runningContext, expressionResource, tree, writer, true, displayOptions);
            writer.Flush();
            esw.Flush();
            return esw.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="node"></param>
        /// <param name="writer"></param>
        /// <param name="firstLevel">第一层（用于减少不必要的括号）</param>
        /// <param name="displayOptions">显示选项</param>
        private void ProcessDisplayHtml(IRunningContext runningContext, ExpressionResource expressionResource, Tree<FlattenedExpression> node, HtmlWriter writer, bool firstLevel, ExpressionDisplayOptions displayOptions)
        {
            FlattenedExpression fe = node.Value;
            if (fe.Pattern == null)
            {
                if (fe.Expression is LogicalExpression logicalExpression)
                {
                    LogicalOperator @operator = logicalExpression.OperatorDisplayText.Operator;
                    string seperator = $"<span class=\"{@operator}\">{runningContext.GetString(@operator)}</span>";
                    ProcessDisplayHtml(runningContext, expressionResource, node.Children, writer, seperator, firstLevel, displayOptions);
                    return;
                }
                // 这里考虑处理算术表达式
            }
            else
            {
                // 根据表达式模式写入友好文本
                fe.Pattern.WriteDisplay(runningContext, expressionResource, fe, writer, displayOptions);
                return;
            }

            // 默认方式
            writer.RenderBeginTag(HtmlTag.Span);
            HttpUtil.HtmlEncode(ExpressionDisplayTextPlain.Get(runningContext, expressionResource, fe.Expression, displayOptions), writer);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="nodes"></param>
        /// <param name="builder"></param>
        /// <param name="seperator"></param>
        /// <param name="firstLevel"></param>
        /// <param name="displayOptions">显示选项</param>
        private void ProcessDisplayHtml(IRunningContext runningContext, ExpressionResource expressionResource, TreeCollection<FlattenedExpression> nodes, HtmlWriter builder, string seperator, bool firstLevel, ExpressionDisplayOptions displayOptions)
        {
            bool needBracket = !firstLevel && nodes.Count > 1;

            if (needBracket)
            {
                // 括号
                builder.AddAttribute(HtmlAttribute.Class, "Bracket");
                builder.RenderBeginTag(HtmlTag.Span);
                builder.Write(Formatter.LEFT_BRACKET);
                builder.RenderEndTag();
            }

            bool first = true;
            foreach (Tree<FlattenedExpression> node in nodes)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Write(seperator);
                }
                ProcessDisplayHtml(runningContext, expressionResource, node, builder, false, displayOptions);
            }

            if (needBracket)
            {
                // 反括号
                builder.AddAttribute(HtmlAttribute.Class, "Bracket");
                builder.RenderBeginTag(HtmlTag.Span);
                builder.Write(Formatter.RIGHT_BRACKET);
                builder.RenderEndTag();
            }
        }

        #endregion

        #region 表达式友好文本（纯文本）

        /// <summary>
        /// 获取表达式的友好文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="displayOptions">显示选项，空引用时按默认选项处理</param>
        /// <returns></returns>
        internal string GetDisplayPlain(IRunningContext runningContext, ExpressionResource expressionResource, ExpressionDisplayOptions displayOptions)
        {
            displayOptions ??= ExpressionDisplayOptions.Default;
            Tree<FlattenedExpression> tree = Flatten(runningContext, expressionResource);
            StringWriter builder = new StringWriter();
            ProcessDisplayPlain(runningContext, expressionResource, tree, builder, true, displayOptions);
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="node"></param>
        /// <param name="writer"></param>
        /// <param name="firstLevel">第一层（用于减少不必要的括号）</param>
        /// <param name="displayOptions">显示选项</param>
        private void ProcessDisplayPlain(IRunningContext runningContext, ExpressionResource expressionResource, Tree<FlattenedExpression> node, StringWriter writer, bool firstLevel, ExpressionDisplayOptions displayOptions)
        {
            FlattenedExpression fe = node.Value;
            if (fe.Pattern == null)
            {
                if (fe.Expression is LogicalExpression logicalExpression)
                {
                    LogicalOperator @operator = logicalExpression.OperatorDisplayText.Operator;
                    string seperator = runningContext.GetString(@operator);
                    ProcessDisplayPlain(runningContext, expressionResource, node.Children, writer, seperator, firstLevel, displayOptions);
                    return;
                }
            }
            else
            {
                // 根据表达式模式写入友好文本
                fe.Pattern.WriteDisplay(runningContext, expressionResource, fe, writer, displayOptions);
                return;
            }

            // 默认方式
            ExpressionDisplayTextPlain.GetInstance(runningContext.Kernel)
                .Write(runningContext, expressionResource, fe.Expression, writer, displayOptions);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="nodes"></param>
        /// <param name="builder"></param>
        /// <param name="seperator"></param>
        /// <param name="firstLevel"></param>
        /// <param name="displayOptions">显示选项</param>
        private void ProcessDisplayPlain(IRunningContext runningContext, ExpressionResource expressionResource, TreeCollection<FlattenedExpression> nodes, StringWriter builder, string seperator, bool firstLevel, ExpressionDisplayOptions displayOptions)
        {
            bool needBracket = !firstLevel && nodes.Count > 1;

            if (needBracket)
            {
                // 括号
                builder.Write("(");
            }

            bool first = true;
            foreach (Tree<FlattenedExpression> node in nodes)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Write(seperator);
                }
                ProcessDisplayPlain(runningContext, expressionResource, node, builder, false, displayOptions);
            }

            if (needBracket)
            {
                // 反括号
                builder.Write(")");
            }
        }

        #endregion

        #region 辅助类

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="treeNode"></param>
        private void Recursive(IRunningContext runningContext, ExpressionResource expressionResource, Tree<FlattenedExpression> treeNode)
        {
            FlattenedExpression flattenedExpression = treeNode.Value;
            Expression expression = flattenedExpression.Expression;

            IExpressionPattern pattern;
            if (TryGetPattern(runningContext, expressionResource, expression, out pattern))
            {
                // 已找到匹配模式，不继续展平
                flattenedExpression.Pattern = pattern;
                return;
            }

            LogicalExpression logicalExpression = expression as LogicalExpression;
            if (logicalExpression == null)
            {
                // 非逻辑表达式，不继续展平
                return;
            }

            // 继续展平下级表达式
            List<FlattenedExpression> children = new List<FlattenedExpression>();
            RecursiveChildren(runningContext, expressionResource, children, logicalExpression);
            foreach (FlattenedExpression child in children)
            {
                Tree<FlattenedExpression> childTreeNode = new Tree<FlattenedExpression>(child);
                treeNode.Children.Add(childTreeNode);

                if (child.Pattern != null)
                {
                    // 已有匹配模式时，不再继续展平
                    continue;
                }

                Recursive(runningContext, expressionResource, childTreeNode);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="results"></param>
        /// <param name="logicalExpression"></param>
        /// <returns></returns>
        private void RecursiveChildren(IRunningContext runningContext, ExpressionResource expressionResource, List<FlattenedExpression> results, LogicalExpression logicalExpression)
        {
            IExpressionPattern pattern;

            Expression left = logicalExpression.Left;
            if (left != null)
            {
                if (TryFlatten(runningContext, expressionResource, left, out pattern))
                {
                    RecursiveChildren(runningContext, expressionResource, results, (LogicalExpression)left);
                }
                else
                {
                    results.Add(new FlattenedExpression(left, pattern));
                }
            }

            Expression right = logicalExpression.Right;
            if (right == null)
            {
                return;
            }

            if (TryFlatten(runningContext, expressionResource, right, out pattern))
            {
                RecursiveChildren(runningContext, expressionResource, results, (LogicalExpression)right);
            }
            else
            {
                results.Add(new FlattenedExpression(right, pattern));
            }
        }

        /// <summary>
        /// 尝试展平，并返回表达式匹配（有则返回）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="expression"></param>
        /// <param name="pattern"></param>
        /// <returns></returns>
        private bool TryFlatten(IRunningContext runningContext, ExpressionResource expressionResource, Expression expression, out IExpressionPattern pattern)
        {
            LogicalExpression logical = expression as LogicalExpression;

            if (logical == null)
            {
                pattern = null;
                return false;
            }

            if (TryGetPattern(runningContext, expressionResource, expression, out pattern))
            {
                return false;
            }

            if (logical.Parent != null && (logical.Parent is AndExpression || logical.Parent is OrExpression))
            {
                // 当前表达式逻辑符与上级表达式一致，可以扁平化。
                // 仅对 And 和 Or 有效，如果是 Not ，即使与上级表达式相同也不能扁平化。
                return logical.Parent.GetType() == logical.GetType();
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="expression"></param>
        /// <param name="expressionPattern"></param>
        /// <returns></returns>
        private bool TryGetPattern(IRunningContext runningContext, ExpressionResource expressionResource, Expression expression, out IExpressionPattern expressionPattern)
        {
            if (patternManager == null)
            {
                expressionPattern = null;
                return false;
            }
            return patternManager.Match(runningContext, expressionResource, expression, out expressionPattern);
        }

        #endregion
    }
}
