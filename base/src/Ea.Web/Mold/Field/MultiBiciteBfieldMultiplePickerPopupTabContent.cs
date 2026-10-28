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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Json;
using Ea.Operational;
using Ea.Web.Mold.Entitic;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable]
    [GuidAttribute("c2f09303-3195-4392-bb3e-a41b769de887")] //0393f0c295319243bb3ea41b769de887
    public sealed class MultiBiciteBfieldMultiplePickerPopupTabContent : Control, IEntityControl, INamingContainer
    {
        private Bentity bentity;
        private QueryOperation operation;

        /// <summary>
        /// 
        /// </summary>
        public MultiBiciteBfieldMultiplePickerPopupTabContent()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryOperation"></param>
        public MultiBiciteBfieldMultiplePickerPopupTabContent(QueryOperation queryOperation)
            : this()
        {
            EntityName = queryOperation.EntityName;
            bentity = queryOperation.Bentity;
            operation = queryOperation;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Bentity))]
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
        /// 操作（不指定则为默认操作）
        /// </summary>
        public Comb OperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private QueryOperation Operation
        {
            get => operation ??= GetOperation();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private QueryOperation GetOperation()
        {
            if (!OperationId.IsEmpty)
            {
                return Service<IOperationService>().Get<QueryOperation>(OperationId);
            }
            return BentityOperation.GetDefault<QueryOperation>(RunningContext, EntityName);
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

            // 查询条件
            QueryConditions queryConditions = new QueryConditions(Bentity.EntityName);
            current.Set(queryConditions);
            current.Set(new PagingInfo(20).ToWritable());

            ProdromalCollect(current);

            ExpressionResource queryExpressionResource = Bentity.ExpressionResource;
            queryExpressionResource.Queriables.Set(Bentity.SourcePrefix);

            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(queryExpressionResource, false)
                .Add(queryConditions.BuildCondition(), true);
            if (Bentity.Entity.Tree != null)
            {
                criteria.AddOrder(Order.Asc(Bentity.Entity.Tree.TreecodeFieldName));
            }
            Operation.ProcessCriteria(RunningContext, Ea.Authorization.Principal.Current, criteria, false);

            current.Set(Operation.GetRuntimeReadAccess(RunningContext));

            PagingInfo pagingInfo = current.Get<WritablePagingInfo>().Value;
            current.SetMulti(Inquiry.List(criteria, ref pagingInfo));
            current.Set(pagingInfo.ToWritable());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            object[] specs = Bentity.ToSpecs();
            current.Add<BentityRuntimeAccess>()
                .Add<WritablePagingInfo>()
                .Add<QueryConditions>(specs)
                .AddMulti<Edata>(specs);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            MultiplePickerOptions pickerOptions = DataContext.Get<MultiplePickerOptions>();
            MultiBiciteBfieldMultiplePickerPopupResponderExtension mbbmppre = (MultiBiciteBfieldMultiplePickerPopupResponderExtension)ResponderExtension;

            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("window.").Append(pickerOptions.ClientSelector).Append(" = new Ea.Data.MultiBiciteBfieldSelector(")
                .String(pickerOptions.Picker)
                .CommaString(pickerOptions.Arg)
                .Append(");");
            Script.RegisterBeforeJs(jsBuilder.ToString());
        }
    }
}
