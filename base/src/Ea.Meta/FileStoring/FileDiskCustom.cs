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

using Ea.Customization;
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
    /// 文件区客制化基类
    /// </summary>
    public abstract class FileDiskCustom: Custom
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PATH = "File" + MetaUtil.PATH_SEPARATOR + "Disk";

        private int key;
        private string relativePath;

        /// <summary>
        /// 
        /// </summary>
        public int Key
        {
            get => key;
            set
            {
                key = value;
                relativePath = Plain.Serialize(key);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string RelativePath
        {
            get { return relativePath; }
        }

        /// <summary>
        /// 是否隐藏扩展名（即保存为磁盘文件时是否隐藏真实的扩展名）
        /// </summary>
        public virtual bool IsHideExtension
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IFileStorage GetStorage(IRunningContext runningContext)
        {
            return GetStorageImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract IFileStorage GetStorageImpl(IRunningContext runningContext);
    }
}
