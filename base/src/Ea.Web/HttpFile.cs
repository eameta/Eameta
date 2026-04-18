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
