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

using Ea.Data;
using Ea.Expressive;
using Ea.Extensive;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace Ea.Text
{
    /// <summary>
    /// 动态文本重复片段（foreach 片段）
    /// </summary>
    /// <remarks>
    /// 语法：<c>&lt;%foreach 表达式 as 项名 [table=表名] [separator="分隔符"]%&gt;正文&lt;%else%&gt;空集合正文&lt;%endforeach%&gt;</c>
    /// </remarks>
    public sealed class DynamicTextRepeatSegment : DynamicTextSegment
    {
        /// <summary>
        /// 当前项序号参数名（0 起）
        /// </summary>
        public const string INDEX_PARAMETER = "index";

        /// <summary>
        /// 项总数参数名
        /// </summary>
        public const string COUNT_PARAMETER = "count";

        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly string expressionText;
        private readonly string itemName;
        private readonly string tableName;
        private readonly string separator;
        private readonly DynamicText body;
        private readonly DynamicText emptyBody;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionText">集合表达式文本</param>
        /// <param name="itemName">重复项变量名</param>
        /// <param name="tableName">表名（可空）</param>
        /// <param name="separator">项间分隔符（可空）</param>
        /// <param name="body">项正文</param>
        /// <param name="emptyBody">空集合正文（可空）</param>
        public DynamicTextRepeatSegment(string expressionText, string itemName, string tableName, string separator, DynamicText body, DynamicText emptyBody)
        {
            ArgumentValidation.CheckEmpty(nameof(expressionText), expressionText);
            ArgumentValidation.CheckEmpty(nameof(itemName), itemName);
            ArgumentValidation.CheckNull(nameof(body), body);

            this.expressionText = expressionText;
            this.itemName = itemName;
            this.tableName = tableName;
            this.separator = separator;
            this.body = body;
            this.emptyBody = emptyBody;
        }

        /// <summary>
        /// 集合表达式文本
        /// </summary>
        public string ExpressionText
        {
            get { return expressionText; }
        }

        /// <summary>
        /// 重复项变量名
        /// </summary>
        public string ItemName
        {
            get { return itemName; }
        }

        /// <summary>
        /// 表名（可能为空）
        /// </summary>
        public string TableName
        {
            get { return tableName; }
        }

        /// <summary>
        /// 项间分隔符（可能为空）
        /// </summary>
        public string Separator
        {
            get { return separator; }
        }

        /// <summary>
        /// 项正文
        /// </summary>
        public DynamicText Body
        {
            get { return body; }
        }

        /// <summary>
        /// 空集合正文（可能为空）
        /// </summary>
        public DynamicText EmptyBody
        {
            get { return emptyBody; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="writer"></param>
        protected override void Evaluate(IRunningContext runningContext, ExpressionContext expressionContext, StreamWriter writer)
        {
            object value = null;
            Expression expression = ExpressionParser.Parse(runningContext.Kernel, expressionText);
            if (expression != null)
            {
                value = expression.Evaluate<object>(runningContext, expressionContext);
            }

            List<object> items = ToItems(value);
            int count = items.Count;
            if (count == 0)
            {
                if (emptyBody != null)
                {
                    emptyBody.InternalEvaluateTo(runningContext, expressionContext, writer);
                }
                return;
            }

            List<IDynamicTextRepeatItemBinder> binders = DiscoverBinders(runningContext);
            for (int index = 0; index < count; index++)
            {
                if (index > 0 && !string.IsNullOrEmpty(separator))
                {
                    writer.Write(separator);
                }

                ExpressionContext itemExpressionContext = CreateItemContext(runningContext, expressionContext, items[index], index, count, binders);
                body.InternalEvaluateTo(runningContext, itemExpressionContext, writer);
            }
        }

        /// <summary>
        /// 将估值结果转换为项列表（null 视为空集合，字符串视为单个项）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private List<object> ToItems(object value)
        {
            if (value == null)
            {
                return new List<object>();
            }

            if (value is string)
            {
                return new List<object> { value };
            }

            if (value is IEnumerable enumerable)
            {
                List<object> items = new List<object>();
                foreach (object item in enumerable)
                {
                    items.Add(item);
                }
                return items;
            }

            throw new FormatStringException($"foreach 表达式 \"{expressionText}\" 的估值结果不是可枚举类型（{value.GetType().FullName}）。");
        }

        /// <summary>
        /// 发现重复项绑定器
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private static List<IDynamicTextRepeatItemBinder> DiscoverBinders(IRunningContext runningContext)
        {
            List<IDynamicTextRepeatItemBinder> binders = new List<IDynamicTextRepeatItemBinder>();
            try
            {
                Extension extension = runningContext.Kernel.Extension.SimpleClass(typeof(IDynamicTextRepeatItemBinder));
                foreach (Type type in extension.Types)
                {
                    try
                    {
                        binders.Add(runningContext.Kernel.CreateInstance<IDynamicTextRepeatItemBinder>(type));
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"创建重复项绑定器 \"{type}\" 失败。", ex);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("查找重复项绑定器失败。", ex);
            }
            return binders;
        }

        /// <summary>
        /// 创建重复项的表达式上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parent">外层表达式上下文</param>
        /// <param name="item">当前项</param>
        /// <param name="index">当前项序号（0 起）</param>
        /// <param name="count">项总数</param>
        /// <param name="binders">已发现的绑定器</param>
        /// <returns></returns>
        private ExpressionContext CreateItemContext(IRunningContext runningContext, ExpressionContext parent, object item, int index, int count, List<IDynamicTextRepeatItemBinder> binders)
        {
            ExpressionContext context = null;
            foreach (IDynamicTextRepeatItemBinder binder in binders)
            {
                try
                {
                    context = binder.CreateItemContext(runningContext, parent, itemName, tableName, item);
                }
                catch (FormatStringException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new FormatStringException($"重复项绑定器 \"{binder.GetType().FullName}\" 处理 foreach 项失败（项类型：{item?.GetType().FullName ?? "null"}）。", ex);
                }

                if (context != null)
                {
                    break;
                }
            }

            if (context == null)
            {
                if (!string.IsNullOrEmpty(tableName))
                {
                    throw new FormatStringException($"foreach 指定了 table=\"{tableName}\"，但没有可用的重复项绑定器处理项类型 \"{item?.GetType().FullName ?? "null"}\"。");
                }

                context = CreateDefaultItemContext(parent, item);
            }

            context.Parameters.Set(INDEX_PARAMETER, index);
            context.Parameters.Set(COUNT_PARAMETER, count);
            return context;
        }

        /// <summary>
        /// 创建默认的项表达式上下文（变量源项绑定为 ${项名:字段名}，其它项绑定为 @项名）
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        private ExpressionContext CreateDefaultItemContext(ExpressionContext parent, object item)
        {
            Type itemType = item?.GetType() ?? typeof(object);
            ExpressionResource expressionResource = new ExpressionResource(parent.Resource);
            DataItemResource dataItemResource = DataItemResource.Create(itemType, false, Comb.Empty, itemName, itemName);
            expressionResource.Variables.Add(dataItemResource);

            ExpressionContext context = new ExpressionContext(parent, expressionResource);
            if (item is IVariableSource variableSource)
            {
                context.VariableSources.Set(itemName, variableSource);
            }
            context.Parameters.Set(itemName, item);
            return context;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("<%foreach ").Append(expressionText).Append(" as ").Append(itemName);
            if (!string.IsNullOrEmpty(tableName))
            {
                builder.Append(" table=").Append(tableName);
            }
            if (separator != null)
            {
                builder.Append(" separator=\"").Append(EscapeSeparator(separator)).Append('"');
            }
            builder.Append("%>");
            builder.Append(body);
            if (emptyBody != null)
            {
                builder.Append("<%else%>").Append(emptyBody);
            }
            builder.Append("<%endforeach%>");
            return builder.ToString();
        }

        /// <summary>
        /// 转义分隔符文本
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string EscapeSeparator(string value)
        {
            StringBuilder builder = new StringBuilder(value.Length);
            foreach (char chr in value)
            {
                switch (chr)
                {
                    case '\\':
                        builder.Append("\\\\");
                        break;

                    case '"':
                        builder.Append("\\\"");
                        break;

                    case '\r':
                        builder.Append("\\r");
                        break;

                    case '\n':
                        builder.Append("\\n");
                        break;

                    case '\t':
                        builder.Append("\\t");
                        break;

                    default:
                        builder.Append(chr);
                        break;
                }
            }
            return builder.ToString();
        }
    }

    /// <summary>
    /// 动态文本控制标签类型
    /// </summary>
    internal enum DynamicTextControlKind
    {
        /// <summary>
        /// 不是控制标签
        /// </summary>
        None,

        /// <summary>
        /// foreach
        /// </summary>
        Foreach,

        /// <summary>
        /// endforeach
        /// </summary>
        EndForeach,

        /// <summary>
        /// else
        /// </summary>
        Else
    }

    /// <summary>
    /// 动态文本控制标签解析工具
    /// </summary>
    internal static class DynamicTextControlTag
    {
        /// <summary>
        /// 获取控制标签类型（大小写不敏感）
        /// </summary>
        /// <param name="tag">已去除首尾空白的标签内容</param>
        /// <returns></returns>
        public static DynamicTextControlKind GetKind(string tag)
        {
            if (string.IsNullOrEmpty(tag))
            {
                return DynamicTextControlKind.None;
            }

            string first = GetFirstToken(tag);
            if (first.Equals("foreach", StringComparison.OrdinalIgnoreCase))
            {
                return DynamicTextControlKind.Foreach;
            }
            if (first.Equals("endforeach", StringComparison.OrdinalIgnoreCase))
            {
                return DynamicTextControlKind.EndForeach;
            }
            if (first.Equals("else", StringComparison.OrdinalIgnoreCase))
            {
                return DynamicTextControlKind.Else;
            }
            return DynamicTextControlKind.None;
        }

        /// <summary>
        /// 校验控制标签
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="kind"></param>
        public static void ValidateTag(string tag, DynamicTextControlKind kind)
        {
            if (kind == DynamicTextControlKind.EndForeach && !tag.Equals("endforeach", StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatStringException($"endforeach 标签不接受参数：<%{tag}%>。");
            }

            if (kind == DynamicTextControlKind.Else && !tag.Equals("else", StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatStringException($"else 标签不接受参数：<%{tag}%>。");
            }
        }

        /// <summary>
        /// 查找与 foreach 匹配的 endforeach，并切分 else 分支
        /// </summary>
        /// <param name="text"></param>
        /// <param name="bodyStart">正文起始位置</param>
        /// <param name="end">可搜索范围的结束位置</param>
        /// <param name="openTag">foreach 标签文本（用于错误提示）</param>
        /// <param name="elseStart">else 标签起始位置（未找到为 -1）</param>
        /// <param name="elseEnd">else 标签结束位置（未找到为 -1）</param>
        /// <param name="closeStart">endforeach 标签起始位置</param>
        /// <param name="closeEnd">endforeach 标签结束位置</param>
        public static void FindRepeatBounds(string text, int bodyStart, int end, string openTag, out int elseStart, out int elseEnd, out int closeStart, out int closeEnd)
        {
            elseStart = -1;
            elseEnd = -1;
            closeStart = -1;
            closeEnd = -1;

            int depth = 0;
            int i = bodyStart;
            while (i < end)
            {
                // 转义
                if (text[i] == '\\' && i + 1 < end)
                {
                    if (text[i + 1] == '<' && i + 2 < end && text[i + 2] == '%')
                    {
                        i += 3;
                        continue;
                    }
                    if (text[i + 1] == '%' && i + 2 < end && text[i + 2] == '>')
                    {
                        i += 3;
                        continue;
                    }
                }

                if (i + 1 < end && text[i] == '<' && text[i + 1] == '%')
                {
                    int tagEnd = text.IndexOf("%>", i + 2, StringComparison.Ordinal);
                    if (tagEnd < 0 || tagEnd >= end)
                    {
                        break;
                    }

                    string tag = text.Substring(i + 2, tagEnd - (i + 2)).Trim();
                    DynamicTextControlKind kind = GetKind(tag);
                    if (kind == DynamicTextControlKind.Foreach)
                    {
                        // 尽早校验嵌套标签的格式
                        DynamicTextRepeatHeader.Parse(tag);
                        depth++;
                    }
                    else if (kind == DynamicTextControlKind.EndForeach)
                    {
                        ValidateTag(tag, kind);
                        if (depth == 0)
                        {
                            closeStart = i;
                            closeEnd = tagEnd + 2;
                            return;
                        }
                        depth--;
                    }
                    else if (kind == DynamicTextControlKind.Else)
                    {
                        ValidateTag(tag, kind);
                        if (depth == 0)
                        {
                            if (elseStart >= 0)
                            {
                                throw new FormatStringException($"foreach 标签 \"<%{openTag}%>\" 的正文中最多只能有一个 else 分支。");
                            }
                            elseStart = i;
                            elseEnd = tagEnd + 2;
                        }
                    }

                    i = tagEnd + 2;
                    continue;
                }

                i++;
            }

            throw new FormatStringException($"未找到与 \"<%{openTag}%>\" 匹配的 endforeach。");
        }

        /// <summary>
        /// 获取第一个空白分隔的标记
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private static string GetFirstToken(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsWhiteSpace(text[i]))
                {
                    return text.Substring(0, i);
                }
            }
            return text;
        }
    }

    /// <summary>
    /// foreach 标签头解析结果
    /// </summary>
    internal sealed class DynamicTextRepeatHeader
    {
        private static readonly Regex AsDelimiterRegex = new Regex(@"\s+as\s+", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex ItemNameRegex = new Regex(@"^[\p{L}_][\p{L}\p{Nd}_]*$", RegexOptions.Compiled);

        private DynamicTextRepeatHeader(string expression, string itemName, string tableName, string separator)
        {
            Expression = expression;
            ItemName = itemName;
            TableName = tableName;
            Separator = separator;
        }

        /// <summary>
        /// 集合表达式文本
        /// </summary>
        public string Expression
        {
            get;
        }

        /// <summary>
        /// 重复项变量名
        /// </summary>
        public string ItemName
        {
            get;
        }

        /// <summary>
        /// 表名（可空）
        /// </summary>
        public string TableName
        {
            get;
        }

        /// <summary>
        /// 项间分隔符（可空）
        /// </summary>
        public string Separator
        {
            get;
        }

        /// <summary>
        /// 解析 foreach 标签头
        /// </summary>
        /// <param name="tag">已去除首尾空白的标签内容</param>
        /// <returns></returns>
        public static DynamicTextRepeatHeader Parse(string tag)
        {
            string rest = tag.Substring("foreach".Length).Trim();
            if (rest.Length == 0)
            {
                throw new FormatStringException($"foreach 标签缺少集合表达式和项名：<%{tag}%>。");
            }

            MatchCollection matches = AsDelimiterRegex.Matches(rest);
            if (matches.Count == 0)
            {
                throw new FormatStringException($"foreach 标签缺少 \"as 项名\"：<%{tag}%>。");
            }

            Match asMatch = matches[matches.Count - 1];
            string expression = rest.Substring(0, asMatch.Index).Trim();
            string tail = rest.Substring(asMatch.Index + asMatch.Length).Trim();
            if (expression.Length == 0)
            {
                throw new FormatStringException($"foreach 标签的集合表达式为空：<%{tag}%>。");
            }
            if (tail.Length == 0)
            {
                throw new FormatStringException($"foreach 标签缺少项名：<%{tag}%>。");
            }

            List<string> tokens = Tokenize(tail);
            string itemName = tokens[0];
            if (!ItemNameRegex.IsMatch(itemName))
            {
                throw new FormatStringException($"foreach 标签的项名 \"{itemName}\" 不是合法的变量名：<%{tag}%>。");
            }
            if (itemName.Equals(DynamicTextRepeatSegment.INDEX_PARAMETER, StringComparison.OrdinalIgnoreCase)
                || itemName.Equals(DynamicTextRepeatSegment.COUNT_PARAMETER, StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatStringException($"foreach 标签的项名不能使用保留名 \"{itemName}\"：<%{tag}%>。");
            }

            string tableName = null;
            string separator = null;
            for (int i = 1; i < tokens.Count; i++)
            {
                string token = tokens[i];
                int equalIndex = token.IndexOf('=');
                if (equalIndex <= 0)
                {
                    throw new FormatStringException($"foreach 标签中存在无法识别的选项 \"{token}\"：<%{tag}%>。");
                }

                string key = token.Substring(0, equalIndex).Trim();
                string value = token.Substring(equalIndex + 1);
                if (key.Equals("table", StringComparison.OrdinalIgnoreCase))
                {
                    if (tableName != null)
                    {
                        throw new FormatStringException($"foreach 标签中重复指定了 table 选项：<%{tag}%>。");
                    }
                    tableName = value.Trim();
                    if (tableName.Length == 0)
                    {
                        throw new FormatStringException($"foreach 标签的 table 选项不能为空：<%{tag}%>。");
                    }
                }
                else if (key.Equals("separator", StringComparison.OrdinalIgnoreCase))
                {
                    if (separator != null)
                    {
                        throw new FormatStringException($"foreach 标签中重复指定了 separator 选项：<%{tag}%>。");
                    }
                    separator = value;
                }
                else
                {
                    throw new FormatStringException($"foreach 标签中存在无法识别的选项 \"{key}\"：<%{tag}%>。");
                }
            }

            return new DynamicTextRepeatHeader(expression, itemName, tableName, separator);
        }

        /// <summary>
        /// 分割标签参数（支持引号与转义）
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private static List<string> Tokenize(string text)
        {
            List<string> tokens = new List<string>();
            StringBuilder current = new StringBuilder();
            bool inQuote = false;
            bool hasContent = false;

            for (int i = 0; i < text.Length; i++)
            {
                char chr = text[i];
                if (inQuote)
                {
                    if (chr == '\\' && i + 1 < text.Length)
                    {
                        current.Append(Unescape(text[i + 1]));
                        i++;
                        continue;
                    }
                    if (chr == '"')
                    {
                        inQuote = false;
                        continue;
                    }
                    current.Append(chr);
                    hasContent = true;
                    continue;
                }

                if (chr == '"')
                {
                    inQuote = true;
                    hasContent = true;
                    continue;
                }

                if (char.IsWhiteSpace(chr))
                {
                    if (current.Length > 0 || hasContent)
                    {
                        tokens.Add(current.ToString());
                        current.Clear();
                        hasContent = false;
                    }
                    continue;
                }

                current.Append(chr);
                hasContent = true;
            }

            if (inQuote)
            {
                throw new FormatStringException($"foreach 标签中的引号未闭合：<%{text}%>。");
            }

            if (current.Length > 0 || hasContent)
            {
                tokens.Add(current.ToString());
            }
            return tokens;
        }

        /// <summary>
        /// 还原转义字符
        /// </summary>
        /// <param name="chr"></param>
        /// <returns></returns>
        private static char Unescape(char chr)
        {
            switch (chr)
            {
                case 'n':
                    return '\n';

                case 'r':
                    return '\r';

                case 't':
                    return '\t';

                default:
                    return chr;
            }
        }
    }
}
