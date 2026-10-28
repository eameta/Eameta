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
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Data.Expressive;
using Ea.Data.Field;
using Ea.Data.Spec;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.FileStoring;
using Ea.Xml;

namespace Ea.Data.FileStoring
{
    /// <summary>
    /// 表文件规格描述
    /// </summary>
    [BentityDescription(TokenBfield = nameof(NameBfieldName))]
    [XmlSerializable]
    [GuidAttribute("674b6d03-6b62-4382-8a95-562c364ce1a8")] //036d4b67626b82438a95562c364ce1a8
    public sealed class BentityFileBentitySpec : BentitySpec
    {
        /// <summary>
        /// 文件名字段（文件名不含扩展名）
        /// </summary>
        public string NameBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件名字段（文件名不含扩展名）
        /// </summary>
        [TextBfieldDescription(256)]
        public TextBfield NameBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件类型字段
        /// </summary>
        public string MimeTypeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件类型字段
        /// </summary>
        [TextBfieldDescription(128)]
        public TextBfield MimeTypeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件扩展名字段（扩展名包括句点）
        /// </summary>
        public string ExtensionBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件扩展名字段（扩展名包括句点）
        /// </summary>
        [TextBfieldDescription(64)]
        public TextBfield ExtensionBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public string GetFileNameWithExtension(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            return $"{data.GetString(NameBfield.EntityFieldName)}{data.GetString(ExtensionBfield.EntityFieldName)}";
        }

        /// <summary>
        /// 文件大小字段
        /// </summary>
        [Int64BfieldDescription(UsualFormat = IntegerFormat.FileSizeIec)]
        public string SizeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件大小字段
        /// </summary>
        public Int64Bfield SizeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件宽度字段（图片、视频等有效）
        /// </summary>
        public string WidthBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件宽度字段（图片、视频等有效）
        /// </summary>
        public Int32Bfield WidthBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件高度字段（图片、视频等有效）
        /// </summary>
        public string HeightBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件高度字段（图片、视频等有效）
        /// </summary>
        public Int32Bfield HeightBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 顺序数字段
        /// </summary>
        public string OrdinalBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 顺序数字段
        /// </summary>
        public Int32Bfield OrdinalBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件所属字段字段
        /// </summary>
        public string BfieldBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件所属字段字段
        /// </summary>
        public BfieldBfield BfieldBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 所属数据字段
        /// </summary>
        public string HostBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 所属数据字段
        /// </summary>
        [BiciteBfieldDescription(FileHostEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading)]
        public BiciteBfield HostBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件区字段
        /// </summary>
        public string DiskBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件区字段
        /// </summary>
        public FileDiskBfield DiskBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件索引主键字段
        /// </summary>
        public string IndexBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件索引字段
        /// </summary>
        [SiciteBfieldDescription(typeof(FileIndexBentitySpec), DeletingMode = CiteDeletingMode.Check)]
        public SiciteBfield IndexBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件HASH字段
        /// </summary>
        public string HashBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件HASH字段
        /// </summary>
        [TextBfieldDescription(30)]
        public TextBfield HashBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 创建时间字段
        /// </summary>
        public string CreateTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 创建时间字段
        /// </summary>
        public CreateTimeBfield CreateTimeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取图片宽度
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public int GetWidth(Edata data)
        {
            return data.GetInt32(WidthBfield.EntityFieldName);
        }

        /// <summary>
        /// 获取图片高度
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public int GetHeight(Edata data)
        {
            return data.GetInt32(HeightBfield.EntityFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public Edata Get(IRunningContext runningContext, Comb id)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);
            return Inquiry.Get(runningContext, EntityName, id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="hostKey"></param>
        /// <param name="bfieldId"></param>
        /// <returns></returns>
        public List<Edata> GetAll(IRunningContext runningContext, DataKey hostKey, Comb bfieldId)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(hostKey), hostKey);
            ArgumentValidation.CheckEmpty(nameof(bfieldId), bfieldId);

            List<Edata> results = new List<Edata>();
            JoinSequence joinSequence = JoinSegment.Negative(HostBfield.EntityBicite.Items[hostKey.EntitySn]).ToSequence();
            foreach (Edata data in new DataIslandInquiry(runningContext).GetJoinings(runningContext, hostKey, joinSequence))
            {
                if (data.GetComb(BfieldBfield.EntityFieldName) == bfieldId)
                {
                    results.Add(data);
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public static bool HasFileBfield(Bentity bentity)
        {
            return bentity.Fields.Contains<IFileBfield>();
        }
    }
}