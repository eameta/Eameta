using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(UploadFile))]
    public sealed class UploadFileCollection: IEnumerable<UploadFile>, IXmlEnumerable
    {
        private readonly List<UploadFile> list = new List<UploadFile>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((UploadFile) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uploadFile"></param>
        public void Add(UploadFile uploadFile)
        {
            ArgumentValidation.CheckNull("uploadFile", uploadFile);
            list.Add(uploadFile);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        public void AddRange(IEnumerable<UploadFile> enumerable)
        {
            ArgumentValidation.CheckNull("enumerable", enumerable);
            list.AddRange(enumerable);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<UploadFile> IEnumerable<UploadFile>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}
