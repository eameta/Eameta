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
    [GuidAttribute("d5f59303-248f-4f21-b2d0-9763b02f4dc0")] //0393f5d58f24214fb2d09763b02f4dc0
    public sealed class MultiSiciteBfieldMultiplePickerPopupTabContent : Control, INamingContainer
    {
        private readonly Bentity bentity;

        /// <summary>
        /// 
        /// </summary>
        private MultiSiciteBfieldMultiplePickerPopupTabContent()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryOperation"></param>
        public MultiSiciteBfieldMultiplePickerPopupTabContent(QueryOperation queryOperation)
            : this()
        {
            bentity = queryOperation.Bentity;
            QueryOperation = queryOperation;
        }

        /// <summary>
        /// 
        /// </summary>
        private QueryOperation QueryOperation
        {
            get; set;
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
            QueryConditions queryConditions = new QueryConditions(bentity.EntityName);
            current.Set(queryConditions);
            current.Set(new PagingInfo(20).ToWritable());

            ProdromalCollect(current);

            ExpressionResource queryExpressionResource = bentity.ExpressionResource;
            queryExpressionResource.Queriables.Set(bentity.SourcePrefix);

            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(queryExpressionResource, false)
                .Add(queryConditions.BuildCondition(), true);
            if (bentity.Entity.Tree != null)
            {
                criteria.AddOrder(Order.Asc(bentity.Entity.Tree.TreecodeFieldName));
            }

            current.Set(QueryOperation.GetRuntimeReadAccess(RunningContext));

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
            object[] specs = bentity.ToSpecs();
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
            MultiSiciteBfieldMultiplePickerPopupResponderExtension mbbmppre = (MultiSiciteBfieldMultiplePickerPopupResponderExtension)ResponderExtension;

            JsonArray valuesJson = new JsonArray();
            int dataCount = DataContext.CountMulti();
            for (int i = 0; i < dataCount; i++)
            {
                Edata data = DataContext.Get<Edata>(i);
                Edata childData = mbbmppre.Bfield.ChildBentity.CreateNew(RunningContext, Comb.Empty);
                childData.SetDataKey(mbbmppre.Bfield.SiciteBfield.EntitySicite, data.DataKey);
                valuesJson.Add(childData.ToKeyValueJson(Kernel).AddValue("$", data.GetToken(Kernel)));
            }

            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("window.").Append(pickerOptions.ClientSelector).Append(" = new Ea.Data.MultiSiciteBfieldSelector(")
                .String(pickerOptions.Picker)
                .CommaString(pickerOptions.Arg)
                .CommaString(pickerOptions.CheckBoxName)
                .CommaString(mbbmppre.Bfield.SiciteBfield.EntitySicite.LocalIdFieldName)
                .Comma(valuesJson)
                .Append(");");
            Script.RegisterBeforeJs(jsBuilder.ToString());
        }
    }
}
