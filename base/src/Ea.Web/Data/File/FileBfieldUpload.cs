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

using Ea.Data.FileStoring;
using Ea.Data.Island;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(PARAM_BFIELD, typeof(Comb), true)]
    [QueryString(PARAM_HOST, typeof(Comb), true)]
    [GuidAttribute("0e096d03-7257-4933-bd19-cc2975bcc1b9")] //036d090e57723349bd19cc2975bcc1b9
    sealed class FileBfieldUpload : FileUpload
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_BFIELD = "bfield";

        /// <summary>
        /// 主表
        /// </summary>
        public const string PARAM_HOST = "hostid";

        /// <summary>
        /// 
        /// </summary>
        private Bfield FileBfield
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private DataKey HostKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            FileBfield = Service<IBentityService>().GetBfield<Bfield>(QueryString.Get<Comb>(PARAM_BFIELD));
            HostKey = new DataKey(FileBfield.Parent.Entity.Sn, QueryString.Get<Comb>(PARAM_HOST));
            await base.ProcessRequestAsync();
        }

        /// <summary>
        /// 获取字段允许的单文件大小上限（图片/视频走各自开关）
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        protected override long GetMaxFileSize(string fileName)
        {
            if (FileBfield is IFileBfield fileBfield)
            {
                return fileBfield.GetSupportFileMaxSize(RunningContext, fileName);
            }
            return base.GetMaxFileSize(fileName);
        }

        /// <summary>
        /// 当前上传绑定的字段标识
        /// </summary>
        /// <returns></returns>
        protected override string GetChunkBfieldId()
        {
            return FileBfield == null ? null : FileBfield.Id.ToString();
        }

        /// <summary>
        /// 当前上传绑定的主数据标识
        /// </summary>
        /// <returns></returns>
        protected override string GetChunkHostId()
        {
            return QueryString.Get<Comb>(PARAM_HOST).ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uploadFile"></param>
        protected override async Task OnUploadFileProcessed(UploadFile uploadFile)
        {
            BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(RunningContext);
            Edata data = bentitySpec.Bentity.CreateNew(RunningContext, Comb.NewComb());
            uploadFile.SetAttachment(RunningContext, data);
            data[bentitySpec.BfieldBfield.EntityFieldName] = FileBfield.Id;
            data.SetDataKey(bentitySpec.HostBfield.EntityBicite, HostKey);

            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, false))
            {
                dataIslandBatcher.Create(data.DataKey, data.ToKeyValuePairs());
                dataIslandBatcher.Commit();
            }
            await RunningContext.SaveDataIslandAsync();

            uploadFile.AttachmentId = data.Id;
        }
    }
}
