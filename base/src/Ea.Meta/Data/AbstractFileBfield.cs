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

using Ea.FileStoring;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 文件字段
    /// </summary>
    public abstract class AbstractFileBfield: AbstractCombBfield, IFileBfield, IImageBfield
    {
        private HashSet<string> acceptSet;

        /// <summary>
        /// 文件区（键值）
        /// </summary>
        [XmlIgnoreValue(0)]
        public int FileDiskKey
        {
            get;
            set;
        }

        /// <summary>
        /// 文件区
        /// </summary>
        public FileDisk FileDisk
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        public int SizeLowerLimit
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(Int32.MaxValue)]
        public int SizeUpperLimit
        {
            get;
            set;
        } = Int32.MaxValue;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreDynamic(typeof(XmlIgnoreDynamicPredictArrayEmpty))]
        public string[] Accepts
        {
            get;
            set;
        }

        /// <summary>
        /// 外观风格
        /// </summary>
        public FileAppearanceStyle AppearanceStyle
        {
            get;
            set;
        }

        /// <summary>
        /// 图片显示宽度
        /// </summary>
        [XmlIgnoreValue(128)]
        public int ImageDisplayWidth { get; set; } = 128;

        /// <summary>
        /// 图片显示高度
        /// </summary>
        [XmlIgnoreValue(128)]
        public int ImageDisplayHeight { get; set; } = 128;

        /// <summary>
        /// 图片小图显示宽度
        /// </summary>
        [XmlIgnoreValue(32)]
        public int ImageThumbDisplayWidth { get; set; } = 32;

        /// <summary>
        /// 图片小图显示高度
        /// </summary>
        [XmlIgnoreValue(32)]
        public int ImageThumbDisplayHeight { get; set; } = 32;

        #region IFileBfield接口成员及方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public long GetSupportFileMaxSize(IRunningContext runningContext)
        {
            return ApplicationCustom.Get(runningContext).GetFileMaxSize();
        }

        /// <summary>
        /// 获取指定类型文件的上限（图片/视频走各自开关）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="kind"></param>
        /// <returns></returns>
        public long GetSupportFileMaxSize(IRunningContext runningContext, FileKind kind)
        {
            return ApplicationCustom.Get(runningContext).GetMaxSize(kind);
        }

        /// <summary>
        /// 获取指定文件的上限（按扩展名选择图片/视频/其他开关）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public long GetSupportFileMaxSize(IRunningContext runningContext, string fileName)
        {
            return ApplicationCustom.Get(runningContext).GetFileMaxSize(fileName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IEnumerable<string> GetSupportFileExtensions(IRunningContext runningContext)
        {
            return ApplicationCustom.Get(runningContext).GetFileTypes();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public bool CheckFileType(IRunningContext runningContext, string fileName)
        {
            string extension = Path.GetExtension(fileName);
            return GetSupportFileExtensions(runningContext).Contains(extension);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileSize"></param>
        /// <returns></returns>
        public bool CheckFileSize(IRunningContext runningContext, long fileSize)
        {
            return fileSize <= GetSupportFileMaxSize(runningContext);
        }

        /// <summary>
        /// 按文件扩展名选择图片/视频/其他开关后校验大小
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileName"></param>
        /// <param name="fileSize"></param>
        /// <returns></returns>
        public bool CheckFileSize(IRunningContext runningContext, string fileName, long fileSize)
        {
            return fileSize <= GetSupportFileMaxSize(runningContext, fileName);
        }

        /// <summary>
        /// 是否压缩图片
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool IsCompressImage(IRunningContext runningContext)
        {
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public int GetImageWidthLimit(IRunningContext runningContext)
        {
            return 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public int GetImageHeightLimit(IRunningContext runningContext)
        {
            return 0;
        }

        #endregion

        /// <summary>
        /// 获取可接受的文件类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public virtual ICollection<string> GetAccepts(IRunningContext runningContext)
        {
            return acceptSet ?? runningContext.Service<IBentitySpecService>().GetValid<FileIndexBentitySpec>().GetAccepts(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected override void AppendDesignPrompt(IRunningContext runningContext, List<string> segments)
        {
            base.AppendDesignPrompt(runningContext, segments);
            segments.Add(runningContext.GetString(AppearanceStyle));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void Initialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.Initialize(runningContext, configurator);
            InitializeAccepts(runningContext);

            FileDisk = FileDiskKey == 0 ? FileDisk.Default : runningContext.Service<IFileDiskService>().Get(FileDiskKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        private void InitializeAccepts(IRunningContext runningContext)
        {
            if (Accepts != null && Accepts.Length > 0)
            {
                HashSet<string> hashSet = new HashSet<string>();
                foreach(string accept in Accepts)
                {
                    if (String.IsNullOrWhiteSpace(accept))
                    {
                        continue;
                    }
                    string acceptProcessed = accept.Trim().ToLower();
                    hashSet.Add(acceptProcessed);
                }
                if (hashSet.Count > 0)
                {
                    acceptSet = hashSet;
                    return;
                }
            }

            acceptSet = null;
        }
    }
}
