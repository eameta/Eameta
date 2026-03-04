using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 树的广度优先遍历器
    /// </summary>
    public sealed class TreeBreadthFirstEnumerator<T>: IEnumerator<T> where T : class, ITree
    {
        private readonly T root;
        private T current;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        public TreeBreadthFirstEnumerator(T root)
        {
            ArgumentValidation.CheckNull("root", root);
            this.root = root;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool MoveNext()
        {
            if (current == null)
            {
                current = root;
                return true;
            }

            if (current.Children.Count > 0)
            {
                current = (T)current.Children.Get(0);
                return !Equals(current, root) && !Equals(current, root.Parent);
            }
            
            if (Equals(current, root))
            {
                // 只有一个根节点，且根节点没有子节点的情况
                return false;
            }

            ITree nextSibling = TreeUtil.GetNextSibling(current);
            if (nextSibling != null)
            {
                current = (T)nextSibling;
                return !Equals(current, root) && !Equals(current, root.Parent);
            }

            while (!Equals(current, root) && current.Parent != null)
            {
                current = (T)current.Parent;
                nextSibling = TreeUtil.GetNextSibling(current);
                if (nextSibling != null && !Equals(current, root))
                {
                    current = (T)nextSibling;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Reset()
        {
            current = default(T);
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
        T IEnumerator<T>.Current
        {
            get { return current; }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
        }
    }
}
