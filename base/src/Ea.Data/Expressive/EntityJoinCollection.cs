using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(EntityJoin), false)]
    public sealed class EntityJoinCollection: IEnumerable<EntityJoin>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly Dictionary<string, EntityJoin> dictionary = new Dictionary<string, EntityJoin>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal EntityJoinCollection(EntityJoins owner)
        {
            Owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EntityJoins Owner
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => dictionary.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((EntityJoin)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityJoin"></param>
        public void Add(EntityJoin entityJoin)
        {
            entityJoin.Parent = Owner;
            dictionary.Add(entityJoin.JoinPrefix, entityJoin);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public bool Contains(string joinPrefix)
        {
            ArgumentValidation.CheckNull(nameof(joinPrefix), joinPrefix);
            return dictionary.ContainsKey(joinPrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public EntityJoin Get(string joinPrefix)
        {
            ArgumentValidation.CheckNull(nameof(joinPrefix), joinPrefix);
            return dictionary[joinPrefix];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public bool Remove(string joinPrefix)
        {
            ArgumentValidation.CheckNull(nameof(joinPrefix), joinPrefix);
            return dictionary.Remove(joinPrefix);
        }

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<EntityJoin> IEnumerable<EntityJoin>.GetEnumerator()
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

        #endregion

        #region ISecondaryMetaModelEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            Remove(index);
        }

        #endregion
    }
}
