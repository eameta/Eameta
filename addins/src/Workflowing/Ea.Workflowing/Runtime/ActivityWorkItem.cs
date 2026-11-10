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
using Ea.Data.Primitive;
using Ea.Workflowing.Persistent;
using Ea.Xml;
using ICSharpCode.SharpZipLib;
using Microsoft.CodeAnalysis;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Ea.Workflowing.Runtime
{
    /// <summary>
    /// 活动工作项基类
    /// </summary>
    public abstract class ActivityWorkItem
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        internal virtual void Load(WorkflowWorkItemBentitySpec bentitySpec, Edata data)
        {
            Id = data.Id;
            UserKey = data.GetDataKey(bentitySpec.UserBfield.EntityBicite);
            UserName = data.GetString(bentitySpec.UserNameBfield.EntityFieldName);
            Note = data.GetString(bentitySpec.NoteBfield.EntityFieldName);
            CreatingAt = data.GetDateTime(bentitySpec.CreatingAtBfield.EntityFieldName);
            StartingAt = data.GetDateTime(bentitySpec.StartingAtBfield.EntityFieldName);
            IsActive = data.GetBoolean(bentitySpec.IsActiveBfield.EntityFieldName);
            IsInvalid = data.GetBoolean(bentitySpec.IsInvalidBfield.EntityFieldName);
            InvalidDetail = data.GetString(bentitySpec.InvalidDetailBfield.EntityFieldName);
            IsCompleted = data.GetBoolean(bentitySpec.IsCompletedBfield.EntityFieldName);
            CompletedAt = data.GetDateTime(bentitySpec.CompletedAtBfield.EntityFieldName);

            InstanceData = data;
        }

        /// <summary>
        /// 
        /// </summary>
        public Edata InstanceData
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 工作项类型
        /// </summary>
        public abstract ActivityWorkItemType Type
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey UserKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string UserName
        {
            get;
            set;
        }

        /// <summary>
        /// 意见
        /// </summary>
        public string Note
        {
            get;
            set;
        }

        /// <summary>
        /// 备注（备注是系统自动填写的内容）
        /// </summary>
        public string Comment
        {
            get;
            set;
        }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatingAt
        {
            get;
            set;
        } = DateTimeType.Default.MinValue;

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartingAt
        {
            get;
            set;
        } = DateTimeType.Default.MaxValue;

        /// <summary>
        /// 是否已激活
        /// </summary>
        public bool IsActive
        {
            get;
            set;
        }

        /// <summary>
        /// 是否无效（或签的提前结束项）
        /// </summary>
        public bool IsInvalid
        {
            get;
            set;
        }

        /// <summary>
        /// 失效说明
        /// </summary>
        public string InvalidDetail
        {
            get;
            set;
        }

        /// <summary>
        /// 是否已办理（审批的办理还有结果：同意或拒绝）
        /// </summary>
        public bool IsCompleted
        {
            get;
            set;
        }

        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime CompletedAt
        {
            get;
            set;
        } = DateTimeType.Default.MaxValue;

        /// <summary>
        /// 是否结束
        /// </summary>
        /// <returns></returns>
        public virtual bool IsEnd()
        {
            return IsCompleted || IsInvalid;
        }

        /// <summary>
        /// 设置为无效
        /// </summary>
        /// <param name="message">失效说明</param>
        public void Invalid(string message)
        {
            IsInvalid = true;
            InvalidDetail = message;
            CompletedAt = DateTimeUtil.Now();
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ActivityInstance ActivityInstance
        {
            get => Container?.ActivityInstance;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AbstractActivityWorkItemCollection Container
        {
            get;
            internal set;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public virtual void FillTo(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);

            if (InstanceData != null)
            {
                data.SetValues(InstanceData);
            }

            WorkflowWorkItemBentitySpec bentitySpec = BentitySpec.Get<WorkflowWorkItemBentitySpec>(runningContext);

            data[bentitySpec.WorkflowIdBfield.EntityFieldName] = ActivityInstance.WorkflowInstance.WorkflowId;
            data[bentitySpec.WorkflowInstanceBfield.EntitySicite.LocalIdFieldName] = ActivityInstance.WorkflowInstance.Id;

            data[bentitySpec.ActivityIdBfield.EntityFieldName] = ActivityInstance.ActivityId;
            data[bentitySpec.ActivityNameBfield.EntityFieldName] = ActivityInstance.Activity.DisplayName.Get(runningContext);
            data[bentitySpec.ActivityInstanceBfield.EntitySicite.LocalIdFieldName] = ActivityInstance.Id;

            data[bentitySpec.TypeBfield.EntityFieldName] = Type;

            data.SetDataKey(bentitySpec.UserBfield.EntityBicite, UserKey);
            data[bentitySpec.UserNameBfield.EntityFieldName] = UserName;

            data[bentitySpec.CreatingAtBfield.EntityFieldName] = CreatingAt;
            data[bentitySpec.StartingAtBfield.EntityFieldName] = StartingAt;
            data[bentitySpec.IsActiveBfield.EntityFieldName] = IsActive;
            data[bentitySpec.IsInvalidBfield.EntityFieldName] = IsInvalid;
            data[bentitySpec.InvalidDetailBfield.EntityFieldName] = InvalidDetail;
            data[bentitySpec.IsCompletedBfield.EntityFieldName] = IsCompleted;
            data[bentitySpec.CompletedAtBfield.EntityFieldName] = CompletedAt;
            if (DateTimeType.Default.IsActual(StartingAt) && DateTimeType.Default.IsActual(CompletedAt))
            {
                data[bentitySpec.TimeconsumingBfield.EntityFieldName] = Convert.ToInt32(Math.Round((CompletedAt - StartingAt).TotalSeconds));
            }
            data[bentitySpec.NoteBfield.EntityFieldName] = Note;

            data[bentitySpec.OrdinalBfield.EntityFieldName] = Container.IndexOf(this);
        }
    }
}
