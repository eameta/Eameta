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
using System.IO;
using System.Runtime.InteropServices;
using Ea.Concurrent;
using Ea.UI;
using Ea.Xml;

namespace Ea.Meta
{
    /// <summary>
    /// 存储为元数据的文件，采用延迟加载方式
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("91d77403-077e-44e9-9092-ab7f0b705578")] //0374d7917e07e9449092ab7f0b705578
    public sealed class MetaFile : PrimaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = "File";

        /// <summary>
        /// 每段上限大小30K（当字符串长度 ≥ 42,488 个字符（大约 42K+ 字符）时，会被分配到大对象堆（LOH））。
        /// 限制为30K是因为转成base64字符串时会膨胀
        /// </summary>
        public const int MAX_SEGMENT_SIZE = 30 * 1024;
        /// <summary>
        /// 文件上限大小为5.859375M
        /// </summary>
        public const int MAX_SIZE = MAX_SEGMENT_SIZE * 200;

        private string cacheFileName;

        /// <summary>
        /// 文件名（不含扩展名）
        /// </summary>
        public string FileName
        {
            get;
            set;
        }

        /// <summary>
        /// 扩展名（扩展名包含句点）
        /// </summary>
        public string Extension
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetFileNameWithExtension()
        {
            return String.Format("{0}{1}", FileName, Extension);
        }

        /// <summary>
        /// 文件大小
        /// </summary>
        public int Length
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get;
            set;
        }

        /// <summary>
        /// 宽度
        /// </summary>
        public int Width
        {
            get;
            set;
        }

        /// <summary>
        /// 高度
        /// </summary>
        public int Height
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Id);
        }

        /// <summary>
        /// 
        /// </summary>
        private string CacheFileName
        {
            get { return cacheFileName ??= string.Concat(Plain.Serialize(Id), "#", Hash, Extension); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public byte[] GetBytes(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            MetaFileCache cache = runningContext.Service<IMetaFileService>().Cache;
            byte[] bytes;
            if (cache.TryGet(CacheFileName, out bytes))
            {
                return bytes;
            }

            bytes = LoadBytes(runningContext);
            cache.Save(CacheFileName, bytes);
            return bytes;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public (byte[], bool) GetBytes(IRunningContext runningContext, int width, int height)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (width < 0)
            {
                width = 0;
            }
            if (height < 0)
            {
                height = 0;
            }

            if (width == 0 && height == 0)
            {
                return (GetBytes(runningContext), false);
            }

            string filePath = runningContext.Kernel.ThumbDir.EnsureGetThumb(Hash, Extension, width, height, () => GetBytes(runningContext));
            byte[] thumbBytes = File.ReadAllBytes(filePath);
            return (thumbBytes, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        private byte[] GetScaled(IRunningContext runningContext, int width, int height)
        {
            byte[] original = LoadBytes(runningContext);
            return ImageUtil.Scale(original, width, height);
        }

        #region 加载读取内容

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private byte[] LoadBytes(IRunningContext runningContext)
        {
            // 获取内容的元数据来源
            MetaStoreType contentStoreType = MetaStoreType.None;
            if ((MetaModelSource & MetaModelSource.Implement) > 0)
            {
                if (MetaUtil.GetStorage(runningContext.Kernel, MetaStoreType.Implement).Contains(runningContext, MetaPath, MetaSearchDepth.Children, true))
                {
                    contentStoreType = MetaStoreType.Implement;
                }
            }
            if (contentStoreType == MetaStoreType.None)
            {
                if ((MetaModelSource & MetaModelSource.Special) > 0)
                {
                    if (MetaUtil.GetStorage(runningContext.Kernel, MetaStoreType.Special).Contains(runningContext, MetaPath, MetaSearchDepth.Children, true))
                    {
                        contentStoreType = MetaStoreType.Special;
                    }
                }

                if (contentStoreType == MetaStoreType.None)
                {
                    if ((MetaModelSource & MetaModelSource.Basic) > 0)
                    {
                        if (MetaUtil.GetStorage(runningContext.Kernel, MetaStoreType.Basic).Contains(runningContext, MetaPath, MetaSearchDepth.Children, true))
                        {
                            contentStoreType = MetaStoreType.Basic;
                        }
                    }
                }
            }

            byte[] bytes = new byte[Length];
            int index = 0;
            foreach (MetaItem metaItem in MetaUtil.GetChildren(runningContext, contentStoreType, MetaPath))
            {
                byte[] segmentBytes = Convert.FromBase64String(metaItem.Content);
                Array.Copy(segmentBytes, 0, bytes, index, segmentBytes.Length);
                index += segmentBytes.Length;
            }

            return bytes;
        }

        #endregion
    }
}