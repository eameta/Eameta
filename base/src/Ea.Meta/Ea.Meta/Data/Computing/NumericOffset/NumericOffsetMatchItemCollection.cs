using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(NumericOffsetMatchItem), true)]
    public sealed class NumericOffsetMatchItemCollection : IEnumerable<NumericOffsetMatchItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly NumericOffsetComputing owner;
        private readonly Dictionary<Comb, NumericOffsetMatchItem> idDictionary;
        private Expression targetCondition;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal NumericOffsetMatchItemCollection(NumericOffsetComputing owner)
        {
            this.owner = owner;
            idDictionary = new Dictionary<Comb, NumericOffsetMatchItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((NumericOffsetMatchItem) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(NumericOffsetMatchItem item)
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
        public NumericOffsetMatchItem Get(Comb id)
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
            foreach(NumericOffsetMatchItem item in this)
            {
                condition = Expression.And(item.CreateTargetCondition(), condition);
            }
            return (targetCondition = condition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<NumericOffsetMatchItem> IEnumerable<NumericOffsetMatchItem>.GetEnumerator()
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
