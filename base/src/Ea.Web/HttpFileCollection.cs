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
