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
    [GuidAttribute("c2f09303-3195-4392-bb3e-a41b769de887")] //0393f0c295319243bb3ea41b769de887
    public sealed class MultiBiciteBfieldMultiplePickerPopupTabContent : Control, INamingContainer
    {
        private readonly Bentity bentity;

        /// <summary>
        /// 
        /// </summary>
        private MultiBiciteBfieldMultiplePickerPopupTabContent()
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
            MultiBiciteBfieldMultiplePickerPopupResponderExtension mbbmppre = (MultiBiciteBfieldMultiplePickerPopupResponderExtension)ResponderExtension;

            JsonArray valuesJson = new JsonArray();
            int dataCount = DataContext.CountMulti();
            for (int i = 0; i < dataCount; i++)
            {
                Edata data = DataContext.Get<Edata>(i);
                Edata childData = mbbmppre.Bfield.ChildBentity.CreateNew(RunningContext, Comb.Empty);
                childData.SetDataKey(mbbmppre.Bfield.BiciteBfield.EntityBicite, data.DataKey);
                valuesJson.Add(childData.ToKeyValueJson(Kernel).Add("$", data.GetToken(Kernel)));
            }

            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("window.").Append(pickerOptions.ClientSelector).Append(" = new Ea.Data.MultiBiciteBfieldSelector(")
                .String(pickerOptions.Picker)
                .CommaString(pickerOptions.Arg)
                .CommaString(pickerOptions.CheckBoxName)
                .CommaString(mbbmppre.Bfield.BiciteBfield.EntityBicite.LocalIdFieldName)
                .CommaString(mbbmppre.Bfield.BiciteBfield.EntityBicite.LocalTargetFieldName)
                .Comma(valuesJson)
                .Append(");");
            Script.RegisterBeforeJs(jsBuilder.ToString());
        }
    }
}
