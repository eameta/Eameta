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
