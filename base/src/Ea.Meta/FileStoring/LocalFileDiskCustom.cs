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

using Ea.Data;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.FileStoring
{
    /// <summary>
    /// 本地磁盘存储
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("45577803-d99d-4d10-b435-1199c50de656")] //037857459dd9104db4351199c50de656
    public sealed class LocalFileDiskCustom: FileDiskCustom
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(LocalFileStorage.BufferSizeDefault)]
        public int BufferSize
        {
            get;
            set;
        } = LocalFileStorage.BufferSizeDefault;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IFileStorage GetStorageImpl(IRunningContext runningContext)
        {
            LocalFileStorage storage = new LocalFileStorage(runningContext.Service<IFileDiskService>().Get(Key), this);
            ((IFileStorage)storage).Initialize(runningContext);
            return storage;
        }
    }
}
