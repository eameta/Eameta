using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 树的深度优先遍历枚举器
    /// </summary>
    public sealed class TreeValueDepthFirstEnumerator<T>: IEnumerator<T>
    {
        private readonly Tree<T> root;
        private Tree<T> current;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        public TreeValueDepthFirstEnumerator(Tree<T> root)
        {
            ArgumentValidation.CheckNull(nameof(root), root);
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
                current = current.Children[0];
                return !Equals(current, root) && !Equals(current, root.Parent);
            }
            
            if (Equals(current, root))
            {
                // 只有一个根节点，且根节点没有子节点的情况
                return false;
            }

            Tree<T> nextSibling = (Tree<T>)TreeUtil.GetNextSibling(current);
            if (nextSibling != null)
            {
                current = nextSibling;
                return !Equals(current, root) && !Equals(current, root.Parent);
            }

            while (!Equals(current, root) && current.Parent != null)
            {
                current = current.Parent;
                nextSibling = (Tree<T>)TreeUtil.GetNextSibling(current);
                if (nextSibling != null && !Equals(current, root))
                {
                    current = nextSibling;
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
            current = null;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Current
        {
            get { return current.Value; }
        }

        T IEnumerator<T>.Current
        {
            get { return current.Value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
        }
    }
}
