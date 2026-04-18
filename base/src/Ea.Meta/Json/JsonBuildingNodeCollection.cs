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
using System.Collections.Generic;
using Ea.Data;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(JsonBuildingNode), true)]
    public sealed class JsonBuildingNodeCollection : IEnumerable<JsonBuildingNode>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly JsonBuildingNode owner;
        private readonly List<JsonBuildingNode> list = new List<JsonBuildingNode>();
        private readonly Dictionary<Comb, JsonBuildingNode> dictionary = new Dictionary<Comb, JsonBuildingNode>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal JsonBuildingNodeCollection(JsonBuildingNode owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public JsonBuildingNode Get(Comb id)
        {
            return dictionary[id];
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
        /// <param name="buildingNode"></param>
        public void Add(JsonBuildingNode buildingNode)
        {
            ArgumentValidation.CheckNull(nameof(buildingNode), buildingNode);
            buildingNode.Parent = owner;
            dictionary.Add(buildingNode.Id, buildingNode);
            list.Add(buildingNode);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="buildingNode"></param>
        void IXmlEnumerable.Add(object buildingNode)
        {
            Add((JsonBuildingNode) buildingNode);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(Comb id)
        {
            JsonBuildingNode buildingNode;
            if (dictionary.TryGetValue(id, out buildingNode))
            {
                dictionary.Remove(id);
                list.Remove(buildingNode);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<JsonBuildingNode> IEnumerable<JsonBuildingNode>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #region ISecondaryMetaModelEnumerable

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

        #endregion

        #region IReorderable 接口成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        bool IReorderable.Move(int start, int count, int target)
        {
            return CUtil.Move(list, start, count, target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalPositions"></param>
        void IReorderable.Reorder(int[] originalPositions)
        {
            CUtil.Reorder(list, originalPositions);
        }

        #endregion
    }
}
