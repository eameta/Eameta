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
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.FileStoring
{
    /// <summary>
    /// 文件区
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a57e7703-ae7f-4941-8048-cc73adabf40e")] //03777ea57fae41498048cc73adabf40e
    public class FileDisk : PrimaryMetaModel, IMetaModelDisplayName
    {
        internal const string META_PATH_ROOT = "File" + MetaUtil.PATH_SEPARATOR + "Disk";

        /// <summary>
        /// 默认区（键值为0，且IsDefault为真）
        /// </summary>
        public static readonly FileDisk Default;

        /// <summary>
        /// 
        /// </summary>
        static FileDisk()
        {
            Default = new FileDisk(true);
        }

        private MetaMultilingualText displayName;
        private int key;

        /// <summary>
        /// 
        /// </summary>
        public FileDisk()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isDefault"></param>
        private FileDisk(bool isDefault)
        {
            IsDefault = isDefault;
            displayName = new MetaMultilingualText(delegate (IRunningContext runningContext, CultureInfo culture) { return Resources.ResourceManager.GetString(nameof(Resources.TypeRes_Ea_FileStoring_FileDisk_Default), culture); });
        }

        /// <summary>
        /// 
        /// </summary>
        public int Key
        {
            get => key;
            set
            {
                if (IsDefault)
                {
                    return;
                }
                key = value;
                ClearMetaPath();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaMultilingualText DisplayName
        {
            get { return displayName ?? (displayName = new MetaMultilingualText(this)); }
        }

        /// <summary>
        /// 是否是默认区
        /// </summary>
        public bool IsDefault
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取客制化信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public FileDiskCustom GetCustom(IRunningContext runningContext)
        {
            FileDiskCustom custom;
            if (runningContext.Service<ICustomService>().TryGet(runningContext, Plain.Serialize(Key), out custom))
            {
                return custom;
            }
            return new LocalFileDiskCustom();
        }

        #region 模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(Key));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return DisplayName.Get(runningContext) ?? base.InnerGetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetting(IRunningContext runningContext)
        {
            if (IsDefault)
            {
                throw new NotSupportedException();
            }
        }

        #endregion
    }
}
