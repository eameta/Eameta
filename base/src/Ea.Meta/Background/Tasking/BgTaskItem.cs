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
using Ea.Data.Command;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Background.Tasking
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a51c7403-fb41-4f47-96b1-7c7b0f7bd4e1")] //03741ca541fb474f96b17c7b0f7bd4e1

    public sealed class BgTaskItem
    {
        /// <summary>
        /// 
        /// </summary>
        public BgTaskItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        internal BgTaskItem(BgTaskItemBentitySpec bentitySpec, Edata data)
        {
            Id = data.Id;
            TaskId = data.GetComb(bentitySpec.TaskBfield.EntityFieldName);
            Content = data.GetString(bentitySpec.ContentBfield.EntityFieldName);
            Start = data.GetDateTime(bentitySpec.StartBfield.EntityFieldName);
            End = data.GetDateTime(bentitySpec.EndBfield.EntityFieldName);
            Timeconsuming = data.GetInt32(bentitySpec.TimeconsumingBfield.EntityFieldName);
            IsCompleted = data.GetBoolean(bentitySpec.IsCompletedBfield.EntityFieldName);
            IsError = data.GetBoolean(bentitySpec.IsErrorBfield.EntityFieldName);
            ErrorMsg = data.GetString(bentitySpec.ErrorMsgBfield.EntityFieldName);
            Ordinal = data.GetInt32(bentitySpec.OrdinalBfield.EntityFieldName);
            Next = data.GetComb(bentitySpec.NextBfield.EntityFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb TaskId
        {
            get;set;
        }

        /// <summary>
        /// 任务内容
        /// </summary>
        public string Content
        {
            get;set;
        }

        /// <summary>
        /// 是否任务为空
        /// </summary>
        public bool IsEmpty
        {
            get => string.IsNullOrEmpty(Content);
        }

        /// <summary>
        /// 是否完成
        /// </summary>
        public bool IsCompleted
        {
            get;set;
        }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime Start
        {
            get; set;
        } = DateTimeUtil.MinValue;

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime End
        {
            get; set;
        } = DateTimeUtil.MinValue;

        /// <summary>
        /// 耗时(毫秒数)
        /// </summary>
        public int Timeconsuming
        {
            get;
            set;
        }

        /// <summary>
        /// 是否发生错误
        /// </summary>
        public bool IsError
        {
            get;set;
        }

        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrorMsg
        {
            get;set;
        }

        /// <summary>
        /// 序数字段
        /// </summary>
        public int Ordinal
        {
            get;set;
        }

        /// <summary>
        /// 下一子任务
        /// </summary>
        public Comb Next
        {
            get;set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Edata CreateEdate(IRunningContext runningContext)
        {
            BgTaskItemBentitySpec spec = BentitySpec.Get<BgTaskItemBentitySpec>(runningContext);
            Edata data = spec.Bentity.CreateNew(runningContext);
            data.SetId(Id);
            Fill(spec, data);
            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="spec"></param>
        /// <param name="data"></param>
        private void Fill(BgTaskItemBentitySpec spec, Edata data)
        {
            data[spec.TaskBfield.EntityFieldName] = TaskId;
            data[spec.ContentBfield.EntityFieldName] = Content;
            data[spec.StartBfield.EntityFieldName] = Start;
            data[spec.EndBfield.EntityFieldName] = End;
            data[spec.TimeconsumingBfield.EntityFieldName] = Timeconsuming;
            data[spec.IsCompletedBfield.EntityFieldName] = IsCompleted;
            data[spec.IsErrorBfield.EntityFieldName] = IsError;
            data[spec.ErrorMsgBfield.EntityFieldName] = ErrorMsg;
            data[spec.OrdinalBfield.EntityFieldName] = Ordinal;
            data[spec.NextBfield.EntityFieldName] = Next;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Save(IRunningContext runningContext)
        {
            BgTaskItemBentitySpec spec = BentitySpec.Get<BgTaskItemBentitySpec>(runningContext);
            Edata data = Inquiry.Get(runningContext, spec.EntityName, Id);
            Fill(spec, data);
            EdataCommand.Execute(runningContext, data);
        }
    }
}
