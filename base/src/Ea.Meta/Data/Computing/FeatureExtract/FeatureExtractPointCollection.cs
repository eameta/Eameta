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
using System.Text;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Computing.FeatureExtract
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(FeatureExtractPoint), true)]
    public sealed class FeatureExtractPointCollection : IEnumerable<FeatureExtractPoint>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly FeatureExtractComputing owner;
        private readonly Dictionary<Comb, FeatureExtractPoint> idDictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal FeatureExtractPointCollection(FeatureExtractComputing owner)
        {
            this.owner = owner;
            idDictionary = new Dictionary<Comb, FeatureExtractPoint>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="point"></param>
        public void Add(object point)
        {
            Add((FeatureExtractPoint)point);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="point"></param>
        public void Add(FeatureExtractPoint point)
        {
            ArgumentValidation.CheckNull(nameof(point), point);
            idDictionary.Add(point.Id, point);
            point.SetParentMetaModel(owner);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public FeatureExtractPoint Get(Comb id)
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
        IEnumerator<FeatureExtractPoint> IEnumerable<FeatureExtractPoint>.GetEnumerator()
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
