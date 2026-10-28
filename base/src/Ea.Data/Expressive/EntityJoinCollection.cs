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
