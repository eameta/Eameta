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
using System.Xml;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class WebResourcePropertyCollection: IEnumerable<WebResourceProperty>
    {
        private readonly Dictionary<string, WebResourceProperty> nameMap = new Dictionary<string, WebResourceProperty>();
        private readonly Dictionary<string, WebResourceProperty> pathMap = new Dictionary<string, WebResourceProperty>();

        /// <summary>
        /// 
        /// </summary>
        public WebResourcePropertyCollection()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootNode"></param>
        internal WebResourcePropertyCollection(XmlNode rootNode)
        {
            if (rootNode == null)
            {
                return;
            }

            XmlNodeList childNodes = rootNode.SelectNodes("Resource");
            if (childNodes == null)
            {
                return;
            }

            foreach (XmlNode childNode in childNodes)
            {
                WebResourceProperty resource = new WebResourceProperty(childNode);
                nameMap.Add(resource.Name.ToLower(), resource);
                pathMap.Add(resource.Path.ToLower(), resource);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => nameMap.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(WebResourceProperty item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            nameMap.Add(item.Name.ToLower(), item);
            pathMap.Add(item.Path.ToLower(), item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="items"></param>
        public void AddRange(IEnumerable<WebResourceProperty> items)
        {
            ArgumentValidation.CheckNull(nameof(items), items);
            foreach (WebResourceProperty item in items)
            {
                Add(item);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public WebResourceProperty Get(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return nameMap[name.ToLower()];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        public bool TryGet(string name, out WebResourceProperty webResource)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return nameMap.TryGetValue(name.ToLower(), out webResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public bool ContainsPath(string path)
        {
            ArgumentValidation.CheckNull(nameof(path), path);
            return pathMap.ContainsKey(path.ToLower());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<WebResourceProperty> IEnumerable<WebResourceProperty>.GetEnumerator()
        {
            return nameMap.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return nameMap.Values.GetEnumerator();
        }
    }
}
