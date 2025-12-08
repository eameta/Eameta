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
