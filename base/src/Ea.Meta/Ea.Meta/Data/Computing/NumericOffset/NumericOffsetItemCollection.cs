using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(NumericOffsetItem), true)]
    public sealed class NumericOffsetItemCollection : IEnumerable<NumericOffsetItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly NumericOffsetComputing owner;
        private readonly Dictionary<Comb, NumericOffsetItem> idDictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal NumericOffsetItemCollection(NumericOffsetComputing owner)
        {
            this.owner = owner;
            idDictionary = new Dictionary<Comb, NumericOffsetItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((NumericOffsetItem)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(NumericOffsetItem item)
        {
            ArgumentValidation.CheckNull("item", item);
            idDictionary.Add(item.Id, item);
            item.Parent = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public NumericOffsetItem Get(Comb id)
        {
            return idDictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public bool Remove(Comb id)
        {
            return idDictionary.Remove(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<NumericOffsetItem> IEnumerable<NumericOffsetItem>.GetEnumerator()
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
