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
using Ea.Data.Expressive;
using Ea.Data.Source;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 文本组装节点基类
    /// </summary>
    public abstract class TextBuildingNode : SecondaryMetaModelWithCombIdentified
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        TextBuildingNodeDataSources dataSources;
        private TextBuildingNode parent;
        private TextBuildingNodeCollection children;
        private string paddingText;
        private char paddingChar;

        private ExpressionResource expressionResource;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public TextBuildingNode Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 数据源
        /// </summary>
        public TextBuildingNodeDataSources DataSources
        {
            get { return dataSources ??= new TextBuildingNodeDataSources() { TextBuildingNode = this }; }
            set
            {
                if (value != null)
                {
                    value.TextBuildingNode = this;
                }
                dataSources = value;
            }
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 前缀
        /// </summary>
        [XmlIgnoreValue("")]
        public virtual string Prefix
        {
            get;
            set;
        }

        /// <summary>
        /// 后缀
        /// </summary>
        [XmlIgnoreValue("")]
        public virtual string Suffix
        {
            get;
            set;
        }

        /// <summary>
        /// 填充方式
        /// </summary>
        [XmlIgnoreValue(TextPaddingType.None)]
        public virtual TextPaddingType PaddingType
        {
            get;
            set;
        }

        /// <summary>
        /// 最大长度
        /// </summary>
        [XmlIgnoreValue(0)]
        public virtual int MaxLength
        {
            get;
            set;
        }

        /// <summary>
        /// 填充文本
        /// </summary>
        [XmlIgnoreValue("")]
        public virtual string PaddingText
        {
            get { return paddingText; }
            set
            {
                paddingText = value;
                if (string.IsNullOrEmpty(value))
                {
                    paddingChar = ' ';
                }
                else
                {
                    paddingChar = paddingText[0];
                }
            }
        }

        /// <summary>
        /// 分隔符（数据源为多数据时有效）
        /// </summary>
        [XmlIgnoreValue("")]
        public string Separator
        {
            get;
            set;
        }

        /// <summary>
        /// 子节点
        /// </summary>
        public TextBuildingNodeCollection Children
        {
            get { return children ??= new TextBuildingNodeCollection(this); }
        }

        #region 数据资源

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        #endregion

        #region 递归获取下级

        /// <summary>
        /// 深度优先遍历获取下级节点
        /// </summary>
        /// <param name="includeSelf"></param>
        /// <returns></returns>
        public IList<TextBuildingNode> GetDescendants(bool includeSelf)
        {
            List<TextBuildingNode> descendants = new List<TextBuildingNode>();
            if (includeSelf)
            {
                RecursiveAddTo(descendants);
            }
            else
            {
                foreach (TextBuildingNode node in Children)
                {
                    node.RecursiveAddTo(descendants);
                }
            }
            return descendants;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="list"></param>
        private void RecursiveAddTo(List<TextBuildingNode> list)
        {
            list.Add(this);
            foreach(TextBuildingNode node in Children)
            {
                node.RecursiveAddTo(list);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetLevelIndex()
        {
            return Parent == null ? 0 : Parent.GetLevelIndex() + 1;
        }

        /// <summary>
        /// 预演
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        /// <returns></returns>
        public void DryRun(IRunningContext runningContext, StringBuilder builder)
        {
            if (!String.IsNullOrEmpty(Prefix))
            {
                builder.Append(Prefix);
            }
            DryRunItSelf(runningContext, builder);
            if (Children.Count > 0)
            {
                foreach (TextBuildingNode child in Children)
                {
                    child.DryRun(runningContext, builder);
                }
            }
            if (!String.IsNullOrEmpty(Suffix))
            {
                builder.Append(Suffix);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        protected abstract void DryRunItSelf(IRunningContext runningContext, StringBuilder builder);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="builder"></param>
        /// <returns></returns>
        internal void BuildInternal(IRunningContext runningContext, ExpressionContext expressionContext, StringBuilder builder)
        {
            if (!String.IsNullOrEmpty(Prefix))
            {
                builder.Append(Prefix);
            }

            List<ExpressionContext> childrenExpressionContexts = null;
            if (DataSources != null && !DataSources.IsEmpty)
            {
                if (DataSources.IsMultiple)
                {
                    childrenExpressionContexts = DataSources.CreateMultiple(runningContext, expressionContext);
                }
                else
                {
                    expressionContext = DataSources.Prepare(runningContext, expressionContext);
                }
            }

            builder.Append(Process(EvaluateItSelf(runningContext, expressionContext)));

            if (Children.Count > 0)
            {
                if (childrenExpressionContexts == null)
                {
                    BuildChildren(runningContext, expressionContext, builder);
                }
                else
                {
                    bool first = true;
                    string separator = Separator ?? string.Empty;
                    foreach (ExpressionContext childrenExpressionContext in childrenExpressionContexts)
                    {
                        if (first)
                        {
                            first = false;
                        }
                        else
                        {
                            builder.Append(separator);
                        }
                        BuildChildren(runningContext, childrenExpressionContext, builder);
                    }
                }
            }

            if (!String.IsNullOrEmpty(Suffix))
            {
                builder.Append(Suffix);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private string Process(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            // 处理最大长度限制
            if (MaxLength > 0)
            {
                if (text.Length > MaxLength)
                {
                    text = text.Substring(0, MaxLength);
                }

                // 处理填充
                if (PaddingType != TextPaddingType.None && paddingChar != Char.MinValue && text.Length < MaxLength)
                {
                    if (PaddingType == TextPaddingType.Left)
                    {
                        text = text.PadLeft(MaxLength, paddingChar);
                    }
                    else
                    {
                        text = text.PadRight(MaxLength, paddingChar);
                    }
                }
            }
            return text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="builder"></param>
        private void BuildChildren(IRunningContext runningContext, ExpressionContext expressionContext, StringBuilder builder)
        {
            foreach (TextBuildingNode child in Children)
            {
                child.BuildInternal(runningContext, expressionContext, builder);
            }
        }

        /// <summary>
        /// 收集节点引用的来源字段；子类覆写以补充自身字段引用，并应调用基类处理先决条件与子节点
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        public virtual void CollectSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            if (sourceFieldBits == null)
            {
                return;
            }
            MergeExpressionSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix, Precondition);
            if (!DataSources.IsEmpty)
            {
                // 已确认长期接受保守全字段策略：DataSources 内嵌套数据源引用无法静态精确枚举，统一合并全部来源字段，避免漏监听与漏加载 LOB
                MergeAllSourceFieldBits(sourceFieldBits);
            }
            foreach (TextBuildingNode child in Children)
            {
                child.CollectSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
            }
        }

        /// <summary>
        /// 保守合并全部来源字段
        /// </summary>
        /// <param name="sourceFieldBits"></param>
        protected void MergeAllSourceFieldBits(JoinFieldBits sourceFieldBits)
        {
            if (sourceFieldBits == null || sourceFieldBits.Entity == null)
            {
                return;
            }
            sourceFieldBits.AddRange(new JoinSequence(sourceFieldBits.Entity), sourceFieldBits.Entity.Fields);
        }

        /// <summary>
        /// 合并表达式引用的来源字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="expressions"></param>
        protected void MergeExpressionSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix, params Expression[] expressions)
        {
            if (sourceFieldBits == null || expressions == null || expressions.Length == 0)
            {
                return;
            }
            IEntityService entityService = runningContext.Service<IEntityService>();
            foreach (Expression expression in expressions)
            {
                if (!Expression.IsNullOrEmpty(expression))
                {
                    sourceFieldBits.Merge(EntityVariable.GetFieldBits(entityService.Configurator, expressionResource, sourcePrefix, expression));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="builder"></param>
        /// <returns></returns>
        protected virtual string EvaluateItSelf(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return String.Empty;
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        public virtual void Initialize(IRunningContext runningContext)
        {
            DataSources.Initialize(runningContext);

            if (!DataSources.IsEmpty)
            {
                expressionResource = new ExpressionResource(base.ExpressionResource);
                expressionResource = DataSources.Prepare(runningContext, expressionResource);
            }

            List<Comb> errorNodes = new List<Comb>();
            foreach(TextBuildingNode child in Children)
            {
                try
                {
                    child.Initialize(runningContext);
                }
                catch(Exception ex)
                {
                    errorNodes.Add(child.Id);

                    MetaModelException mme = new MetaModelException(child, $"{nameof(TextBuildingNode)}({Id}) initialize error.", ex);
                    Logger.Error(mme);
                    continue;
                }
            }

            // 删除异常节点
            if (errorNodes.Count > 0)
            {
                foreach (Comb errorNodeId in errorNodes)
                {
                    Children.Remove(errorNodeId);
                }
            }
        }

        #endregion

        #region 元模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            List<string> strings = new List<string>();
            if (DataSources.IsMultiple)
            {
                strings.Add(runningContext.Kernel.Resource.GetPropertyString<DataSources>(nameof(DataSources.IsMultiple)));
                if (!string.IsNullOrEmpty(Separator))
                {
                    strings.Add(Separator);
                }
            }
            else if (DataSources.Items.Count > 0)
            {
                strings.Add($"{DataSources.Items.Count}个补充数据");
            }
            return CUtil.Join(strings, "/");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(Children), Id);
        }

        #endregion
    }
}
