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
using System.IO;
using System.Text;
using Ea.Xml;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(MimeTypeMappingItem))]
    public sealed class MimeTypeMappingItemCollection: IEnumerable<MimeTypeMappingItem>, IXmlEnumerable
    {
        private readonly Dictionary<string, MimeTypeMappingItem> dictionary = new Dictionary<string, MimeTypeMappingItem>();
        private bool readOnly;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            InnerAdd((MimeTypeMappingItem) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(MimeTypeMappingItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            ArgumentValidation.CheckEmpty($"{nameof(item)}.{nameof(MimeTypeMappingItem.Extension)}", item.Extension);
            ArgumentValidation.CheckEmpty($"{nameof(item)}.{nameof(MimeTypeMappingItem.MimeType)}", item.MimeType);
            item.Extension = item.Extension.ToLowerInvariant();
            InnerAdd(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        private void InnerAdd(MimeTypeMappingItem item)
        {
            if (readOnly)
            {
                throw new CodeException("Items is readonly.");
            }
            dictionary[item.Extension] = item;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        internal void LoadMimeTypes(StringReader reader)
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string extension = line.Substring(0, line.IndexOfAny(new char[] { ' ', '\t' }));
                string mimeType = line.Substring(extension.Length).Trim();
                MimeTypeMappingItem mappingItem = new MimeTypeMappingItem();
                mappingItem.Extension = "." + extension;
                mappingItem.MimeType = mimeType;
                InnerAdd(mappingItem);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal void SetReadOnly()
        {
            readOnly = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="extension"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        internal bool InternalTryGet(string extension, out MimeTypeMappingItem item)
        {
            return dictionary.TryGetValue(extension, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<MimeTypeMappingItem> IEnumerable<MimeTypeMappingItem>.GetEnumerator()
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
    }
}
