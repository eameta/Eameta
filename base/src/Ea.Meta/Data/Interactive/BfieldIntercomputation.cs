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

using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 字段交互计算基类
    /// </summary>
    [GuidAttribute("6522a303-b8f0-42f7-8a94-63b31046ed9a")] //03a32265f0b8f7428a9463b31046ed9a
    public abstract class BfieldIntercomputation : AbstractIntercomputation
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = @"Data\Intercomputation\Bfield";
        /// <summary>
        /// 
        /// </summary>
        public const string DIR_SOURCE = "Source";

        private AbstractNativeBfield bfield;

        /// <summary>
        /// 
        /// </summary>
        protected BfieldIntercomputation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        protected BfieldIntercomputation(AbstractNativeBfield bfield) : base(bfield.Parent)
        {
            this.bfield = bfield;
            BfieldName = bfield.Name;
        }

        /// <summary>
        /// 字段名
        /// </summary>
        public string BfieldName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AbstractNativeBfield Bfield
        {
            get { return bfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override IEnumerable<EntityField> AffectedFields
        {
            get => Bfield.EntityFields;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, EntityName, BfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        /// <param name="source"></param>
        protected abstract void FillBySource(IRunningContext runningContext, Edata target, Edata source);

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            bfield = Bentity.Fields.Get<AbstractNativeBfield>(BfieldName);
            DependentFields.EnsureRoot().AddRange(bfield.EntityFields);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="updatedFields"></param>
        /// <param name="fillingSettings"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, Edata current, EntityFieldBits updatedFields, FillingSettings fillingSettings)
        {
            BfieldIntercomputationItem item = MatchItem(runningContext, current);
            if (item == null)
            {
                return;
            }

            // 检查当前数据是否符合筛选条件，不符合时清空
            item.InternalCorrect(runningContext, current, updatedFields);
            if (updatedFields != null)
            {
                updatedFields.Or(current.GetUpdatedFields());
            }

            // 自动加载
            if (item.Bfield.IsEmpty(current)
              && (updatedFields == null || DependentFields.EnsureRoot().Bits.IsAnyTrue(updatedFields.GetFieldNames())))
            {
                // 当且仅当数据为空时才启用自动加载
                if (Autoload(runningContext, item, current, updatedFields, fillingSettings))
                {
                    // 合并修改
                    if (updatedFields != null)
                    {
                        updatedFields.Or(current.GetUpdatedFields());
                    }
                    // 正式装填时确保自动加载结果写入数据岛；无岛时自动创建，避免后续保存取不到
                    if (fillingSettings.FillingIsland)
                    {
                        runningContext.EnsureDataIsland().Set(current.DataKey, current.Diff());
                    }
                    // 自动加载时已经处理了补充数据装填，所以直接跳过即可
                    return;
                }
            }

            // 处理装填
            if (item.InternalFilling(runningContext, current, updatedFields, fillingSettings))
            {
                if (updatedFields != null)
                {
                    updatedFields.Or(current.GetUpdatedFields());
                }
            }
        }

        #region 自动加载数据

        /// <summary>
        /// 自动加载数据(根据条件，是否为...)
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="item"></param>
        /// <param name="host"></param>
        /// <param name="updatedFields"></param>
        /// <param name="fillingSettings"></param>
        private bool Autoload(IRunningContext runningContext, BfieldIntercomputationItem item, Edata host, EntityFieldBits updatedFields, FillingSettings fillingSettings)
        {
            if (!item.IsAutoloading)
            {
                return false;
            }

            // 尝试自动加载数据
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(item.ExpressionResource, false)
               .Add(item.FilterCondition, true)
               .Add(item.AutoloadingCondition, true);

            criteria.ExpressionContext.VariableSources.Set(HostSourcePrefix, host);

            criteria.Distinct(true);
            List<Edata> results = criteria.SetMaxResults(2).List();

            Edata source;
            if (results.Count == 1)
            {
                source = results.First();
            }
            else
            {
                // 多条符合则不自动加载
                return false;
            }

            // 进行装填和补充装填
            // 装填
            FillBySource(runningContext, host, source);

            // 补充装填
            item.InternalFilling(runningContext, host, updatedFields, fillingSettings);

            return true;
        }

        #endregion

        /// <summary>
        /// 获取第一个匹配的交互计算项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        protected abstract BfieldIntercomputationItem MatchItem(IRunningContext runningContext, Edata current);

        /// <summary>
        /// 获取第一个匹配的交互计算项，没有则返回空
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        public BfieldIntercomputationItem NullSafeGetMatchItem(IRunningContext runningContext, Edata current)
        {
            return MatchItem(runningContext, current);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static string BuildMetaPath(Bfield bfield)
        {
            return MetaUtil.Combine(META_PATH, bfield.Parent.EntityName, bfield.Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaPath"></param>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        public static void ParseMetaPath(string metaPath, out string entityName, out string bfieldName)
        {
            string[] segments = MetaUtil.LastSplit(metaPath, 2);
            entityName = segments[0];
            bfieldName = segments[1];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static BfieldIntercomputation CreateByBfield(IRunningContext runningContext, Bfield bfield)
        {
            Type productType;
            if (!GetFactoryByBfield(runningContext.Kernel).TryInheritedFind(bfield.GetType(), out productType))
            {
                throw new NotSupportedException(string.Format("Cannot find BfieldIntercomputation by Bfield type \"{0}\".", bfield.GetType().FullName));
            }
            BfieldIntercomputation bfieldIntercomputation = runningContext.Kernel.CreateInstance<BfieldIntercomputation>(productType);
            bfieldIntercomputation.EntityName = bfield.Parent.EntityName;
            bfieldIntercomputation.BfieldName = bfield.Name;
            bfieldIntercomputation.Initialize(runningContext);
            return bfieldIntercomputation;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ProductFactory GetFactoryByBfield(Kernel kernel)
        {
            return ProductFactory.GetCached<BfieldIntercomputation>(kernel);
        }
    }
}
