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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable]
    [GuidAttribute("efd67403-ebe5-4b5f-91c2-d4e4aeba7ae8")] //0374d6efe5eb5f4b91c2d4e4aeba7ae8
    public sealed class SelectRoleTabContent : Control, INamingContainer, IEntityControl
    {
        private Bentity bentity;

        /// <summary>
        /// 
        /// </summary>
        public SelectRoleTabContent()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        public SelectRoleTabContent(Bentity bentity)
            : this()
        {
            this.bentity = bentity;
            EntityName = bentity.EntityName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private Bentity Bentity
        {
            get => bentity ??= GetBentity(EntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            EnsureChildControls();

            current.Set(new PagingInfo(20).ToWritable());
            ProdromalCollect(current);

            PagingInfo pagingInfo = current.Get<WritablePagingInfo>().Value;
            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(Bentity.EntityName);

            // 屏蔽不可授权的系统角色
            SystemRoleBentitySpec systemRoleBentitySpec = BentitySpec.Get<SystemRoleBentitySpec>(RunningContext);
            if (Bentity.EntityName == systemRoleBentitySpec.EntityName)
            {
                // 仅显示可授权
                criteria.Add(systemRoleBentitySpec.AuthorizableBfield.CreateEqCondition(null, null, true));
            }

            BentityOperation operation = BentityOperation.NullSafeGetDefault<QueryOperation>(RunningContext, Bentity.EntityName);
            operation?.ProcessCriteria(RunningContext, Principal.Current, criteria, false);

            if (Bentity.Entity.Tree != null)
            {
                // 树形数据固定排序
                criteria.AddOrder(Order.Asc(Bentity.Entity.Tree.TreecodeField.ToExpression()));
            }
            else
            {
                Bentity.Entity.AddDefaultOrders(criteria);
            }
            current.SetMulti(Inquiry.List(criteria, ref pagingInfo));
            current.Set(pagingInfo.ToWritable());

            if (operation != null)
            {
                current.Set(operation.GetRuntimeReadAccess(RunningContext));
            }
            else
            {
                // 确保有显示权限
                current.Set(BentityRuntimeAccess.CreateAll(RunningContext, Bentity));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<WritablePagingInfo>().Add<BentityRuntimeAccess>().AddMulti<Edata>(Bentity.ToSpecs());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            bentity = GetBentity(EntityName);
        }
    }
}
