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
using System.Globalization;
using System.Text;
using Ea.Json;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ControlAnatomyPool: IEnumerable<ControlAnatomy>
    {
        private readonly Dictionary<Type, ControlAnatomy> dictionary = new Dictionary<Type, ControlAnatomy>();
        private readonly Dictionary<Comb, ControlAnatomy> idDictionary = new Dictionary<Comb, ControlAnatomy>();

        // 所有可能成为子控件且对上级控件没有特殊要求的控件
        private readonly List<ControlAnatomy> normalChildren = new List<ControlAnatomy>();
        // 所有可能成为子控件的控件（排除页面型控件）
        private readonly List<ControlAnatomy> children = new List<ControlAnatomy>();
        // 所有容器型控件，且对下级控件没有特殊要求（并排除页面型控件）
        private readonly List<ControlAnatomy> normalParents = new List<ControlAnatomy>();
        // 自定义控件根控件类型
        private readonly List<ControlAnatomy> snippetRoots = new List<ControlAnatomy>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal ControlAnatomyPool(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            XmlClassPool xmlClassPool = XmlClass.GetPool(kernel);
            foreach (Type type in kernel.Extension.SimpleClass(AddinTypes.Web, typeof(Control)).Types)
            {
                XmlClass xmlClass;
                if (!xmlClassPool.TryGet(type, out xmlClass))
                {
                    continue;
                }

                ControlAnatomy ca = new ControlAnatomy(kernel, xmlClass);
                dictionary.Add(ca.Type, ca);
                idDictionary.Add(xmlClass.Id, ca);

                if (ca.IsPageControl)
                {
                    continue;
                }

                snippetRoots.Add(ca);

                if (ca.HasChild && !ca.HasSpecialChild && (!ca.HasChildrenProperty || ca.DefaultChildrenPropertyAnatomy != null))
                {
                    normalParents.Add(ca);
                }

                children.Add(ca);
                if (!ca.HasSpecialParent)
                {
                    normalChildren.Add(ca);
                }
            }

            normalParents.Sort(new Comparer(kernel).Compare);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public ControlAnatomy Get(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return dictionary[type];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ControlAnatomy Get(Comb id)
        {
            return idDictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="ca"></param>
        /// <returns></returns>
        public bool TryGet(Type type, out ControlAnatomy ca)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return dictionary.TryGetValue(type, out ca);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<ControlAnatomy> GetChildren()
        {
            return children.AsReadOnly();
        }

        /// <summary>
        /// 获取指定控件匹配的所有父控件类型
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="controlType"></param>
        /// <returns></returns>
        public IList<ControlAnatomy> GetParents(Kernel kernel, Type controlType)
        {
            ArgumentValidation.CheckNull(nameof(controlType), controlType);
            ControlAnatomy controlAnatomy = Get(controlType);

            List<ControlAnatomy> cas;

            if (controlAnatomy.HasSpecialParent)
            {
                cas = GetAllMatched(controlAnatomy.ParentTypes);
                cas.Sort(new Comparer(kernel).Compare);
            }
            else
            {
                cas = normalParents;
            }
            return cas.AsReadOnly();
        }

        /// <summary>
        /// 获取与指定父类型匹配的所有子控件类型
        /// </summary>
        /// <param name="kernal"></param>
        /// <param name="parentType"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public List<ControlAnatomy> GetChildren(Kernel kernal, Type parentType, string propertyName)
        {
            ControlAnatomy parentControlAnatomy = Get(parentType);

            if (!parentControlAnatomy.HasChild)
            {
                return new List<ControlAnatomy>();
            }

            List<ControlAnatomy> cas = GetAllMatched(parentControlAnatomy.HasChildrenProperty
                                                                      ? parentControlAnatomy.GetChildrenProperty(propertyName).ChildTypes
                                                                      : parentControlAnatomy.ChildTypes);
            cas.Sort(new Comparer(kernal).Compare);
            return cas;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="childTypes"></param>
        /// <returns></returns>
        private List<ControlAnatomy> GetAllMatched(IEnumerable<ControlTypeDescription> childTypes)
        {
            if(childTypes == null)
            {
                return new List<ControlAnatomy>(normalChildren);
            }

            List<ControlAnatomy> results = new List<ControlAnatomy>();
            foreach(ControlTypeDescription childType in childTypes)
            {
                childType.AppendAll(this, results);
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<ControlAnatomy> GetSnippetRoots()
        {
            return snippetRoots.AsReadOnly();
        }

        #region 组装JSON格式的控件异常信息

        /// <summary>
        /// 组装JSON格式的控件异常信息
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="exceptionManager"></param>
        /// <returns></returns>
        public JsonObject BuildErrors(Kernel kernel, ControlExceptionManager exceptionManager)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(exceptionManager), exceptionManager);

            JsonObject errorsJson = new JsonObject();
            foreach (string clientId in exceptionManager.ClientIds)
            {
                IList<ControlExceptionWrapper> exceptions = exceptionManager.GetExceptions(clientId);
                if (exceptions.Count == 0)
                {
                    continue;
                }

                JsonArray exceptionsJson = new JsonArray();
                foreach (ControlExceptionWrapper controlException in exceptions)
                {
                    exceptionsJson.Add(new JsonObject()
                                          .AddValue("brief", controlException.Exception.Message)
                                          .AddValue("stack", EaException.MessageAndStack(controlException.Exception)));
                }
                errorsJson.Add(clientId, BuildControlProfile(kernel, exceptions[0]).Add("exceptions", exceptionsJson));
            }
            return errorsJson;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="controlExceptionWrapper"></param>
        /// <returns></returns>
        private JsonObject BuildControlProfile(Kernel kernel, ControlExceptionWrapper controlExceptionWrapper)
        {
            JsonObject jsonDictionary = new JsonObject();
            jsonDictionary.AddValue("type", controlExceptionWrapper.Control.GetType().FullName);
            if (controlExceptionWrapper.Control.IsDesignable)
            {
                jsonDictionary.AddValue("designId", controlExceptionWrapper.Control.DesignId)
                    .AddValue("typeId", Get(controlExceptionWrapper.Control.GetType()).Id);
            }
            else
            {
                jsonDictionary.AddValueIfNotNullOrEmpty("typeDisplayName", kernel.Resource.GetString(controlExceptionWrapper.Control.GetType()));
            }

            return jsonDictionary;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<ControlAnatomy> IEnumerable<ControlAnatomy>.GetEnumerator()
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
        /// <returns></returns>
        public string Inspect()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine().AppendLine("=== 下级控件没有特殊要求的容器控件（排除页面型控件） ===");
            foreach(ControlAnatomy ca in normalParents)
            {
                builder.Append(ca.Type.FullName);
                builder.AppendLine();
            }

            return builder.ToString();
        }

        #region 私有类 - 控件排序比较器

        /// <summary>
        /// 
        /// </summary>
        private sealed class Comparer
        {
            private readonly Kernel kernel;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            public Comparer(Kernel kernel)
            {
                this.kernel = kernel;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="ca1"></param>
            /// <param name="ca2"></param>
            /// <returns></returns>
            public int Compare(ControlAnatomy ca1, ControlAnatomy ca2)
            {
                int result = string.Compare(ca1.GetDisplayName(kernel), ca2.GetDisplayName(kernel), false, CultureInfo.CurrentUICulture);
                return result != 0 ? result : string.Compare(ca1.Type.FullName, ca2.Type.FullName, false, CultureInfo.InvariantCulture);
            }
        }

        #endregion
    }
}
