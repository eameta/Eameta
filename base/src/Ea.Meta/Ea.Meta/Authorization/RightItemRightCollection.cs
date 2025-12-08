using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerableIgnoreDynamicAttribute(typeof(RightItemXmlEnumerableIgnoreDynamicPredict))]
    public abstract class RightItemRightCollection<T>: IEnumerable<T>, IXmlEnumerable where T: RightItemRight
    {
        private readonly Dictionary<Comb, T> dictionary = new Dictionary<Comb, T>();

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(T item)
        {
            ArgumentValidation.CheckNull("item", item);
            dictionary.Add(item.Id, item);
            OnAdded(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Set(T item)
        {
            ArgumentValidation.CheckNull("item", item);
            dictionary[item.Id] = item;
            OnAdded(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected virtual void OnAdded(T item)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationId"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out T item)
        {
            return dictionary.TryGetValue(id, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Contains(Comb id)
        {
            return dictionary.ContainsKey(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        internal bool InternalRemove(Comb id)
        {
            return dictionary.Remove(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsAnyTrue()
        {
            foreach (T item in this)
            {
                if (item.Value)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual bool IsAllTrue()
        {
            foreach (T item in this)
            {
                if (!item.Value)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((T) item);
        }
    }
}
