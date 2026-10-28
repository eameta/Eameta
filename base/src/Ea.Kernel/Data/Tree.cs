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
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 泛型树形数据（提供中序遍历器）
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Tree<T> : ITree, IEnumerable
    {
        private Tree<T> parent;
        private TreeCollection<T> children;
        private readonly T value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public Tree(T value)
        {
            this.value = value;
        }

        /// <summary>
        /// 值
        /// </summary>
        public T Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Tree<T> Parent
        {
            get { return parent; }
            internal set { parent = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public TreeCollection<T> Children
        {
            get { return children ??= new TreeCollection<T>(this); }
        }

        /// <summary>
        /// 下一个兄弟节点
        /// </summary>
        public Tree<T> NextSibling
        {
            get
            {
                int index = GetIndex();
                if (index >= 0)
                {
                    int nextIndex = index + 1;
                    if (nextIndex < parent.Children.Count)
                    {
                        return parent.Children[nextIndex];
                    }
                }
                return null;
            }
        }

        /// <summary>
        /// 根据坐标查找节点（找不到时返回空值）
        /// </summary>
        /// <param name="coordinates"></param>
        /// <returns></returns>
        public T FindByCoordinates(params int[] coordinates)
        {
            ITree tree = TreeUtil.Find(this, coordinates);
            if (tree == null)
            {
                return default(T);
            }
            return ((Tree<T>) tree).value;
        }

        /// <summary>
        /// 获取所有上级包括自己（按先后顺序排序，自己排在最后）
        /// </summary>
        /// <returns></returns>
        public List<T> GetAncestories()
        {
            List<T> results = new List<T>();
            RecursiveAddAncestories(results);
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ancestories"></param>
        private void RecursiveAddAncestories(List<T> ancestories)
        {
            if (Parent != null)
            {
                Parent.RecursiveAddAncestories(ancestories);
            }
            ancestories.Add(Value);
        }

        #region ITree 成员

        /// <summary>
        /// 父节点
        /// </summary>
        ITree ITree.Parent
        {
            get { return Parent; }
        }

        /// <summary>
        /// 节点在兄弟节点集合中的顺序数（从0开始，如果不存在就为-1）
        /// </summary>
        /// <returns></returns>
        public int GetIndex()
        {
            if (parent != null)
            {
                return parent.Children.IndexOf(this);
            }
            return -1;
        }

        /// <summary>
        /// 子节点集合
        /// </summary>
        ITreeCollection ITree.Children
        {
            get { return Children; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasChild
        {
            get { return children != null && children.Count > 0; }
        }

        /// <summary>
        /// 根据坐标查找节点
        /// </summary>
        /// <param name="coordinates"></param>
        /// <returns></returns>
        public Tree<T> Find(params int[] coordinates)
        {
            return coordinates.Length == 0 ? this : Find(coordinates, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="coordinates"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        private Tree<T> Find(int[] coordinates, int index)
        {
            if (index >= coordinates.Length)
            {
                return null;
            }

            int local = coordinates[index];
            if (!HasChild || local >= Children.Count || local < 0)
            {
                return null;
            }

            Tree<T> localResult = Children[local];

            return index == coordinates.Length - 1 ? localResult : localResult.Find(coordinates, index + 1);
        }

        #endregion

        #region IEnumerator 成员

        ///<summary>
        ///返回一个循环访问集合的枚举数。
        ///</summary>
        ///<returns>
        ///可用于循环访问集合的 <see cref="T:System.Collections.IEnumerator"></see> 对象。
        ///</returns>
        ///<filterpriority>2</filterpriority>
        public IEnumerator GetEnumerator()
        {
            return new Enumerator<T>(this);
        }

        #endregion

        #region 输出内容用于检查

        /// <summary>
        /// 
        /// </summary>
        /// <param name="showCoordinates">显示坐标</param>
        /// <returns></returns>
        public string Inspect(bool showCoordinates)
        {
            StringBuilder builder = new StringBuilder();
            WriteInpect(builder, showCoordinates, 0);
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="showCoordinates"></param>
        /// <param name="indent"></param>
        private void WriteInpect(StringBuilder builder, bool showCoordinates, int indent)
        {
            builder.Append(' ', indent*2);
            if (showCoordinates)
            {
                builder.Append('[');
                int[] coordinates = TreeUtil.GetCoordinates(this);
                if (coordinates.Length != 0)
                {
                    builder.Append(Plain.Serialize(coordinates));
                }
                builder.Append(']');
            }
            builder.Append(Value.ToString());
            builder.AppendLine();
            foreach (Tree<T> child in Children)
            {
                child.WriteInpect(builder, showCoordinates, indent + 1);
            }
        }

        #endregion

        #region 私有类 － 中序深度优先遍历枚举器

        /// <summary>
        /// 中序深度优先遍历枚举器
        /// </summary>
        private class Enumerator<TN> : IEnumerator
        {
            private readonly Tree<TN> root;
            private Tree<TN> current;

            public Enumerator(Tree<TN> root)
            {
                this.root = root;
            }

            public bool MoveNext()
            {
                if (current == null)
                {
                    current = root;
                    return true;
                }

                if (current.HasChild)
                {
                    current = current.Children[0];
                }
                else if (current == root)
                {
                    // 只有一个根节点，且根节点没有子节点的情况
                    return false;
                }
                else if (current.NextSibling != null)
                {
                    current = current.NextSibling;
                }
                else
                {
                    while (current != root && current.Parent != null)
                    {
                        current = current.Parent;
                        if (current.NextSibling != null && current != root)
                        {
                            current = current.NextSibling;
                            return true;
                        }
                    }
                    return false;
                }

                if (current == root || current == root.Parent)
                {
                    return false;
                }

                return true;
            }

            public void Reset()
            {
                current = null;
            }

            public object Current
            {
                get { return current; }
            }
        }

        #endregion

        #region 静态方法 － 封装任意ITree型数据

        /// <summary>
        /// 封装数据
        /// </summary>
        /// <typeparam name="TN"></typeparam>
        /// <param name="tree">待转换数据</param>
        /// <returns></returns>
        public static Tree<TN> Wrap<TN>(TN tree)
            where TN : ITree
        {
            return Wrap<TN>(tree, null);
        }

        /// <summary>
        /// 封装数据
        /// </summary>
        /// <typeparam name="TN"></typeparam>
        /// <param name="tree">待转换数据</param>
        /// <param name="filter">过滤器</param>
        /// <returns></returns>
        public static Tree<TN> Wrap<TN>(TN tree, Predicate<TN> filter)
            where TN : ITree
        {
            return Wrap<TN, TN>(tree, filter, delegate(TN value) { return value; });
        }

        /// <summary>
        /// 封装数据
        /// </summary>
        /// <typeparam name="TN"></typeparam>
        /// <param name="tree">待转换数据</param>
        /// <param name="filter">过滤器</param>
        /// <returns></returns>
        public static Tree<TN> WrapAction<TN>(TN tree, Predicate<TN, TN> filter)
            where TN : ITree
        {
            return WrapAction<TN, TN>(tree, filter, delegate(TN value) { return value; });
        }


        /// <summary>
        /// 封装数据
        /// </summary>
        /// <typeparam name="TN"></typeparam>
        /// <typeparam name="TM"></typeparam>
        /// <param name="tree">待转换数据</param>
        /// <param name="converter">数据转换器</param>
        /// <returns></returns>
        public static Tree<TM> Wrap<TN, TM>(TN tree, Converter<TN, TM> converter)
            where TN : ITree
        {
            return Wrap<TN, TM>(tree, null, converter);
        }

        /// <summary>
        /// 封装数据
        /// </summary>
        /// <typeparam name="TN"></typeparam>
        /// <typeparam name="TM"></typeparam>
        /// <param name="tree">待转换数据</param>
        /// <param name="filter">过滤器</param>
        /// <param name="converter">数据转换器</param>
        /// <returns></returns>
        public static Tree<TM> Wrap<TN, TM>(TN tree, Predicate<TN> filter, Converter<TN, TM> converter)
            where TN : ITree
        {
            ArgumentValidation.CheckNull("tree", tree);

            Tree<TM> root;
            InnerWrap(out root, tree, filter, converter);
            return root;
        }

        /// <summary>
        /// 封装数据
        /// </summary>
        /// <typeparam name="TN"></typeparam>
        /// <typeparam name="TM"></typeparam>
        /// <param name="tree">待转换数据</param>
        /// <param name="filter">过滤器</param>
        /// <param name="converter">数据转换器</param>
        /// <returns></returns>
        public static Tree<TM> WrapAction<TN, TM>(TN tree, Predicate<TN, TN> filter, Converter<TN, TM> converter)
            where TN : ITree
        {
            ArgumentValidation.CheckNull("tree", tree);

            Tree<TM> root;
            InnerWrap(out root, tree, filter, converter);
            return root;
        }

        /// <summary>
        /// 内部使用的封装数据的方法
        /// </summary>
        /// <typeparam name="TN"></typeparam>
        /// <typeparam name="TM"></typeparam>
        /// <param name="gr"></param>
        /// <param name="r"></param>
        /// <param name="filter">过滤器</param>
        /// <param name="converter">数据转换器</param>
        private static void InnerWrap<TN, TM>(out Tree<TM> gr, TN r, Predicate<TN> filter, Converter<TN, TM> converter)
            where TN : ITree
        {
            gr = new Tree<TM>(converter(r));
            foreach (TN child in r.Children)
            {
                if (filter == null || filter(child))
                {
                    Tree<TM> gChild;
                    InnerWrap<TN, TM>(out gChild, child, filter, converter);
                    gr.Children.Add(gChild);
                }
            }
        }

        /// <summary>
        /// 内部使用的封装数据的方法
        /// </summary>
        /// <typeparam name="TN"></typeparam>
        /// <typeparam name="TM"></typeparam>
        /// <param name="gr"></param>
        /// <param name="r"></param>
        /// <param name="filter">过滤器</param>
        /// <param name="converter">数据转换器</param>
        private static void InnerWrap<TN, TM>(out Tree<TM> gr, TN r, Predicate<TN, TN> filter, Converter<TN, TM> converter)
            where TN : ITree
        {
            gr = new Tree<TM>(converter(r));
            foreach (TN child in r.Children)
            {
                if (filter == null || filter(child, r))
                {
                    Tree<TM> gChild;
                    InnerWrap<TN, TM>(out gChild, child, filter, converter);
                    gr.Children.Add(gChild);
                }
            }
        }

        #endregion
    }
}