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
    [XmlEnumerable(typeof(BentityPurviewValue), false)]
    public sealed class BentityPurviewValueCollection : IEnumerable<BentityPurviewValue>, IXmlEnumerable
    {
        private readonly ModuleRight owner;
        private readonly Dictionary<string, BentityPurviewValue> dictionary = new Dictionary<string, BentityPurviewValue>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal BentityPurviewValueCollection(ModuleRight owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public ModuleRight Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void Add(BentityPurviewValue value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            AddImpl(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            AddImpl((BentityPurviewValue)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private void AddImpl(BentityPurviewValue value)
        {
            dictionary.Add(value.EntityName, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out BentityPurviewValue value)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return dictionary.TryGetValue(entityName, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsAnyTrue()
        {
            foreach (BentityPurviewValue value in this)
            {
                if (value.Fields.IsAnyTrue())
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
            foreach (BentityPurviewValue value in this)
            {
                if (!value.Fields.IsAllTrue())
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
        public IEnumerator<BentityPurviewValue> GetEnumerator()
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
                BentityPurviewValue bentityPurviewValue = (BentityPurviewValue)itemValue;
                if (bentityPurviewValue.Fields.Count == 0)
                {
                    return true;
                }

                foreach(BfieldPurviewValue bfieldPurviewValue in bentityPurviewValue.Fields)
                {
                    if (bfieldPurviewValue.Types > 0)
                    {
                        return false;
                    }
                }
                return true;
            }
        }
    }
}
