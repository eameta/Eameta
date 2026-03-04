using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HttpFileCollection: IEnumerable<HttpFile>
    {
        readonly IFormFileCollection formFiles;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="files"></param>
        internal HttpFileCollection(IFormFileCollection files)
        {
            formFiles = files;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public HttpFile this[int index]
        {
            get { return new HttpFile(formFiles[index]); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public HttpFile this[string name]
        {
            get { return new HttpFile(formFiles[name]); }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return formFiles.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<HttpFile> GetEnumerator()
        {
            foreach(IFormFile formFile in formFiles)
            {
                yield return new HttpFile(formFile);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
