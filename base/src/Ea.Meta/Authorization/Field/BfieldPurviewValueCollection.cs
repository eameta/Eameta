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

using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerableIgnoreDynamicAttribute(typeof(XmlEnumerableIgnoreDynamicPredict))]
    [XmlEnumerable(typeof(BfieldPurviewValue), false)]
    public sealed class BfieldPurviewValueCollection : IEnumerable<BfieldPurviewValue>, IXmlEnumerable
    {
        private readonly BentityPurviewValue owner;
        private readonly Dictionary<string, BfieldPurviewValue> dictionary = new Dictionary<string, BfieldPurviewValue>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal BfieldPurviewValueCollection(BentityPurviewValue owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityPurviewValue Owner
        {
            get { return owner; }
        }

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
        /// <param name="value"></param>
        public void Add(BfieldPurviewValue value)
        {
            ArgumentValidation.CheckNull("value", value);
            AddImpl(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private void AddImpl(BfieldPurviewValue value)
        {
            dictionary.Add(value.Name, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            AddImpl((BfieldPurviewValue)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet(string fieldName, out BfieldPurviewValue value)
        {
            ArgumentValidation.CheckNull("fieldName", fieldName);
            return dictionary.TryGetValue(fieldName, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsAnyTrue()
        {
            foreach(BfieldPurviewValue value in this)
            {
                if (value.IsAnyTrue())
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
        public bool IsAllTrue()
        {
            foreach (BfieldPurviewValue value in this)
            {
                if (!value.IsAllTrue())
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
        public IEnumerator<BfieldPurviewValue> GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class XmlEnumerableIgnoreDynamicPredict : IXmlEnumerableIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="xmlClass"></param>
            /// <param name="xmlProperty"></param>
            /// <param name="propertyInstance"></param>
            /// <param name="itemValue"></param>
            /// <returns></returns>
            bool IXmlEnumerableIgnoreDynamicPredict.Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty, object propertyInstance, object itemValue)
            {
                return ((BfieldPurviewValue)itemValue).Types == 0;
            }
        }
    }
}
