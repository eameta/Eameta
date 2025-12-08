using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Computing.Extreme
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(ExtremumMatchItem), true)]
    public sealed class ExtremumMatchItemCollection : IEnumerable<ExtremumMatchItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly ExtremumComputing owner;
        private readonly Dictionary<Comb, ExtremumMatchItem> idDictionary;
        private Expression targetCondition;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal ExtremumMatchItemCollection(ExtremumComputing owner)
        {
            this.owner = owner;
            idDictionary = new Dictionary<Comb, ExtremumMatchItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((ExtremumMatchItem) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(ExtremumMatchItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            idDictionary.Add(item.Id, item);
            item.Parent = owner;
            targetCondition = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ExtremumMatchItem Get(Comb id)
        {
            return idDictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public bool Remove(Comb id)
        {
            if (!idDictionary.Remove(id))
            {
                return false;
            }

            targetCondition = null;
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Expression CreateTargetCondition()
        {
            if (targetCondition != null)
            {
                return targetCondition;
            }

            Expression condition = null;
            foreach(ExtremumMatchItem item in this)
            {
                condition = Expression.And(item.CreateTargetCondition(), condition);
            }
            return (targetCondition = condition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<ExtremumMatchItem> IEnumerable<ExtremumMatchItem>.GetEnumerator()
        {
            return idDictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return idDictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            Remove(Plain.DeserializeComb(index));
        }
    }
}
