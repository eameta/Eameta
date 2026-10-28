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
using Ea.Data;
using Ea.Security;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    [CommandInfection(typeof(IMetaFileService))]
    public sealed class MetaFileSetCommand: AbstractCommand
    {
        private readonly MetaFile metaFile;
        private readonly string storageFilePath;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaFile"></param>
        /// <param name="storageFilePath"></param>
        public MetaFileSetCommand(MetaFile metaFile, string storageFilePath)
        {
            this.metaFile = metaFile;
            this.storageFilePath = storageFilePath;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            FileInfo fileInfo = new FileInfo(storageFilePath);
            if (fileInfo.Length > MetaFile.MAX_SIZE)
            {
                throw new MetaFileException($"文件大小超过最大限制：{MetaFile.MAX_SIZE.ToFileSizeIec()}");
            }

            MetaItem fileMetaItem = metaFile.CreateCurrentMetaItem(Kernel);

            // 先保存内容
            if (storageFilePath != null)
            {
                // 先删除旧内容
                foreach (MetaItem metaItem in MetaUtil.GetAll(RunningContext, fileMetaItem.StoreType, metaFile.MetaPath, MetaSearchDepth.Children, true, null, true))
                {
                    Execute(MetaUtil.CreateDeleteCommand(RunningContext, metaItem));
                }

                using (FileStream stream = File.OpenRead(storageFilePath))
                {
                    foreach (MetaItem contentItem in BuildItems(fileMetaItem.StoreType, stream))
                    {
                        Execute(MetaUtil.CreateSetCommand(RunningContext, contentItem));
                    }
                }
            }

            fileMetaItem.Content = XmlUtil.Serialize(Kernel, metaFile);
            Execute(MetaUtil.CreateSetCommand(RunningContext, fileMetaItem));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        private IEnumerable<MetaItem> BuildItems(MetaStoreType storeType, Stream stream)
        {
            List<MetaItem> items = new List<MetaItem>();
            string rootPath = metaFile.MetaPath;
            byte[] buffer = new byte[MetaFile.MAX_SEGMENT_SIZE];
            int length;
            Hasher hasher = new Hasher(HashType.Sha1);

            int count = 0;
            int fileSize = 0;
            while ((length = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                MetaItem metaItem = new MetaItem(storeType, MetaUtil.Combine(rootPath, Plain.Serialize(count).PadLeft(3, '0')));
                metaItem.Content = Convert.ToBase64String(buffer, 0, length);
                items.Add(metaItem);

                count++;
                fileSize += length;
                hasher.Write(buffer, 0, length);
            }

            metaFile.Length = fileSize;
            hasher.End();
            metaFile.Hash = hasher.GetHash(BinaryFormatType.ZBase32);
            return items;
        }
    }
}
