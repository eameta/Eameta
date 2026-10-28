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

using System.Collections;
using System.Collections.Generic;
using Ea.Meta;
using Ea.Security;
using Ea.Xml;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (UrlRewritingItem))]
    public sealed class UrlRewritingItemCollection : IEnumerable<UrlRewritingItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly List<UrlRewritingItem> list = new List<UrlRewritingItem>();
        private readonly Dictionary<ResponderKey, UrlRewritingItem> dictionary = new Dictionary<ResponderKey, UrlRewritingItem>();
        private readonly Dictionary<string, UrlRewritingItem> regexMap = new Dictionary<string, UrlRewritingItem>();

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
        void IXmlEnumerable.Add(object item)
        {
            Add((UrlRewritingItem) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(UrlRewritingItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            regexMap.Add(item.Regex, item);
            dictionary.Add(item.ResponderKey, item);
            list.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public UrlRewritingItem Get(ResponderKey key)
        {
            return dictionary[key];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="responderKey"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(ResponderKey responderKey, out UrlRewritingItem item)
        {
            return dictionary.TryGetValue(responderKey, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Remove(ResponderKey key)
        {
            return dictionary.Remove(key);
        }

        /// <summary>
        /// 排序并计算Hash值
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal string SortAndHash(Kernel kernel)
        {
            list.Sort((item1, item2) => string.CompareOrdinal(item1.Regex, item2.Regex));
            Hasher hasher = new Hasher(HashType.Md5);
            foreach(UrlRewritingItem item in this)
            {
                hasher.Write(XmlUtil.Serialize(kernel, item));
            }
            hasher.End();
            return hasher.GetHash(BinaryFormatType.ZBase32);
        }

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<UrlRewritingItem> IEnumerable<UrlRewritingItem>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        #endregion

        #region ISecondaryMetaModelEnumerable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(ResponderKey.Parse(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            Remove(ResponderKey.Parse(index));
        }

        #endregion
    }
}