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
using System.Globalization;
using Ea.Properties;

namespace Ea.Xml
{
    /// <summary>
    /// <see cref="XmlProperty"/> 集合
    /// </summary>
    public sealed class XmlPropertyCollection : IEnumerable<XmlProperty>
    {
        private readonly Dictionary<string, XmlProperty> dictionary = new Dictionary<string, XmlProperty>();
        private readonly List<XmlProperty> plains = new List<XmlProperty>();
        private readonly List<XmlProperty> elements = new List<XmlProperty>();
        private readonly List<XmlEnumerableProperty> enumerables = new List<XmlEnumerableProperty>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        /// <param name="properties"></param>
        internal XmlPropertyCollection(Kernel kernel, XmlClass xmlClass, ICollection<XmlProperty> properties)
        {
#if DEBUG
            Debug.AssertIsNotNull(properties);
#endif

            foreach (XmlProperty property in properties)
            {
                // 计算条件忽略，符合条件的属性将被忽略
                if (property.IgnorePredictType != null)
                {
                    IXmlIgnoreStaticPredict predict = kernel.CreateInstance<IXmlIgnoreStaticPredict>(property.IgnorePredictType);
                    if (predict.Predict(kernel, xmlClass, properties, property))
                    {
                        continue;
                    }
                }

                dictionary.Add(property.Name, property);
                if (property is XmlPlainProperty)
                {
                    plains.Add(property);
                }
                else if (property is XmlEnumerableProperty)
                {
                    enumerables.Add((XmlEnumerableProperty)property);
                }
                else
                {
                    elements.Add(property);
                }
            }

            if (plains.Count > 0)
            {
                plains.Sort(Compare);
            }
            if (elements.Count > 0)
            {
                elements.Sort(Compare);
            }
            if (enumerables.Count > 0)
            {
                enumerables.Sort(Compare);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xp1"></param>
        /// <param name="xp2"></param>
        /// <returns></returns>
        private static int Compare(XmlProperty xp1, XmlProperty xp2)
        {
            return string.Compare(xp1.Name, xp2.Name, false, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public XmlProperty Get(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            try
            {
                return dictionary[name];
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Xml_XmlPropertyCollection_NotFound, name), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="xmlProperty"></param>
        /// <returns></returns>
        public bool TryGet(string name, out XmlProperty xmlProperty)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return dictionary.TryGetValue(name, out xmlProperty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Contains(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return dictionary.ContainsKey(name);
        }

        /// <summary>
        /// 是否有简单属性
        /// </summary>
        public bool HasPlain
        {
            get { return plains.Count > 0; }
        }

        /// <summary>
        /// 简单属性枚举器
        /// </summary>
        /// <returns></returns>
        public IEnumerator<XmlProperty> GetPlainEnumerator()
        {
            return plains.GetEnumerator();
        }

        /// <summary>
        /// 是否有需要序列化为XmlElement的属性（包括复杂属性和声明按XmlElement序列化的简单属性）
        /// </summary>
        public bool HasElement
        {
            get { return elements.Count > 0; }
        }

        /// <summary>
        /// 需要序列化为XmlElement的属性的枚举器（包括复杂属性和声明按XmlElement序列化的简单属性）
        /// </summary>
        /// <returns></returns>
        public IEnumerator<XmlProperty> GetElementEnumerator()
        {
            return elements.GetEnumerator();
        }

        /// <summary>
        /// 是否有可枚举的属性
        /// </summary>
        public bool HasEnumerable
        {
            get { return enumerables.Count > 0; }
        }

        /// <summary>
        /// 可枚举的属性的枚举器
        /// </summary>
        /// <returns></returns>
        public IEnumerator<XmlEnumerableProperty> GetEnumerableEnumerator()
        {
            return enumerables.GetEnumerator();
        }

        #region IEnumerable<XmlProperty> 成员

        IEnumerator<XmlProperty> IEnumerable<XmlProperty>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        IEnumerator IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        #endregion
    }
}