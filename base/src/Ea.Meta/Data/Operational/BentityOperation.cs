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
using System.Globalization;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Authorization.Data;
using Ea.Collections;
using Ea.Data.Engine;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Meta;
using Ea.Operational;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 表操作基类
    /// </summary>
    [MetaModelRequires(typeof(Bentity), typeof(DataRange))]
    public abstract class BentityOperation : Operation, IJoinBentityParent, IDataRangeParent
    {
        private MultilingualText fullDisplayName;
        private EitherDataRangeCollection dataRanges;

        JoinBentityRoot readableBfields;

        /// <summary>
        /// 
        /// </summary>
        protected BentityOperation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        protected BentityOperation(Bentity bentity)
        {
            Id = Comb.NewComb();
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
        [XmlIgnore]
        public Bentity Bentity
        {
            get;
            protected set;
        }

        /// <summary>
        /// 
        /// </summary>
        Bentity IJoinBentityParent.Bentity
        {
            get { return Bentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [XmlIgnore]
        public override MultilingualText FullDisplayName
        {
            get { return fullDisplayName ??= MultilingualText.JoinDot(Bentity.DisplayName, DisplayName); }
        }

        /// <summary>
        /// 主操作标识（子操作不单独控制权限，直接使用主操作）
        /// </summary>
        public Comb ParentOperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 主操作（子操作不单独控制权限，直接使用主操作）
        /// </summary>
        [XmlIgnore]
        public BentityOperation ParentOperation
        {
            get;
            private set;
        }

        /// <summary>
        /// 主操作表关联关系
        /// </summary>
        public string ParentJoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 主操作表关联关系
        /// </summary>
        [XmlIgnore]
        public JoinSequence ParentJoinSequence
        {
            get;
            private set;
        }

        /// <summary>
        /// 筛选条件，即数据筛选条件
        /// </summary>
        public Expression Condition
        {
            get;
            set;
        }

        /// <summary>
        /// 预定义数据范围组
        /// </summary>
        public Comb PredefinedDataRangesId
        {
            get;
            set;
        }

        /// <summary>
        /// 预定义数据范围组
        /// </summary>
        [XmlIgnore]
        public PredefinedDataRanges PredefinedDataRanges
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EitherDataRangeCollection DataRanges
        {
            get { return dataRanges ??= new EitherDataRangeCollection(this); }
        }

        #region 可读字段

        /// <summary>
        /// 可读字段
        /// </summary>
        public JoinBentityRoot Readables
        {
            get { return readableBfields ??= new JoinBentityRoot() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                readableBfields = value;
            }
        }

        /// <summary>
        /// 可读实体字段
        /// </summary>
        public JoinFieldBits ReadableFields
        {
            get;
            private set;
        }

        #endregion

        /// <summary>
        /// 是否为默认操作
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool IsDefault(IRunningContext runningContext)
        {
            BentityOperationSpecification operationSpecification;
            if (runningContext.Service<IBentityOperationSpecificationService>().TryGet(EntityName, out operationSpecification))
            {
                OperationInterface operationInterface;
                if (operationSpecification.Interfaces.TryGet(GetType(), out operationInterface))
                {
                    return operationInterface.DefaultOperationId == Id;
                }
            }
            return false;
        }

        #region 模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            Bentity currentBentity = Bentity;
            if (currentBentity == null)
            {
                currentBentity = runningContext.Service<IBentityService>().Get(EntityName);
            }
            return MetaUtil.CombineDisplayNames(currentBentity.GetDesigningDisplayName(runningContext), DisplayName.Get(runningContext));
        }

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

            if (MetaUtil.IsSameKey(targetModel, Bentity))
            {
                return (MetaModelDependentLevel.Strong, this);
            }

            if (MetaUtil.IsSameKey(targetModel, Module))
            {
                if (level == MetaModelDependentLevel.None)
                {
                    (level, model) = (MetaModelDependentLevel.Breakable, this);
                }
            }

            if (targetModel is Bfield targetBfield)
            {
                if (Readables.IsDependsOn(targetBfield))
                {
                    if (level == MetaModelDependentLevel.None)
                    {
                        (level, model) = (MetaModelDependentLevel.Breakable, this);
                    }
                }
            }

            return (level, model);
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            EnsureBentity(runningContext);

            if (!PredefinedDataRangesId.IsEmpty)
            {
                PredefinedDataRanges = runningContext.Service<IPredefinedDataRangesService>().Get(PredefinedDataRangesId);
            }
            DataRanges.Initialize(runningContext);

            OnReadablesInitializing(runningContext);
            Readables.Initialize(runningContext);
            ReadableFields = new JoinFieldBits(Bentity.Entity);
            Readables.AssignTo(runningContext, ReadableFields);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void OnReadablesInitializing(IRunningContext runningContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Module GetDefaultModule(IRunningContext runningContext)
        {
            EnsureBentity(runningContext);
            return Bentity.Module;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        private void EnsureBentity(IRunningContext runningContext)
        {
            if (Bentity == null)
            {
                Bentity = runningContext.Service<IBentityService>().Get(EntityName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operationService"></param>
        protected override void PostInitializeImpl(IRunningContext runningContext, IOperationService operationService)
        {
            base.PostInitializeImpl(runningContext, operationService);

            if (!ParentOperationId.IsEmpty)
            {
                if (operationService.TryGet(ParentOperationId, out Operation parentOperation))
                {
                    // 父操作必须同一类型
                    if (parentOperation.GetType() == GetType())
                    {
                        BentityOperation parentBentityOperation = (BentityOperation)parentOperation;
                        if (string.IsNullOrEmpty(ParentJoinPrefix))
                        {
                            // 不指定关联关系，默认查找子表的主表
                            if (Bentity.IsChild)
                            {
                                ParentOperation = parentBentityOperation;
                                ParentJoinSequence = Bentity.ParentBfield.EntitySicite.CreatePositiveJoinSegment().ToSequence();
                            }
                            else
                            {
                                // 不是子表，不能用空关联关系的方式
                                Logger.Warn(this, $"Operation({Id}) isnot child table, cannot set ParentOperation with empty ParentJoinPrefix.");
                            }
                        }
                        else
                        {
                            ParentJoinSequence = JoinSequence.Parse(runningContext, EntityName, ParentJoinPrefix);
                            if (ParentJoinSequence.EndEntity.Name == parentBentityOperation.EntityName)
                            {
                                ParentOperation = parentBentityOperation;
                            }
                            else
                            {
                                Logger.Warn(this, $"Operation({Id})'s ParentJoinPrefix is invalid, cannot match ParentOperation's entity.");
                            }
                        }
                    }
                    else
                    {
                        Logger.Warn(this, $"Operation({Id})'s type({GetType().Name}) mismatch ParentOperation's type({parentOperation.GetType().Name}).");
                    }
                }
                else
                {
                    Logger.Warn(this, $"Operation({Id})'s ParentOperation({ParentOperationId}) isnot existed.");
                }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principle"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool CheckImpl(IRunningContext runningContext, Principal principle, bool silence)
        {
            if (ParentOperation != null)
            {
                return ParentOperation.CheckImpl(runningContext, principle, silence)
                    && base.CheckImpl(runningContext, principle, silence);
            }
            return base.CheckImpl(runningContext, principle, silence);
        }

        #region 处理查询接口

        /// <summary>
        /// 处理查询接口
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="criteria"></param>
        /// <param name="includeDeleteFlag">是否包含已标记删除数据</param>
        public void ProcessCriteria(IRunningContext runningContext, Principal principal, ICriteria criteria, bool includeDeleteFlag)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(principal), principal);
            ArgumentValidation.CheckNull(nameof(criteria), criteria);
            ProcessCriteriaImpl(runningContext, principal, criteria, null, includeDeleteFlag);
        }

        /// <summary>
        /// 处理查询接口
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="criteria"></param>
        /// <param name="joinSequence"></param>
        protected void ProcessCriteriaImpl(IRunningContext runningContext, Principal principal, ICriteria criteria, JoinSequence joinSequence, bool includeDeleteFlag)
        {
            if (ParentOperation != null)
            {
                JoinSequence allJoinSequence = ParentJoinSequence;
                if (joinSequence != null)
                {
                    allJoinSequence = JoinSequence.Create(joinSequence, ParentJoinSequence);
                }
                ParentOperation.ProcessCriteriaImpl(runningContext, principal, criteria, allJoinSequence, includeDeleteFlag);
                return;
            }

            Expression condition = null;

            // 有高级数据范围时，必须匹配其中之一
            if (DataRanges.Count > 0)
            {
                EitherDataRange currentDataRange = DataRanges.GetFirstMatch(runningContext, principal);
                if (currentDataRange == null)
                {
                    // 空数据范围
                    criteria.Nothing(true);
                    return;
                }
                else
                {
                    condition = currentDataRange.GetCondition();
                }
            }
            else if (PredefinedDataRanges != null)
            {
                EitherDataRange currentDataRange = PredefinedDataRanges.DataRanges.GetFirstMatch(runningContext, principal);
                if (currentDataRange == null)
                {
                    // 空数据范围
                    criteria.Nothing(true);
                    return;
                }
                else
                {
                    condition = currentDataRange.GetCondition();
                }
            }

            if (!Expression.IsNullOrEmpty(Condition))
            {
                condition = Expression.And(condition, Condition);
            }

            // 不包含标记删除数据
            if (!includeDeleteFlag && Bentity.DeleteFlagBfield != null)
            {
                condition = Expression.And(condition, VariableExpression.Eq(Bentity.DeleteFlagBfield.EntityFieldName, false));
            }

            // 不控制数据范围
            if (Expression.IsNullOrEmpty(condition))
            {
                return;
            }

            // 增加关联关系处理，为条件增加关联关系
            if (joinSequence != null)
            {
                string joinPrefix = joinSequence.ToString();
                condition = condition.Replace(old =>
                {
                    if (old is VariableExpression variable && string.IsNullOrEmpty(variable.VariableName.SourcePrefix))
                    {
                        // 替换当前查询量（默认为空）
                        VariableName variableName = variable.VariableName;
                        if (string.IsNullOrEmpty(variableName.JoinPrefix))
                        {
                            return new VariableExpression(new VariableName(variableName.SourcePrefix, joinPrefix, variableName.FieldName));
                        }
                        else
                        {
                            return new VariableExpression(new VariableName(variableName.SourcePrefix, $"{joinPrefix}{variableName.JoinPrefix}", variableName.FieldName));
                        }
                    }
                    return old;
                });
            }

            criteria.Add(condition);

            // 加入排序
            Bentity.Entity.AddDefaultOrders(criteria);
        }

        #endregion

        #region 检查数据范围

        /// <summary>
        /// 检查数据范围
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        public bool CheckDataRange(IRunningContext runningContext, Principal principal, Edata data, bool silence)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(principal), principal);
            ArgumentValidation.CheckNull(nameof(data), data);
            return CheckDataRangeImpl(runningContext, principal, data, silence);
        }

        /// <summary>
        /// 检查数据范围
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected bool CheckDataRangeImpl(IRunningContext runningContext, Principal principal, Edata data, bool silence)
        {
            // 修改/删除操作的数据范围应按修改前的数据判断，避免通过修改字段值绕过数据范围；
            // 删除操作本身不改数据（结果与当前数据一致）；新增操作没有修改前数据，仍使用当前数据。
            if (this is ModifyOperation || this is DeleteOperation)
            {
                data = data.GetOriginal();
            }

            // 有父操作时，采用父操作的数据范围
            if (ParentOperation != null)
            {
                Edata parentData = ParentJoinSequence.InquiryFirst(runningContext, data, null);
                if (parentData == null)
                {
                    return UnauthorizedException.ReturnOrThrow(silence, "无主数据，无法判断权限");
                }
                return ParentOperation.CheckDataRange(runningContext, principal, parentData, silence);
            }

            Expression condition = null;

            // 有高级数据范围时，必须匹配其中之一
            if (DataRanges.Count > 0)
            {
                EitherDataRange currentDataRange = DataRanges.GetFirstMatch(runningContext, principal);
                if (currentDataRange == null)
                {
                    return UnauthorizedException.ReturnOrThrow(silence, Resources.TypeRes_Ea_Operational_Operation_UnauthorizedMessage);
                }
                else
                {
                    condition = currentDataRange.GetCondition();
                }
            }

            if (!Expression.IsNullOrEmpty(Condition))
            {
                condition = Expression.And(condition, Condition);
            }

            // 不控制数据范围
            if (Expression.IsNullOrEmpty(condition))
            {
                return true;
            }

            // 条件估值
            ExpressionResource expressionResource = Bentity.GetDynamicExpressionResource(runningContext);

            // 发散关系（负向的一对多关系）会得到多条关联数据，内存估值只能取第一条，
            // 因此改为把条件交给数据库按“存在性”判定；其余条件仍使用内存估值。
            // 注意：只替换条件中的当前数据字段；JOIN 连接条件由 JoinSegment 生成并直接引用当前表列，
            // 因此关系起点字段仍使用数据库中的值（未保存的修改不参与 JOIN）。
            // 注意：IsRadiant 需要基于动态表达式资源、封装一层并设置查询量（参考 BentityComputing.CreateTargetCriteriaImpl）；
            // 查询量不向上级追溯，直接在动态表达式资源上判断会恒为无发散关系，而表的静态表达式资源又不含动态资源。
            ExpressionResource queryExpressionResource = new ExpressionResource(expressionResource);
            queryExpressionResource.Queriables.Set(Bentity.SourcePrefix);
            if (!data.DataKey.IsEmpty && EntityVariable.IsRadiant(runningContext, queryExpressionResource, condition))
            {
                Expression queryCondition = ReplaceCurrentDataVariables(condition, data, expressionResource, Bentity.SourcePrefix);
                Expression queryExpression = Expression.And(queryCondition, EntityVariable.Eq(Bentity.Entity.IdFieldName, data.Id));
                ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(queryExpressionResource, false);
                // 这里是数据库查询，不应对查询条件做估值化简：条件中的当前数据字段已替换为内存值，
                // 若再化简会把常量子条件提前求值（例如 `200 in (0, 100)` 恒假时整条条件短路成 1=0），
                // 失去交给数据库按 JOIN/存在性判定的意义。
                ((CriteriaImpl) criteria).ReduceEvaluation = false;
                criteria.Add(queryExpression);
                if (criteria.Exists())
                {
                    return true;
                }
                return UnauthorizedException.ReturnOrThrow(silence, Resources.TypeRes_Ea_Operational_Operation_UnauthorizedMessage);
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, expressionResource);
            expressionContext.VariableSources.Set(Bentity.SourcePrefix, data);
            bool result = condition.Evaluate<bool>(runningContext, expressionContext);

            if (result)
            {
                return true;
            }

            return UnauthorizedException.ReturnOrThrow(silence, Resources.TypeRes_Ea_Operational_Operation_UnauthorizedMessage);
        }

        /// <summary>
        /// 将条件中当前数据自身字段的变量替换为数据中的内存值。
        /// 关系变量（带关系前缀）保留给数据库 JOIN 处理。
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="data"></param>
        /// <param name="expressionResource"></param>
        /// <param name="currentSourcePrefix"></param>
        /// <returns></returns>
        internal static Expression ReplaceCurrentDataVariables(Expression condition, Edata data, ExpressionResource expressionResource, string currentSourcePrefix)
        {
            ArgumentValidation.CheckNull(nameof(condition), condition);
            ArgumentValidation.CheckNull(nameof(data), data);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);

            return condition.Replace(expression =>
            {
                if (!(expression is VariableExpression variable))
                {
                    return expression;
                }

                VariableName variableName = variable.VariableName;

                // 关系变量由数据库 JOIN 处理
                if (!string.IsNullOrEmpty(variableName.JoinPrefix))
                {
                    return expression;
                }

                // 只替换当前操作数据源的变量（别名先换成全局名再比较）
                string sourcePrefix = expressionResource.EnsureGetSourcePrefix(variableName.SourcePrefix);
                if (!string.IsNullOrEmpty(sourcePrefix)
                    && sourcePrefix != currentSourcePrefix)
                {
                    return expression;
                }

                return CreateValueExpression(data[variableName.FieldName]);
            });
        }

        /// <summary>
        /// 根据运行时值创建常量表达式（按值类型分派，避免数值退化为字符串）。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        internal static Expression CreateValueExpression(object value)
        {
            if (value == null)
            {
                return NullExpression.Instance;
            }

            switch (value)
            {
                case Comb comb:
                    return new CombExpression(comb);

                case bool boolean:
                    return boolean ? TrueExpression.Instance : FalseExpression.Instance;

                case short int16:
                    return new Int16Expression(int16);

                case int int32:
                    return new Int32Expression(int32);

                case long int64:
                    return new Int64Expression(int64);

                case double doubleValue:
                    return new DoubleExpression(doubleValue);

                case decimal decimalValue:
                    return new DecimalExpression(decimalValue);

                case DateTime dateTime:
                    return new DateTimeExpression(dateTime);

                case DateTimeOffset dateTimeOffset:
                    return new DateTimeOffsetExpression(dateTimeOffset);

                case string text:
                    return new StringExpression(text);

                default:
                    return new StringExpression(value.ToString());
            }
        }

        #endregion

        #region 运行时表单及字段可访问性

        /// <summary>
        /// 字段授权的使用场景
        /// </summary>
        protected internal virtual BfieldRightUsage RightUsage => BfieldRightUsage.Query;

        /// <summary>
        /// 获取运行时表单及字段读取访问性
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public BentityRuntimeAccess GetRuntimeReadAccess(IRunningContext runningContext)
        {
            return new BentityRuntimeAccess(Readables, null, runningContext, RightUsage);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override object[] ToSpecs()
        {
            return new object[] { this, new DataItemSpec(typeof(BentityOperation), this), new DataItemSpec(typeof(Operation), this), Bentity };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();

            if (DataRanges.Count > 0)
            {
                builder.Append($"{runningContext.Resource.GetPropertyString<BentityOperation>(nameof(DataRanges))}({DataRanges.Count})");
            }
            else if (PredefinedDataRanges != null)
            {
                builder.Append($"{PredefinedDataRanges.GetDesigningDisplayName(runningContext)}");
            }

            if (!Expression.IsNullOrEmpty(Condition))
            {
                if (builder.Length > 0)
                {
                    builder.Append(", ");
                }
                builder.Append(runningContext.Resource.GetPropertyString<BentityOperation>(nameof(Condition)));
            }

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected override void ExportAiJsonMore(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            base.ExportAiJsonMore(runningContext, writer);
            writer.WriteString(nameof(Bentity), EntityName);
            writer.WriteBoolean(nameof(IsDefault), IsDefault(runningContext));
        }

        #region 工具方法 - 获取默认操作

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static ICollection<BentityOperation> GetAll(IRunningContext runningContext, string entityName)
        {
            return runningContext.Service<IBentityOperationSpecificationService>().GetAll(entityName);
        }

        /// <summary>
        /// 获取全部指定类型操作
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static List<T> GetAll<T>(IRunningContext runningContext, string entityName) where T : BentityOperation
        {
            List<T> list = new List<T>();
            foreach(BentityOperation operation in runningContext.Service<IBentityOperationSpecificationService>().GetAll(entityName))
            {
                if (operation is T targetOperation)
                {
                    list.Add(targetOperation);
                }
            }
            return list;
        }

        /// <summary>
        /// 获取指定类型操作的默认操作，找不到时返回空值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static T NullSafeGetDefault<T>(IRunningContext runningContext, string entityName) where T: BentityOperation
        {
            BentityOperationSpecification operationSpecification;
            if (runningContext.Service<IBentityOperationSpecificationService>().TryGet(entityName, out operationSpecification))
            {
                OperationInterface operationInterface;
                if (operationSpecification.Interfaces.TryGet(typeof(T), out operationInterface))
                {
                    return (T)operationInterface.DefaultOperation;
                }
            }
            return default(T);
        }

        /// <summary>
        /// 获取指定类型操作的默认操作，找不到时抛出异常
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static T GetDefault<T>(IRunningContext runningContext, string entityName) where T : BentityOperation
        {
            BentityOperationSpecification operationSpecification;
            if (runningContext.Service<IBentityOperationSpecificationService>().TryGet(entityName, out operationSpecification))
            {
                OperationInterface operationInterface;
                if (operationSpecification.Interfaces.TryGet(typeof(T), out operationInterface))
                {
                    return (T)operationInterface.DefaultOperation;
                }
            }
            throw new NotFoundException($"无法找到{entityName}的默认{runningContext.GetString(typeof(T))}。");
        }

        #endregion
    }
}