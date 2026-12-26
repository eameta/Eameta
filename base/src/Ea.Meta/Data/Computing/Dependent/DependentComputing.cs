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
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Expressive;
using Ea.Data.Filling;
using Ea.Data.Triggering;
using Ea.Expressive;
using Ea.Json;
using Ea.Properties;
using Ea.Text;
using Ea.Xml;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 依赖模型，来源被目标依赖，通过来源生成目标数据
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c1d67403-fe4e-4dcc-a976-dbdd9fb2e099")] //0374d6c14efecc4da976dbdd9fb2e099
    public sealed class DependentComputing: BentityComputing
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private DependentComputingTargetFilling filling;
        private DependentClueItemCollection clueItems;
        private List<EntityField> sourceLobFields;

        /// <summary>
        /// 目标线索字段名
        /// </summary>
        public string TargetIdCiteBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 目标线索字段
        /// </summary>
        [XmlIgnore]
        public AbstractIdCiteBfield TargetIdCiteBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DependentComputingTargetFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                filling = value;
            }
        }

        /// <summary>
        /// 补充线索字段集合
        /// </summary>
        public DependentClueItemCollection ClueItems
        {
            get { return clueItems ??= new DependentClueItemCollection(this); }
        }

        /// <summary>
        /// 依存联动不允许多目标（与 NumericOffsetComputing 一致）
        /// </summary>
        [XmlIgnore]
        public override bool EnableMultitarget { get => false; set { } }

        /// <summary>
        /// 目标条件（依存联动不使用基类目标条件，隐藏且不参与序列化）
        /// </summary>
        [XmlIgnore]
        public override Expression TargetCondition
        {
            get { return Expression.Empty; }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            ValidateSourceCondition();

            if (IsRunning || !String.IsNullOrEmpty(TargetIdCiteBfieldName))
            {
                if (TargetBentity == null)
                {
                    throw new MetaModelException(this, Resources.Ex_Ea_Data_Computing_Dependent_DependentComputing_TargetEntityRequired);
                }
                if (String.IsNullOrEmpty(TargetIdCiteBfieldName))
                {
                    throw new MetaModelException(this, Resources.Ex_Ea_Data_Computing_Dependent_DependentComputing_TargetIdCiteBfieldRequired);
                }

                Bfield bfield;
                try
                {
                    bfield = TargetBentity.Get(TargetIdCiteBfieldName);
                }
                catch (Exception ex)
                {
                    throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentComputing_TargetIdCiteBfieldInvalid, TargetEntityName, TargetIdCiteBfieldName), ex);
                }

                TargetIdCiteBfield = bfield as AbstractIdCiteBfield;
                if (TargetIdCiteBfield == null)
                {
                    throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentComputing_TargetIdCiteBfieldInvalid, TargetEntityName, TargetIdCiteBfieldName));
                }

                try
                {
                    ValidateTargetUniqueConfig();
                }
                catch (Exception ex)
                {
                    if (runningContext.Kernel.SkipMetaError)
                    {
                        Logger.Error(this, "Fail to validate target unique config.", ex);
                        HasError = true;
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            if (TargetBentity != null && Filling != null)
            {
                Filling.EnsureInitialized(runningContext);
                if (Filling.DefaultSourceFieldBits != null)
                {
                    foreach (JoinEntityFieldBits joinEntityFieldBits in Filling.DefaultSourceFieldBits)
                    {
                        // 侦听器忽略关联表：Filling 表达式可引用关联字段用于求值，但不为关联表注册监听
                        if (!joinEntityFieldBits.JoinSequence.IsEmpty)
                        {
                            continue;
                        }
                        SourceListenFields.AddRange(joinEntityFieldBits.JoinSequence, joinEntityFieldBits.Bits.GetFields());
                    }
                }
            }

            if (clueItems != null)
            {
                InitializeClueItems(runningContext);
            }

            sourceLobFields = CollectSourceLobFields();
        }

        /// <summary>
        /// 获取本模型实际需要从来源行读取的 LOB 字段集合（仅来源本表字段，按需收集并缓存）
        /// </summary>
        /// <returns></returns>
        internal IList<EntityField> GetSourceLobFields()
        {
            return sourceLobFields ??= CollectSourceLobFields();
        }

        /// <summary>
        /// 收集来源条件、线索表达式与 Filling 表达式/先决条件实际引用的来源表 LOB 字段
        /// </summary>
        /// <returns></returns>
        private List<EntityField> CollectSourceLobFields()
        {
            List<EntityField> result = new List<EntityField>();
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (SourceListenFields != null)
            {
                foreach (JoinEntityFieldBits joinEntityFieldBits in SourceListenFields)
                {
                    if (!joinEntityFieldBits.JoinSequence.IsEmpty)
                    {
                        continue;
                    }
                    foreach (EntityField field in joinEntityFieldBits.Bits.GetFields())
                    {
                        if (field.IsLob && names.Add(field.Name))
                        {
                            result.Add(field);
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 校验来源条件只能引用来源本表字段或字面量
        /// </summary>
        private void ValidateSourceCondition()
        {
            if (Expression.IsNullOrEmpty(SourceCondition))
            {
                return;
            }

            Expression.ForEach(SourceCondition, expression =>
            {
                if (expression is VariableExpression variable)
                {
                    VariableName variableName = variable.VariableName;
                    bool isSource = SourceDataItemResource != null
                        && SourceDataItemResource.IsEquals(variableName.SourcePrefix, out _);
                    if (!isSource
                        || !String.IsNullOrEmpty(variableName.JoinPrefix)
                        || SourceBentity == null
                        || !SourceBentity.Entity.Fields.Contains(variableName.FieldName))
                    {
                        throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentComputing_SourceConditionOnlySourceEntity, SourceEntityName, variableName.FullName));
                    }
                }
                else if (expression is ParameterExpression parameter)
                {
                    throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentComputing_SourceConditionUnsupported, ParameterExpression.PREFIX + parameter.Name));
                }
            });
        }

        /// <summary>
        /// 校验目标表 TargetIdCite 本地字段的唯一约束配置
        /// </summary>
        private void ValidateTargetUniqueConfig()
        {
            if (TargetIdCiteBfield == null || TargetIdCiteBfield.EntityIdCite == null)
            {
                return;
            }

            EntityIdCite idCite = TargetIdCiteBfield.EntityIdCite;
            EntityField localIdField;
            if (!TargetBentity.Entity.Fields.TryGet(idCite.LocalIdFieldName, out localIdField))
            {
                throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentComputing_TargetIdCiteBfieldInvalid, TargetEntityName, idCite.LocalIdFieldName));
            }

            string[] expectedPartners = new string[0];
            EntityBicite bicite = idCite as EntityBicite;
            if (bicite != null && !String.IsNullOrEmpty(bicite.LocalTargetFieldName))
            {
                expectedPartners = new string[] { bicite.LocalTargetFieldName };
            }

            string[] actualPartners = localIdField.UniquePartners ?? new string[0];
            if (!localIdField.Unique || !SameFieldNames(actualPartners, expectedPartners))
            {
                throw new MetaModelException(this, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentComputing_TargetUniqueRequired, TargetEntityName, localIdField.Name));
            }
        }

        /// <summary>
        /// 比较唯一成员字段名集合（忽略顺序与大小写）
        /// </summary>
        private static bool SameFieldNames(string[] actual, string[] expected)
        {
            if (actual == null)
            {
                actual = new string[0];
            }
            if (expected == null)
            {
                expected = new string[0];
            }
            if (actual.Length != expected.Length)
            {
                return false;
            }

            HashSet<string> expectedSet = new HashSet<string>(expected, StringComparer.OrdinalIgnoreCase);
            HashSet<string> actualSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string name in actual)
            {
                if (String.IsNullOrEmpty(name) || !expectedSet.Contains(name) || !actualSet.Add(name))
                {
                    return false;
                }
            }
            return actualSet.Count == expectedSet.Count;
        }

        /// <summary>
        /// 按来源表达式装填目标线索字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        /// <param name="expressionContext"></param>
        internal void FillClueTargets(IRunningContext runningContext, Edata target, ExpressionContext expressionContext)
        {
            if (clueItems == null || clueItems.Count == 0)
            {
                return;
            }

            foreach (DependentClueItem clueItem in clueItems)
            {
                clueItem.FillTarget(runningContext, target, expressionContext);
            }
        }

        /// <summary>
        /// 初始化补充线索字段
        /// </summary>
        /// <param name="runningContext"></param>
        private void InitializeClueItems(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            Dictionary<string, string> clueFieldOwners = new Dictionary<string, string>();
            foreach (DependentClueItem clueItem in kernel.SkipMetaError ? (IEnumerable<DependentClueItem>)clueItems.ToArray() : clueItems)
            {
                try
                {
                    clueItem.Initialize(runningContext);

                    List<EntityField> itemFields = new List<EntityField>();
                    foreach (EntityField field in clueItem.TargetBfield.EntityFields)
                    {
                        if (TargetIdCiteBfield != null)
                        {
                            foreach (EntityField citeField in TargetIdCiteBfield.EntityFields)
                            {
                                if (citeField.Name == field.Name)
                                {
                                    throw new MetaModelException(clueItem, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_TargetBfieldConflict, clueItem.TargetBfieldName, TargetIdCiteBfieldName));
                                }
                            }
                        }

                        string owner;
                        if (clueFieldOwners.TryGetValue(field.Name, out owner))
                        {
                            throw new MetaModelException(clueItem, Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentClueItem_TargetBfieldDuplicate, clueItem.TargetBfieldName, owner, field.Name));
                        }

                        itemFields.Add(field);
                    }

                    foreach (EntityField field in itemFields)
                    {
                        clueFieldOwners.Add(field.Name, clueItem.TargetBfieldName);
                    }

                    SourceListenFields.AddRange(clueItem.SourceListenFields);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        clueItems.Remove(clueItem.Id);
                        Logger.Error(clueItem, $"Fail to initialize {nameof(DependentClueItem)}.", ex);
                        HasError = true;
                        continue;
                    }
                    throw;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfields"></param>
        protected override void AddTargetInputBfields(IRunningContext runningContext, List<Duality<Bfield, MetaModelKey>> bfields)
        {
            base.AddTargetInputBfields(runningContext, bfields);
            if (TargetIdCiteBfield != null)
            {
                bfields.Add(new Duality<Bfield, MetaModelKey>(TargetIdCiteBfield, MetaUtil.BuildKey(this)));
            }
            if (clueItems != null)
            {
                foreach (DependentClueItem clueItem in clueItems)
                {
                    if (clueItem.TargetBfield != null)
                    {
                        bfields.Add(new Duality<Bfield, MetaModelKey>(clueItem.TargetBfield, MetaUtil.BuildKey(clueItem)));
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        protected override ICriteria CreateTargetCriteriaImpl(IRunningContext runningContext, Edata source)
        {
            ICriteria criteria = base.CreateTargetCriteriaImpl(runningContext, source);
            // 加入目标条件
            criteria.Add(TargetIdCiteBfield.CreateEqCondition(TargetSourcePrefix, null, SourceBentity.IdBfield, SourceSourcePrefix, null), true);
            // 加入补充线索字段的匹配条件
            if (clueItems != null && clueItems.Count > 0)
            {
                criteria.Add(clueItems.CreateTargetCondition(), true);
            }
            return criteria;
        }

        /// <summary>
        /// 按目标引用条件与补充线索字段条件查询全部命中的目标数据（不限制唯一结果）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        internal List<Edata> GetTargetsByCondition(IRunningContext runningContext, Edata source)
        {
            return CreateTargetCriteria(runningContext, source)
                .SetLockOptions(new LockOptions(LockType.Update, LockConflictSolution.None))
                .List();
        }

        /// <summary>
        /// 仅按目标引用条件查询该来源的全部依存目标（不包含补充线索字段条件）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        internal List<Edata> GetTargetsByCite(IRunningContext runningContext, Edata source)
        {
            ICriteria criteria = base.CreateTargetCriteriaImpl(runningContext, source);
            criteria.Add(TargetIdCiteBfield.CreateEqCondition(TargetSourcePrefix, null, SourceBentity.IdBfield, SourceSourcePrefix, null), true);
            criteria.SetLockOptions(new LockOptions(LockType.Update, LockConflictSolution.None));
            return criteria.List();
        }

        /// <summary>
        /// 从命中的目标中选择主目标（Id 最小），并清理其余重复目标
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targets"></param>
        /// <returns></returns>
        internal Edata SelectPrimaryTarget(IRunningContext runningContext, List<Edata> targets)
        {
            if (targets == null || targets.Count == 0)
            {
                return null;
            }

            Edata primary = targets[0];
            for (int i = 1; i < targets.Count; i++)
            {
                if (targets[i].Id.CompareTo(primary.Id) < 0)
                {
                    primary = targets[i];
                }
            }

            foreach (Edata target in targets)
            {
                if (target.DataKey == primary.DataKey)
                {
                    continue;
                }

                try
                {
                    EdataDeleteCommand.Execute(runningContext, target.DataKey);
                }
                catch (Exception ex)
                {
                    Logger.Error(this, $"Fail to delete duplicate dependent target (DataKey = {target.DataKey}, Primary = {primary.DataKey}).", ex);
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentComputing_DuplicateTargetDeleteFailed, primary.DataKey, target.DataKey, ex.Message), ex);
                }
            }

            return primary;
        }

        /// <summary>
        /// 清理指定来源的重复依存目标（保留主目标，删除其余目标；删除失败由 SelectPrimaryTarget 抛错反馈）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        internal void CleanupDuplicateTargets(IRunningContext runningContext, Edata source)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(source), source);
            List<Edata> targets = GetTargetsByCite(runningContext, source);
            SelectPrimaryTarget(runningContext, targets);
        }

        /// <summary>
        /// 获取需要强制版本检查的目标字段名（含目标线索字段、补充线索字段、装填写入字段及装填读取的目标字段）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal ICollection<string> GetCheckVersionFieldNames(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            List<string> fieldNames = new List<string>();
            if (TargetIdCiteBfield != null)
            {
                AddCheckVersionFieldNames(fieldNames, TargetIdCiteBfield.EntityFields);
            }
            if (clueItems != null)
            {
                foreach (DependentClueItem clueItem in clueItems)
                {
                    if (clueItem.TargetBfield != null)
                    {
                        AddCheckVersionFieldNames(fieldNames, clueItem.TargetBfield.EntityFields);
                    }
                }
            }
            if (filling != null)
            {
                // 各装填项通过自身扩展点报告目标字段；未覆写的新类型由基类保守返回全部目标字段
                List<string> fillingFieldNames = filling.GetTargetCheckVersionFieldNames(runningContext);
                if (fillingFieldNames != null)
                {
                    foreach (string fieldName in fillingFieldNames)
                    {
                        if (!fieldNames.Contains(fieldName))
                        {
                            fieldNames.Add(fieldName);
                        }
                    }
                }
                // 先决条件中读取的目标字段
                AddRootCheckVersionFieldNames(fieldNames, filling.TargetDependentFieldBits);
            }
            return fieldNames;
        }

        /// <summary>
        /// 追加字段名（去重）
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <param name="fields"></param>
        private static void AddCheckVersionFieldNames(List<string> fieldNames, IList<EntityField> fields)
        {
            if (fields == null)
            {
                return;
            }

            foreach (EntityField field in fields)
            {
                if (!fieldNames.Contains(field.Name))
                {
                    fieldNames.Add(field.Name);
                }
            }
        }

        /// <summary>
        /// 追加目标字段的实体字段名
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <param name="bfield"></param>
        private static void AddCheckVersionFieldNames(List<string> fieldNames, Bfield bfield)
        {
            if (bfield == null)
            {
                return;
            }
            AddCheckVersionFieldNames(fieldNames, bfield.EntityFields);
        }

        /// <summary>
        /// 保守追加目标表全部非标识、非长数据字段
        /// </summary>
        /// <param name="fieldNames"></param>
        private void AddAllTargetCheckVersionFieldNames(List<string> fieldNames)
        {
            if (TargetBentity == null)
            {
                return;
            }

            Entity entity = TargetBentity.Entity;
            foreach (EntityField field in entity.Fields)
            {
                if (field == entity.IdField || field.IsLob)
                {
                    continue;
                }
                if (!fieldNames.Contains(field.Name))
                {
                    fieldNames.Add(field.Name);
                }
            }
        }

        /// <summary>
        /// 追加表达式读取的目标表根字段
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <param name="runningContext"></param>
        /// <param name="expression"></param>
        private void AddTargetExpressionCheckVersionFieldNames(List<string> fieldNames, IRunningContext runningContext, Expression expression)
        {
            if (runningContext == null || Expression.IsNullOrEmpty(expression))
            {
                return;
            }

            IEntityService entityService = runningContext.Service<IEntityService>();
            JoinFieldBits fieldBits = EntityVariable.GetFieldBits(entityService.Configurator, ExpressionResource, TargetSourcePrefix, expression);
            AddRootCheckVersionFieldNames(fieldNames, fieldBits);
        }

        /// <summary>
        /// 追加关联字段位集合中根实体的字段名
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <param name="fieldBits"></param>
        private static void AddRootCheckVersionFieldNames(List<string> fieldNames, JoinFieldBits fieldBits)
        {
            if (fieldBits == null)
            {
                return;
            }

            foreach (JoinEntityFieldBits joinEntityFieldBits in fieldBits)
            {
                if (!joinEntityFieldBits.JoinSequence.IsEmpty)
                {
                    continue;
                }
                foreach (EntityField field in joinEntityFieldBits.Bits.GetFields())
                {
                    if (!fieldNames.Contains(field.Name))
                    {
                        fieldNames.Add(field.Name);
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="triggers"></param>
        protected override void AddTriggers(IRunningContext runningContext, ICollection<IDataTrigger> triggers)
        {
            Comb templateId = Id;

            // 新增
            triggers.Add(new DependentComputingTrigger(templateId.Xor(DataStatus.New), DataStatus.New, this, null));
            // 删除
            triggers.Add(new DependentComputingTrigger(templateId.Xor(DataStatus.Deleting), DataStatus.Deleting, this, null));

            // 修改
            Comb existingTemplateId = templateId.Xor(DataStatus.Existing);
            foreach (JoinEntityFieldBits joinEntityFieldBits in SourceListenFields)
            {
                // 侦听器忽略关联表，只为来源表根实体字段注册 Existing 触发器
                if (!joinEntityFieldBits.JoinSequence.IsEmpty)
                {
                    continue;
                }
                Comb id = existingTemplateId.Xor(joinEntityFieldBits.JoinSequence.ToString());
                triggers.Add(new DependentComputingTrigger(id, DataStatus.Existing, this, joinEntityFieldBits));
            }
        }
    }
}
