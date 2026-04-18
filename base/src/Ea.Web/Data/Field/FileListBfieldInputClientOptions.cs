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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("08f66c03-f9d4-4678-adf7-8c287a8f3574")] //036cf608d4f97846adf78c287a8f3574
    public sealed class FileListBfieldInputClientOptions : AbstractFileBfieldInputClientOptions
    {
        private UploadFileCollection currents;

        /// <summary>
        /// 数量上限
        /// </summary>
        public int CountUpperLimit
        {
            get;
            set;
        } = Int32.MaxValue;

        /// <summary>
        /// 
        /// </summary>
        public UploadFileCollection Currents
        {
            get { return currents ??= new UploadFileCollection(); }
        }

        /// <summary>
        /// 外观风格
        /// </summary>
        public FileListAppearanceStyle AppearanceStyle
        {
            get;
            set;
        }
    }
}
