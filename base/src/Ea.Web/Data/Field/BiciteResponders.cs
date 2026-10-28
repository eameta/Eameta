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
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Xml;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 引用多表响应者对应关系
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("5e339403-a00f-4f22-b7d2-dccb51070d29")] //0394335e0fa0224fb7d2dccb51070d29
    public sealed class BiciteResponders: SecondaryMetaModel
    {
        private BiciteResponderCollection items;

        /// <summary>
        /// 
        /// </summary>
        public BiciteResponders()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="propertyName"></param>
        internal BiciteResponders(IMetaModel parent, string propertyName)
        {
            PropertyName = propertyName;
            SetParentMetaModel(parent);
        }

        /// <summary>
        /// 
        /// </summary>
        public BiciteResponderCollection Items
        {
            get => items ??= new BiciteResponderCollection();
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string PropertyName
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="responderKey"></param>
        /// <returns></returns>
        public bool TryGetResponder(IRunningContext runningContext, string entityName, out ResponderKey responderKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);

            if (Items.TryGet(entityName, out BiciteResponder biciteReponder))
            {
                if (!biciteReponder.ResponderKey.IsEmpty)
                {
                    responderKey = biciteReponder.ResponderKey;
                    if (!responderKey.IsEmpty)
                    {
                        return true;
                    }
                }
            }

            // 获取默认响应者
            return TryGetDefaultResponder(runningContext, entityName, out responderKey);
        }

        /// <summary>
        /// 获取默认响应者
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="responderKey"></param>
        /// <returns></returns>
        public static bool TryGetDefaultResponder(IRunningContext runningContext, string entityName, out ResponderKey responderKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);

            // 获取默认响应者
            List<Responder> candidates = new List<Responder>();
            foreach (ResponderMold mold in ResponderMold.GetManager(runningContext.Kernel).EdataLocalizers)
            {
                if (!typeof(IEntityResponderExtension).IsAssignableFrom(mold.ExtensionType))
                {
                    continue;
                }

                foreach (Responder responder in mold.GetResponders(runningContext))
                {
                    IEntityResponderExtension extension = (IEntityResponderExtension)responder.GetExtension(runningContext);
                    if (extension.EntityName == entityName)
                    {
                        candidates.Add(responder);
                        if (extension is DetailResponderExtension detailResponderExtension)
                        {
                            if (detailResponderExtension.QueryOperation.IsDefault(runningContext))
                            {
                                // 最佳匹配
                                responderKey = responder.Key;
                                return true;
                            }
                        }
                    }
                }
            }

            if (candidates.Count > 0)
            {
                responderKey = candidates.First().Key;
            }
            else
            {
                responderKey = default;
            }

            return !responderKey.IsEmpty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(PropertyName);
        }
    }
}
