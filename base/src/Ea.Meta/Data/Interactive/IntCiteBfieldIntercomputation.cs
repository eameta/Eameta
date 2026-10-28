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

using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 字典字段交互计算
    /// </summary>
    [Product(typeof(IntCiteBfield))]
    [XmlSerializable]
    [Guid("bde98703-a9ca-4c1c-afbe-494f181e4e8c")] //0387e9bdcaa91c4cafbe494f181e4e8c
    public sealed class IntCiteBfieldIntercomputation : BfieldIntercomputation, IBfieldIntercomputationSource
    {
        private BfieldIntercomputationItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        public IntCiteBfieldIntercomputation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public IntCiteBfieldIntercomputation(IntCiteBfield bfield) : base(bfield)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public BfieldIntercomputationItemCollection Items
        {
            get { return items ??= new BfieldIntercomputationItemCollection(this, nameof(Items)); }
        }

        /// <summary>
        /// 引用来源表（即引用的目标表）
        /// </summary>
        public Bentity SourceBentity
        {
            get { return Bfield.As<IntCiteBfield>().TargetBentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string SourceSourcePrefix
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource SourceExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 尝试获取来源数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public bool TryGetSource(IRunningContext runningContext, Edata current, out Edata source)
        {
            DataIntKey dataIntKey = current.GetDataIntKey(Bfield.As<IntCiteBfield>().EntityIntCite);
            return Inquiry.TryGet(runningContext, dataIntKey, out source);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="criteria"></param>
        public void ProcessSourceCriteria(IRunningContext runningContext, Edata current, ICriteria criteria)
        {
            EntityIntCite intCite = Bfield.As<IntCiteBfield>().EntityIntCite;
            int intId = current.GetInt32(intCite.LocalIdFieldName);
            criteria.Add(intCite.TargetEntity.IntIdField.BuildEq(SourceSourcePrefix, null, intId));
        }

        /// <summary>
        /// 
        /// </summary>
        public BfieldIntercomputation Intercomputation
        {
            get { return this; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        /// <param name="source"></param>
        protected override void FillBySource(IRunningContext runningContext, Edata target, Edata source)
        {
            target[Bfield.As<IntCiteBfield>().EntityIntCite.LocalIdFieldName] = source.IntId;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return Bfield.GetDesigningDisplayName(runningContext);
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            SourceExpressionResource = new ExpressionResource(ExpressionResource);
            DataItemResource sourceDataItemResource = DataItemResource.Create<Edata>(false, Id, DIR_SOURCE, string.Empty)
                .AddSpecs(SourceBentity.ToSpecs())
                .AddDisplayName(delegate { return Resources.TypeRes_Ea_Data_Interactive_IntCiteBfieldIntercomputation_SourceSourcePrefix; });
            SourceExpressionResource.Providers.Add(new VariableExpressionResourceProvider(sourceDataItemResource, "引用数据"));
            SourceExpressionResource.Queriables.Set(string.Empty);
            SourceSourcePrefix = sourceDataItemResource.GlobalName;

            Items.InternalInitialize(runningContext);
        }

        #endregion

        #region 执行类方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        protected override BfieldIntercomputationItem MatchItem(IRunningContext runningContext, Edata current)
        {
            return Items.InternalMatchItem(runningContext, current);
        }

        #endregion

        #region 静态帮助方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="intercomputation"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, IntCiteBfield bfield, out IntCiteBfieldIntercomputation intercomputation)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(bfield), bfield);

            BfieldIntercomputation bfieldIntercomputation;
            if (runningContext.Service<IBfieldIntercomputationService>().TryGet(bfield.Parent.EntityName, bfield.Name, out bfieldIntercomputation))
            {
                intercomputation = (IntCiteBfieldIntercomputation)bfieldIntercomputation;
                return true;
            }

            intercomputation = null;
            return false;
        }

        #endregion
    }
}
