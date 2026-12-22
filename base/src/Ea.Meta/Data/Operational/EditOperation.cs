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

using Ea.Acting;
using Ea.Authorization;
using Ea.Data.Expressive;
using Ea.Data.FileStoring;
using Ea.Data.Island;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 编辑类操作（包括增改）
    /// </summary>
    public abstract class EditOperation: MutateOperation
    {
        EditOperationPrefilling prefilling;
        EditOperationPostfilling postfilling;
        JoinBentityRoot writeableBfields;

        /// <summary>
        /// 
        /// </summary>
        protected EditOperation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        protected EditOperation(Bentity bentity) : base(bentity)
        {
        }

        /// <summary>
        /// 前置装填（编辑前装填）
        /// </summary>
        public EditOperationPrefilling Prefilling
        {
            get { return prefilling ??= new() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                prefilling = value;
            }
        }

        /// <summary>
        /// 后置装填（保存前装填）
        /// </summary>
        public EditOperationPostfilling Postfilling
        {
            get { return postfilling ??= new() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                postfilling = value;
            }
        }

        #region 可写字段

        /// <summary>
        /// 可写字段
        /// </summary>
        public JoinBentityRoot Writables
        {
            get { return writeableBfields ??= new JoinBentityRoot() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                writeableBfields = value;
            }
        }

        /// <summary>
        /// 可写实体字段
        /// </summary>
        [XmlIgnore]
        public JoinFieldBits WritableFields
        {
            get;
            private set;
        }

        /// <summary>
        /// 从来源数据岛筛选到目标数据岛中
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceIsland"></param>
        /// <param name="targetIslandBatcher"></param>
        public void FilterTo(IRunningContext runningContext, IDataIsland sourceIsland, DataIslandBatcher targetIslandBatcher)
        {
            // 剔除当前用户无写权限的字段（静默忽略，其余字段正常写入）
            ExcludeUnwritableBfields(runningContext);

            bool hasFileHost = false;
            foreach (JoinEntityFieldBits joinEntityFieldBits in WritableFields)
            {
                FilterToImpl(joinEntityFieldBits, sourceIsland, targetIslandBatcher);
                if (joinEntityFieldBits.Entity.ContainsTag(FileHostEntityTag.NAME))
                {
                    hasFileHost = true;
                }
            }

            // 处理附件，暂不筛选，把全部附件都放入，因为用于筛选的字段可能并没有
            if (hasFileHost)
            {
                BentityFileBentitySpec bentityFileBentitySpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
                sourceIsland.Recurse(bentityFileBentitySpec.Bentity.Entity.Sn,
                    delegate (DataIslandData attachment)
                    {
                        DataKey dataKey = attachment.DataKey;
                        if (attachment.DataStatus == DataStatus.Deleting)
                        {
                            targetIslandBatcher.Delete(dataKey, attachment.GetKeyValues());
                        }
                        else if (attachment.DataStatus == DataStatus.New)
                        {
                            targetIslandBatcher.Create(dataKey);
                        }
                        targetIslandBatcher.Modify(dataKey, attachment);
                    });
            }
        }

        /// <summary>
        /// 剔除当前用户无写权限的字段（静默忽略，不阻止其余字段写入）
        /// </summary>
        /// <param name="runningContext"></param>
        private void ExcludeUnwritableBfields(IRunningContext runningContext)
        {
            if (RightUsage == BfieldRightUsage.Query)
            {
                return;
            }

            IBentityService bentityService = runningContext.Service<IBentityService>();
            foreach (JoinEntityFieldBits joinEntityFieldBits in WritableFields)
            {
                Bentity bentity;
                if (!bentityService.TryGet(joinEntityFieldBits.Entity.Name, out bentity) || bentity == null || bentity.Fields == null)
                {
                    continue;
                }

                foreach (Bfield bfield in bentity.Fields)
                {
                    if (bfield.CheckPurview(runningContext, RightUsage) || bfield.EntityFields == null)
                    {
                        continue;
                    }

                    foreach (EntityField entityField in bfield.EntityFields)
                    {
                        joinEntityFieldBits.Bits.Set(entityField, false);
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinEntityFieldBits"></param>
        /// <param name="sourceIsland"></param>
        /// <param name="targetIslandBatcher"></param>
        private void FilterToImpl(JoinEntityFieldBits joinEntityFieldBits, IDataIsland sourceIsland, DataIslandBatcher targetIslandBatcher)
        {
            bool hasFile = joinEntityFieldBits.Entity.ContainsTag(FileHostEntityTag.NAME);

            sourceIsland.Recurse(joinEntityFieldBits.Entity.Sn,
                delegate (DataIslandData sourceData)
                {
                    DataKey dataKey = sourceData.DataKey;
                    if (sourceData.DataStatus == DataStatus.Deleting)
                    {
                        targetIslandBatcher.Delete(dataKey, sourceData.GetKeyValues());
                        return;
                    }
                    else if (sourceData.DataStatus == DataStatus.New)
                    {
                        targetIslandBatcher.Create(dataKey);
                    }

                    KeyValueFilterCollection<string, object> filtered = new KeyValueFilterCollection<string, object>(sourceData, keyValuePair => joinEntityFieldBits.Bits.IsAnyTrue(keyValuePair.Key));
                    targetIslandBatcher.Modify(dataKey, filtered);
                });
        }

        #endregion

        /// <summary>
        /// 获取运行时表单及字段写入访问性
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public BentityRuntimeAccess GetRuntimeWriteAccess(IRunningContext runningContext)
        {
            BentityRuntimeAccess bentityRuntimeAccess = new BentityRuntimeAccess(Readables, Writables, runningContext, RightUsage);
            return bentityRuntimeAccess;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            Writables.Initialize(runningContext);
            RecursiveExcludeUninputable(runningContext, Writables);

            WritableFields = new JoinFieldBits(Bentity.Entity);
            Writables.AssignTo(runningContext, WritableFields);

            Prefilling.EnsureInitialized(runningContext);
            Postfilling.EnsureInitialized(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinBentity"></param>
        private void RecursiveExcludeUninputable(IRunningContext runningContext, JoinBentity joinBentity)
        {
            HashSet<string> excludedFields = new HashSet<string>(joinBentity.Fields.Excludes?? new string[0]);
            foreach(Bfield bfield in joinBentity.Bentity.Fields)
            {
                if (!bfield.GetIsInputable(runningContext))
                {
                    // 不可输入的字段，没有必要出现在排除字段中
                    excludedFields.Add(bfield.Name);
                }
            }
            joinBentity.Fields.Excludes = excludedFields.ToArray<string>();

            foreach(JoinBentity child in joinBentity.Joins)
            {
                RecursiveExcludeUninputable(runningContext, child);
            }
        }

        #region 模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            if (targetModel is Bfield targetBfield)
            {
                if (Writables.IsDependsOn(targetBfield))
                {
                    return (MaxDependentLevel(level, MetaModelDependentLevel.Breakable), this);
                }
            }

            (MetaModelDependentLevel level2, IMetaModel model2) = (MetaModelDependentLevel.None, this);
            if (!Prefilling.IsEmpty)
            {
                (level2, model2) = ((ISecondaryMetaModel)Prefilling).ParseDependant(runningContext, targetModel);
                if (level2 == MetaModelDependentLevel.Strong)
                {
                    return (level2, model2);
                }
            }

            (MetaModelDependentLevel level3, IMetaModel model3) = (MetaModelDependentLevel.None, this);
            if (!Postfilling.IsEmpty)
            {
                (level3, model3) = ((ISecondaryMetaModel)Postfilling).ParseDependant(runningContext, targetModel);
                if (level3 == MetaModelDependentLevel.Strong)
                {
                    return (level3, model3);
                }
            }

            return Max((level, model), (level2, model2), (level3, model3));
        }

        #endregion
    }
}
