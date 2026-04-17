using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HttpFile
    {
        private readonly IFormFile file;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="file"></param>
        internal HttpFile(IFormFile file)
        {
            this.file = file;
        }

        /// <summary>
        /// 
        /// </summary>
        public long ContentLength
        {
            get { return file.Length; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ContentType
        {
            get { return file.ContentType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string FileName
        {
            get { return file.FileName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Stream InputStream
        {
            get { return file.OpenReadStream(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        public void SaveAs(string fileName)
        {
            using(FileStream fileStream = File.OpenWrite(fileName))
            {
                file.CopyTo(fileStream);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        public async Task SaveAsAsync(string fileName)
        {
            using FileStream fileStream = File.OpenWrite(fileName);
            await file.CopyToAsync(fileStream);
        }
    }
}
