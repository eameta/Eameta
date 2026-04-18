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
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerableIgnoreDynamicAttribute(typeof(XmlEnumerableIgnoreDynamicPredict))]
    [XmlEnumerable(typeof(ModuleRight), false)]
    public class ModuleRightCollection: IEnumerable<ModuleRight>, IXmlEnumerable
    {
        private readonly RoleRight owner;
        private readonly Dictionary<Comb, ModuleRight> dictionary = new Dictionary<Comb, ModuleRight>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal ModuleRightCollection(RoleRight owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        internal RoleRight Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleRight"></param>
        public void Add(ModuleRight moduleRight)
        {
            ArgumentValidation.CheckNull("moduleRight", moduleRight);
            AddImpl(moduleRight);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleRight"></param>
        private void AddImpl(ModuleRight moduleRight)
        {
            dictionary.Add(moduleRight.ModuleId, moduleRight);
            moduleRight.Container = this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public ModuleRight Get(Comb moduleId)
        {
            return dictionary[moduleId];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <param name="moduleRight"></param>
        /// <returns></returns>
        public bool TryGet(Comb moduleId, out ModuleRight moduleRight)
        {
            return dictionary.TryGetValue(moduleId, out moduleRight);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public bool Contains(Comb moduleId)
        {
            return dictionary.ContainsKey(moduleId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<ModuleRight> IEnumerable<ModuleRight>.GetEnumerator()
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((ModuleRight) item);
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
                return !((ModuleRight)itemValue).Value;
            }
        }
    }
}
