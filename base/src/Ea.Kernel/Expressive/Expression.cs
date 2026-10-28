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
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Antlr.Runtime.Tree;
using Ea.Data;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式基类
    /// </summary>
    [TypeAbbreviation(nameof(Expression))]
    public abstract class Expression : IEnumerable<Expression>, IXmlIgnoreDynamic
    {
        /// <summary>
        /// 空表达式
        /// </summary>
        public static readonly Expression Empty = new EmptyExpression();

        /// <summary>
        /// 空表达式文本
        /// </summary>
        public const string EmptyExpressionString = EmptyExpression.TOKEN;

        private ExpressionCollection children;
        private string stringCache;
        // 原始表达式文本（含注释与空白），由 ExpressionParser 在解析时记录
        private string rawText;

        /// <summary>
        /// 
        /// </summary>
        protected Expression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="children"></param>
        protected Expression(params Expression[] children)
        {
            if (children != null)
            {
                List<Expression> list = new List<Expression>();
                foreach (Expression child in children)
                {
                    list.Add(child.DeeplyClone(this));
                }
                this.children = new ExpressionCollection(list);
            }
        }

        /// <summary>
        /// 操作符优先级
        /// </summary>
        internal virtual OperatorPriority Priority
        {
            get { return OperatorPriority.None; }
        }

        /// <summary>
        /// 父表达式
        /// </summary>
        public Expression Parent
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsEmpty
        {
            get { return this is EmptyExpression; }
        }

        /// <summary>
        /// 子表达式集合
        /// </summary>
        public ExpressionCollection Children
        {
            get { return children ??= new ExpressionCollection(null); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        public void Serialize(StringBuilder builder)
        {
            ArgumentValidation.CheckNull(nameof(builder), builder);
            // 确保表达式已经验证
            InnerSerialize(builder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected abstract void InnerSerialize(StringBuilder builder);

        /// <summary>
        /// 原始表达式文本（含注释与空白）。由 ExpressionParser 在解析时记录，
        /// 用于在序列化往返中保留注释与换行，实现无损往返。
        /// 为空时 ToString 回退到由对象树重建的规范化文本。
        /// </summary>
        internal string RawText
        {
            get { return rawText; }
            set
            {
                rawText = value;
                // 原文变化后，规范文本缓存失效
                stringCache = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            if (stringCache == null)
            {
                // 优先返回原始表达式文本（含注释与空白），实现无损序列化往返；
                // 否则回退到由对象树重建的规范化文本
                if (!string.IsNullOrEmpty(rawText))
                {
                    stringCache = rawText;
                }
                else
                {
                    StringBuilder builder = new StringBuilder();
                    Serialize(builder);
                    stringCache = builder.ToString();
                }
            }
            return stringCache;
        }

        #region 重载等于

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj is null || !(obj is Expression target))
            {
                return false;
            }

            return target.ToString() == ToString();
        }

        /// <summary>
        /// 重载操作符==
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator ==(Expression op1, Expression op2)
        {
            return Equals(op1, op2);
        }

        /// <summary>
        /// 重载操作符!=
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator !=(Expression op1, Expression op2)
        {
            return !Equals(op1, op2);
        }

        #endregion

        #region 简单估值

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        internal T Evaluate<T>(ExpressionContext expressionContext)
        {
            return (T) Evaluate(expressionContext, typeof (T));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        internal object Evaluate(ExpressionContext expressionContext, Type resultType)
        {
            if (!(this is ISimpleEvaluatable))
            {
                throw new NotSupportedException();
            }

            ArgumentValidation.CheckNull(nameof(resultType), resultType);
            ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);
            return ((ISimpleEvaluatable) this).Evaluate(expressionContext, resultType);
        }

        #endregion

        #region 表达式估值

        /// <summary>
        /// 表达式估值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public T Evaluate<T>(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);
            return EvaluateInternal<T>(runningContext, expressionContext);
        }

        /// <summary>
        /// 表达式估值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        public object Evaluate(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);
            return EvaluateInternal(runningContext, expressionContext, resultType);
        }

        /// <summary>
        /// 表达式估值（内部调用，减少参数验证，提高效率）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        internal object EvaluateInternal(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            try
            {
                object value = EvaluateImpl(runningContext, expressionContext, resultType);

                if (value == null)
                {
                    return value;
                }

                // 转换为基类型
                if (value.GetType().IsAssignableTo(resultType))
                {
                    return value;
                }

                return resultType == BaseTypeUtil.TypeObject ? value: Convert.ChangeType(value, resultType);
            }
            catch (Exception ex)
            {
                throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Expressive_Expression_Evaluate_Error, this, resultType), ex);
            }
        }

        /// <summary>
        /// 表达式估值（内部调用，减少参数验证，提高效率）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        internal T EvaluateInternal<T>(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Type resultType = typeof(T);

            object value;
            try
            {
                value = EvaluateImpl(runningContext, expressionContext, resultType);
            }
            catch (Exception ex)
            {
                throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Expressive_Expression_Evaluate_Error, this, typeof(T)), ex);
            }

            if (value == null)
            {
                return default(T);
            }

            // 转换为基类型
            if (value.GetType().IsAssignableTo(typeof(T)))
            {
                return (T)value;
            }

            try
            {
                return (T)(resultType == BaseTypeUtil.TypeObject
                                    ? value
                                    : Convert.ChangeType(value, resultType));
            }
            catch (Exception ex)
            {
                throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Expressive_Expression_Evaluate_ChangeTypeError, this, value?.GetType(), typeof(T)), ex);
            }
        }

        /// <summary>
        /// 表达式估值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected abstract object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType);

        /// <summary>
        /// 当前表达式是否可以估值（即不含查询量）
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public virtual bool IsEvaluable(ExpressionResource expressionResource)
        {
            return IsEvaluableChildren(expressionResource);
        }

        /// <summary>
        /// 当前所有的子表达式是否可以估值（即不含查询量）
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        private bool IsEvaluableChildren(ExpressionResource expressionResource)
        {
            if (children != null && children.Count > 0)
            {
                foreach (Expression child in children)
                {
                    if (!child.IsEvaluable(expressionResource))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        #endregion

        #region 替换

        /// <summary>
        /// 替换符合条件的表达式为给定的表达式
        /// </summary>
        /// <param name="handler"></param>
        /// <param name="replace"></param>
        /// <returns></returns>
        public Expression Replace(Predicate<Expression> handler, Expression replace)
        {
            Expression match = Find(handler);

            if (match == this)
            {
                return replace;
            }

            // 复制整个表达式树
            Expression copy = CreateExpression();
            ReplaceOrClone(copy, null, match, replace);
            return copy;
        }

        /// <summary>
        /// 依次通过替换器一一替换
        /// </summary>
        /// <param name="replacer"></param>
        /// <returns></returns>
        public Expression Replace(Func<Expression, Expression> replacer)
        {
            // 快速处理根表达式的替换
            Expression replaced = replacer(this);
            if (replaced != this)
            {
                return replaced;
            }

            Expression copy = CreateExpression();
            ReplaceOrClone(copy, null, replacer);
            return copy;
        }

        #endregion

        #region 化简

        /// <summary>
        /// 化简
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public Expression Reduce(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return InnerReduce(runningContext, expressionContext);
        }

        /// <summary>
        /// 化简
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected virtual Expression InnerReduce(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return this;
        }

        #endregion

        #region 构建友好表达式文本

        /// <summary>
        /// 构建友好表达式文本
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        public void WriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            InnerWriteDisplayText(builder, options);
        }

        /// <summary>
        /// 构建友好表达式文本
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected abstract void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options);

        #endregion

        #region 表达树分析

        /// <summary>
        /// 
        /// </summary>
        internal virtual bool DisableParseChildren
        {
            get => false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="_parent"></param>
        /// <param name="tree"></param>
        /// <param name="handler"></param>
        internal void ParseChildren(Kernel kernel, Expression _parent, CommonTree tree, Func<Kernel, Expression, CommonTree, Expression> handler)
        {
            try
            {
                if (tree.ChildCount == 0 || DisableParseChildren)
                {
                    InitializeParentAndChildren(_parent, null);
                }
                else
                {
                    List<Expression> list = new List<Expression>();
                    foreach (CommonTree child in tree.Children)
                    {
                        list.Add(handler(kernel, this, child));
                    }
                    InitializeParentAndChildren(_parent, list);
                }
            }
            catch (ExpressiveParseException ex)
            {
                ExpressionParsePositionException eppe;
                if (ExpressionParser.TrySyntaxError(tree, ex.Message, ex, out eppe))
                {
                    // 可以分析细节信息，则封装后抛出
                    throw eppe;
                }

                // 否则直接抛出
                throw;
            }
        }

        #endregion

        #region 私有帮助方法（替换、查找、克隆、初始化）

        /// <summary>
        /// 替换或克隆
        /// </summary>
        /// <param name="copy"></param>
        /// <param name="copyParent"></param>
        /// <param name="match"></param>
        /// <param name="replace"></param>
        /// <returns></returns>
        private void ReplaceOrClone(Expression copy, Expression copyParent, Expression match, Expression replace)
        {
            if (children.Count > 0)
            {
                List<Expression> copyChildren = new List<Expression>(children.Count);
                foreach (Expression child in children)
                {
                    if (ReferenceEquals(child, match))
                    {
                        // 匹配时进行替换
                        copyChildren.Add(replace.DeeplyClone(copy));
                    }
                    else
                    {
                        // 替换 或 复制
                        Expression copyChild = child.CreateExpression();
                        child.ReplaceOrClone(copyChild, copy, match, replace);
                        copyChildren.Add(copyChild);
                    }
                }
                copy.InitializeParentAndChildren(copyParent, copyChildren);
            }
            else
            {
                copy.InitializeParentAndChildren(copyParent, null);
            }
        }

        /// <summary>
        /// 替换或克隆
        /// </summary>
        /// <param name="copy"></param>
        /// <param name="copyParent"></param>
        /// <param name="replacer"></param>
        /// <returns></returns>
        private void ReplaceOrClone(Expression copy, Expression copyParent, Func<Expression, Expression> replacer)
        {
            if (children != null && children.Count > 0)
            {
                List<Expression> copyChildren = new List<Expression>(children.Count);
                foreach (Expression child in children)
                {
                    Expression replaced = replacer == null ? child : replacer(child);
                    if (ReferenceEquals(child, replaced))
                    {
                        // 相等时进行深度复制，并处理下级表达式的替换
                        Expression copyChild = child.CreateExpression();
                        if (this is INewExpressionResource)
                        {
                            // 表达式内部有新表达式资源时，不执行替换，仅克隆
                            child.ReplaceOrClone(copyChild, copy, null);
                        }
                        else
                        {
                            // 继续执行替换或克隆
                            child.ReplaceOrClone(copyChild, copy, replacer);
                        }
                        copyChildren.Add(copyChild);
                    }
                    else
                    {
                        // 不相等表明需要进行替换
                        copyChildren.Add(replaced.DeeplyClone(copy));
                    }
                }
                copy.InitializeParentAndChildren(copyParent, copyChildren);
            }
            else
            {
                copy.InitializeParentAndChildren(copyParent, null);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_parent"></param>
        /// <param name="_children"></param>
        private void InitializeParentAndChildren(Expression _parent, IList<Expression> _children)
        {
            InitializeCheckParentAndChildren(_parent, _children);
            Parent = _parent;
            children = InitializeGetChildren(_children);
        }

        /// <summary>
        /// 初始化时检查上级和子级
        /// </summary>
        /// <param name="_parent"></param>
        /// <param name="_children"></param>
        protected virtual void InitializeCheckParentAndChildren(Expression _parent, IList<Expression> _children)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_children"></param>
        /// <returns></returns>
        internal virtual ExpressionCollection InitializeGetChildren(IList<Expression> _children)
        {
            return new ExpressionCollection(_children);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cloneParent"></param>
        /// <returns></returns>
        private Expression DeeplyClone(Expression cloneParent)
        {
            Expression clone = CreateExpression();
            if (children != null && children.Count > 0)
            {
                List<Expression> cloneChildren = new List<Expression>();
                foreach (Expression child in children)
                {
                    cloneChildren.Add(child.DeeplyClone(clone));
                }
                clone.InitializeParentAndChildren(cloneParent, cloneChildren);
            }
            else
            {
                clone.InitializeParentAndChildren(cloneParent, null);
            }
            return clone;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        private Expression Find(Predicate<Expression> handler)
        {
            if (handler(this))
            {
                return this;
            }

            if (children.Count > 0)
            {
                foreach (Expression child in children)
                {
                    Expression result = child.Find(handler);
                    if (result != null)
                    {
                        return result;
                    }
                }
            }

            return null;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract Expression Create();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected Expression CreateExpression()
        {
            Expression expression = Create();
            OnCreatedExpression(expression);
            return expression;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        protected virtual void OnCreatedExpression(Expression expression)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T As<T>() where T: Expression
        {
            return (T)this;
        }

        /// <summary>
        /// 封装为压缩表达式
        /// </summary>
        /// <returns></returns>
        public ExpressionCompressed ToCompressed()
        {
            return new ExpressionCompressed(this);
        }

        #region IXmlIgnoreDynamic 成员

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore => IsEmpty;

        #endregion

        #region 中序遍历

        #region IEnumerator<Expression>

        IEnumerator<Expression> IEnumerable<Expression>.GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
        }

        private sealed class Enumerator : IEnumerator<Expression>
        {
            private Expression root;

            private Expression current;
            private readonly Stack<List<Expression>> siblingStack = new Stack<List<Expression>>();

            public Enumerator(Expression root)
            {
                ArgumentValidation.CheckNull("root", root);
                this.root = root;
            }

            Expression IEnumerator<Expression>.Current
            {
                get { return current; }
            }

            public void Dispose()
            {
                current = null;
                root = null;
            }

            public bool MoveNext()
            {
                if (current == null)
                {
                    current = root;
                    return true;
                }

                if (current.children != null && current.children.Count > 0)
                {
                    siblingStack.Push(new List<Expression>(current.children));
                    current = current.children[0];
                }
                else if (ReferenceEquals(current, root))
                {
                    // 只有一个根节点，且根节点没有子节点的情况
                    return false;
                }
                else if (HasNextSibling())
                {
                    current = GetNextSibling();
                }
                else
                {
                    while (!ReferenceEquals(current, root))
                    {
                        if (current.Parent == null)
                        {
                            // 非根表达式必须具有上级表达式
                            throw new EaException(String.Format("在表达式{0}的子表达式{1}没有设置上级表达式。", root, current));
                        }
                        current = current.Parent;
                        siblingStack.Pop();
                        if (!ReferenceEquals(current, root) && HasNextSibling())
                        {
                            current = GetNextSibling();
                            return true;
                        }
                    }
                    return false;
                }

                if (ReferenceEquals(current, root) || ReferenceEquals(current, root.Parent))
                {
                    return false;
                }

                return true;
            }

            /// <summary>
            /// 是否有下一个节点
            /// </summary>
            /// <returns></returns>
            private bool HasNextSibling()
            {
                List<Expression> siblings = siblingStack.Peek();
                int index = IndexOf(siblings, current);
                if (index < 0)
                {
                    // 出现了不存在的表达式
                    throw new EaException(String.Format("在表达式{0}中不存在子表达式{1}。", root, current));
                }
                return index + 1 < siblings.Count;
            }

            /// <summary>
            /// 获取下一个子节点
            /// </summary>
            /// <returns></returns>
            private Expression GetNextSibling()
            {
                List<Expression> siblings = siblingStack.Peek();
                int index = IndexOf(siblings, current);
                if (index + 1 < siblings.Count)
                {
                    return siblings[index + 1];
                }
                return null;
            }

            /// <summary>
            /// 
            /// </summary>
            public void Reset()
            {
                current = null;
            }

            /// <summary>
            /// 
            /// </summary>
            public object Current
            {
                get { return current; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="list"></param>
            /// <param name="item"></param>
            /// <returns></returns>
            private int IndexOf(IList<Expression> list, Expression item)
            {
                int num = list.Count;
                for (int i = 0; i < num; i++)
                {
                    if (ReferenceEquals(list[i], item))
                    {
                        return i;
                    }
                }
                return -1;
            }
        }

        #endregion

        #endregion

        #region 工具方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static bool IsNullOrEmpty(Expression expression)
        {
            return expression == null || expression.IsEmpty;
        }

        #region 轮询

        /// <summary>
        /// 轮询给定表达式中的所有表达式
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="action"></param>
        public static void ForEach(Expression expression, Action<Expression> action)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);
            ArgumentValidation.CheckNull(nameof(action), action);
            ForEachInner(expression, action);
        }

        /// <summary>
        /// 轮询给定表达式中的所有表达式
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="action"></param>
        private static void ForEachInner(Expression expression, Action<Expression> action)
        {
            action(expression);
            foreach (Expression child in expression.Children)
            {
                ForEachInner(child, action);
            }
        }

        /// <summary>
        /// 轮询给定表达式中的所有表达式，任一为假返回假则停止轮询，否则返回真
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public static bool ForEach(Expression expression, Predicate<Expression> predicate)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);
            ArgumentValidation.CheckNull(nameof(predicate), predicate);
            return ForEachInner(expression, predicate);
        }

        /// <summary>
        /// 轮询给定表达式中的所有表达式
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        private static bool ForEachInner(Expression expression, Predicate<Expression> predicate)
        {
            if (!predicate(expression))
            {
                return false;
            }
            foreach (Expression child in expression.Children)
            {
                if (!ForEachInner(child, predicate))
                {
                    return false;
                }
            }
            return true;
        }

        #endregion

        #region 高级轮询（带表达式资源转换）

        /// <summary>
        /// 高级轮询（带表达式资源转换）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="handler">处理函数，返回真继续轮询，返回假则停止轮询</param>
        /// <returns>是否继续轮询</returns>
        public bool Recurse(IRunningContext runningContext, ExpressionResource expressionResource, Func<IRunningContext, ExpressionResource, Expression, bool> handler)
        {
            ArgumentNullException.ThrowIfNull(runningContext);
            ArgumentNullException.ThrowIfNull(expressionResource);
            ArgumentNullException.ThrowIfNull(handler);
            return RecurseImpl(runningContext, expressionResource, handler);
        }

        /// <summary>
        /// 高级轮询（带表达式资源转换）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="handler">处理函数，返回真继续轮询，返回假则停止轮询</param>
        /// <returns>是否继续轮询</returns>
        protected virtual bool RecurseImpl(IRunningContext runningContext, ExpressionResource expressionResource, Func<IRunningContext, ExpressionResource, Expression, bool> handler)
        {
            bool result = handler(runningContext, expressionResource, this);
            if (!result)
            {
                return false;
            }

            foreach(Expression child in Children)
            {
                result = child.RecurseImpl(runningContext, expressionResource, handler);
                if (!result)
                {
                    return false;
                }
            }

            return result;
        }

        #endregion

        #region 逻辑表达式

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static Expression Not(Expression expression)
        {
            if (IsNullOrEmpty(expression))
            {
                return expression;
            }
            return new NotExpression(expression);
        }

        /// <summary>
        /// 将左右条件用Or连接起来，允许参数为空（左右全空也允许）
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Expression Or(Expression left, Expression right)
        {
            if (IsNullOrEmpty(left))
            {
                return right;
            }
            return right == null ? left : new OrExpression(left, right);
        }

        /// <summary>
        /// 将集合中的条件用Or连接起来，集合为空时，返回空
        /// </summary>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static Expression Or(IEnumerable<Expression> enumerable)
        {
            Expression or = null;
            foreach (Expression expression in enumerable)
            {
                or = Or(expression, or);
            }
            return or;
        }

        /// <summary>
        /// 将左右条件用And连接起来，允许参数为空（左右全空也允许）
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Expression And(Expression left, Expression right)
        {
            if (IsNullOrEmpty(right))
            {
                return left;
            }
            return left == null ? right : new AndExpression(left, right);
        }

        /// <summary>
        /// 将集合中的条件用And连接起来，集合为空时，返回空值
        /// </summary>
        /// <param name="expressions"></param>
        /// <returns></returns>
        public static Expression And(params Expression[] expressions)
        {
            return And((IEnumerable<Expression>) expressions);
        }

        /// <summary>
        /// 将集合中的条件用And连接起来，当集合为空时，返回空值
        /// </summary>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static Expression And(IEnumerable<Expression> enumerable)
        {
            Expression add = null;
            foreach (Expression expression in enumerable)
            {
                add = And(expression, add);
            }
            return add;
        }

        #endregion

        /// <summary>
        /// 创建变化执行句柄
        /// </summary>
        /// <param name="changing"></param>
        /// <returns></returns>
        public static Func<Expression, Expression> CreateChangeHandler(ExpressionResourceChanging changing)
        {
            return new Changer(changing).Change;
        }

        #region 变化执行器

        /// <summary>
        /// 
        /// </summary>
        private sealed class Changer
        {
            private readonly ExpressionResourceChanging changing;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="changing"></param>
            public Changer(ExpressionResourceChanging changing)
            {
                this.changing = changing;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="expression"></param>
            /// <returns></returns>
            public Expression Change(Expression expression)
            {
                if (changing == null)
                {
                    return expression;
                }

                return changing.Change(expression);
            }
        }

        #endregion

        #endregion

        #region 空表达式

        /// <summary>
        /// 空表达式
        /// </summary>
        private sealed class EmptyExpression: ValueExpression
        {
            /// <summary>
            /// 
            /// </summary>
            public const string TOKEN = "empty";

            /// <summary>
            /// 
            /// </summary>
            public override object ObjectValue => null;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            protected override void InnerSerialize(StringBuilder builder)
            {
                builder.Append(TOKEN);
            }

            /// <summary>
            /// 表达式估值
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="expressionContext"></param>
            /// <param name="resultType"></param>
            /// <returns></returns>
            protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
            {
                return null;
            }

            /// <summary>
            /// 构建友好表达式文本
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="options"></param>
            protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
            {
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override Expression Create()
            {
                return new EmptyExpression();
            }
        }

        #endregion

        #region 朴素表达式

        /// <summary>
        /// 是否是朴素表达式，即不含变量（除查询量）和非全局参数
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static bool IsPlain(IRunningContext runningContext, ExpressionResource expressionResource, Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            ArgumentValidation.CheckNull(nameof(expression), expression);

            return ForEach(expression, expression =>
            {
                if (expression is VariableExpression variable)
                {
                    if (!expressionResource.Queriables.Contains(variable.VariableName.SourcePrefix))
                    {
                        return false;
                    }
                }
                else if (expression is ParameterExpression parameter)
                {
                    if (!expressionResource.Parameters.Get(runningContext, parameter.Name).IsGlobal)
                    {
                        return false;
                    }
                }
                return true;
            });
        }

        /// <summary>
        /// 转换当前表达式为朴素表达式（处理条件，非查询量的变量和局部参数提前估值）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public Expression ToPlain(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionContext), expressionContext);

            ExpressionResource expressionResource = expressionContext.Resource;
            // 处理条件，非查询量的变量和局部参数提前估值
            return Replace(expression =>
            {
                if (expression is VariableExpression variable)
                {
                    if (!expressionResource.Queriables.Contains(variable.VariableName.SourcePrefix))
                    {
                        object value = expression.Evaluate(runningContext, expressionContext, typeof(object));
                        return ValueExpression.Create(value);
                    }
                }
                else if (expression is ParameterExpression parameter)
                {
                    if (!expressionResource.Parameters.Get(runningContext, parameter.Name).IsGlobal)
                    {
                        object value = expression.Evaluate(runningContext, expressionContext, typeof(object));
                        return ValueExpression.Create(value);
                    }
                }
                return expression;
            });
        }

        #endregion

        #region 解析错误位置异常

        /// <summary>
        /// 表达式解析位置异常
        /// </summary>
        internal sealed class ExpressionParsePositionException : EaException
        {
            /// <summary>
            /// 表达式解析位置异常
            /// </summary>
            /// <param name="message"></param>
            /// <param name="line"></param>
            /// <param name="charPositionInLine"></param>
            /// <param name="ex"></param>
            public ExpressionParsePositionException(string message, int line, int charPositionInLine, Exception ex) : base(message, ex)
            {
                Line = line;
                CharPositionInLine = charPositionInLine;
            }

            /// <summary>
            /// 行数
            /// </summary>
            public int Line
            {
                get;
            }

            /// <summary>
            /// 行内字符位置
            /// </summary>
            public int CharPositionInLine
            {
                get;
            }
        }

        #endregion
    }
}