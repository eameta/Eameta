using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class TreeCollection<T>: ITreeCollection
    {
        private readonly Tree<T> owner;
        private readonly List<Tree<T>> list = new List<Tree<T>>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal TreeCollection(Tree<T> owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tree"></param>
        public void Add(Tree<T> tree)
        {
            ArgumentValidation.CheckNull("tree", tree);
            tree.Parent = owner;
            list.Add(tree);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Tree<T> this[int index]
        {
            get { return list[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ITree Get(int index)
        {
            return list[index];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tree"></param>
        /// <returns></returns>
        internal int IndexOf(Tree<T> tree)
        {
            return list.IndexOf(tree);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public List<T> GetDataList()
        {
            return list.ConvertAll<T>(tree => tree.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}
