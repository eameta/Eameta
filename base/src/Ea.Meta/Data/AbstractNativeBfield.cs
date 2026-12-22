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
using System.Text;
using Ea.Data.Expressive;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Properties;
using Ea.Text;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractNativeBfield : Bfield
    {
        Expression initialValue;
        TextBuilding uniqueMessage;
        private BfieldFormula formula;
        volatile JoinEntityFieldBits redundantDependentFields;
        volatile JoinEntityFieldBits redundantSourceDependentFields;
        private BfieldChildAggregation childAggregation;
        private Expression editingDynamicCondition;
        private MetaMultilingualText validationAlertMessage;

        /// <summary>
        /// 验证条件：为真时字段值才有效，为空时不验证
        /// </summary>
        public Expression ValidationCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 验证提示信息
        /// </summary>
        public MetaMultilingualText ValidationAlertMessage
        {
            get { return validationAlertMessage ??= new MetaMultilingualText(this, nameof(ValidationAlertMessage)); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override bool HasEditingDynamicCondition()
        {
            return !Expression.IsNullOrEmpty(editingDynamicCondition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override Expression GetEditingDynamicCondition()
        {
            return editingDynamicCondition;
        }

        #region 唯一约束

        /// <summary>
        /// 唯一约束消息文字（与实体字段上的配置配合使用）
        /// </summary>
        public TextBuilding UniqueMessage
        {
            get => uniqueMessage ?? SetUniqueMessage(new TextBuilding());
            set => SetUniqueMessage(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private TextBuilding SetUniqueMessage(TextBuilding value)
        {
            uniqueMessage = value;
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(UniqueMessage);
            }
            return uniqueMessage;
        }

        #endregion

        #region 匹配

        /// <summary>
        /// 是否匹配
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public virtual bool IsMatch(AbstractNativeBfield target)
        {
            if (EntityFields.Count != target.EntityFields.Count)
            {
                return false;
            }

            for (int i = 0; i < target.EntityFields.Count; i++)
            {
                if (!target.EntityFields[i].IsCompatible(EntityFields[i]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 赋值到匹配数据（根据匹配字段）
        /// </summary>
        /// <param name="source"></param>
        /// <param name="target"></param>
        /// <param name="targetBfield"></param>
        public virtual void AssignToMatch(Edata source, Edata target, AbstractNativeBfield targetBfield)
        {
            for (int i = 0; i < targetBfield.EntityFields.Count; i++)
            {
                target[targetBfield.EntityFields[i].Name] = source[EntityFields[i].Name];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="targetBfield"></param>
        /// <param name="targetSourcePrefix"></param>
        /// <param name="targetJoinPrefix"></param>
        /// <returns></returns>
        public abstract Expression CreateEqCondition(string sourcePrefix, string joinPrefix, AbstractNativeBfield targetBfield, string targetSourcePrefix, string targetJoinPrefix);

        /// <summary>
        /// 是否匹配参数
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, IParameter parameter)
        {
            return IsMatchImpl(runningContext, parameter);
        }

        /// <summary>
        /// 是否匹配参数
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected abstract bool IsMatchImpl(IRunningContext runningContext, IParameter parameter);

        #endregion

        #region 公式

        /// <summary>
        /// 公式
        /// </summary>
        public BfieldFormula Formula
        {
            get { return formula; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                formula = value;
            }
        }

        #endregion

        #region 与主表同步字段

        /// <summary>
        /// 与主表同步先决条件
        /// </summary>
        public Expression SameAsParentPrecondition
        {
            get;
            set;
        }

        /// <summary>
        /// 与主表同步字段
        /// </summary>
        [XmlIgnoreValue("")]
        public string SameAsParentBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool HasSameAsParentBfield(IRunningContext runningContext)
        {
            return !string.IsNullOrEmpty(SameAsParentBfieldName) && Parent.ParentBfield.TargetBentity.Fields.Contains(SameAsParentBfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public AbstractNativeBfield GetSameAsParentBfield(IRunningContext runningContext)
        {
            return Parent.ParentBfield.TargetBentity.Fields.Get<AbstractNativeBfield>(SameAsParentBfieldName);
        }

        /// <summary>
        /// 与主表同步字段依赖字段（主表）
        /// </summary>
        /// <param name="runningContext"></param>
        public JoinEntityFieldBits GetSameAsParentDependentFields(IRunningContext runningContext)
        {
            JoinEntityFieldBits fieldBits = new JoinEntityFieldBits(JoinSegment.Positive(Parent.ParentBfield.EntitySicite).ToSequence());
            fieldBits.Bits.Set(GetSameAsParentBfield(runningContext).EntityFields, true);
            return fieldBits;
        }

        /// <summary>
        /// 与主表同步字段依赖字段（子表自身）
        /// </summary>
        /// <param name="runningContext"></param>
        public JoinEntityFieldBits GetSameAsSelfDependentFields(IRunningContext runningContext)
        {
            JoinEntityFieldBits fieldBits = new JoinEntityFieldBits(new JoinSequence(Parent.Entity));
            fieldBits.Bits.Set(EntityFields, true);
            if (Parent.Entity.HasIdField)
            {
                // 触发新增时与主表的同步
                fieldBits.Bits.Set(Parent.Entity.IdField, true);
            }
            return fieldBits;
        }

        #endregion

        #region 子表规约

        /// <summary>
        /// 子表规约
        /// </summary>
        public BfieldChildAggregation ChildAggregation
        {
            get { return childAggregation; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                childAggregation = value;
            }
        }

        #endregion

        #region 无损复制

        /// <summary>
        /// 是否可以无损复制
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public virtual bool IsLosslessCoping(AbstractNativeBfield target)
        {
            return false;
        }

        #endregion

        /// <summary>
        /// 启用查询
        /// </summary>
        [XmlIgnoreValue(false)]
        public override bool EnableQuery
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 是否支持查询
        /// </summary>
        public virtual bool IsSupportQuery
        {
            get => EnableQuery;
        }

        /// <summary>
        /// 启用快捷查询
        /// </summary>
        [XmlIgnoreValue(false)]
        public override bool EnableQueryShortcut
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 启用排序
        /// </summary>
        [XmlIgnoreValue(false)]
        public override bool EnableOrdering
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 初始值
        /// </summary>
        public Expression InitialValue
        {
            get => initialValue;
            set => SetInitialValue(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected virtual void SetInitialValue(Expression value)
        {
            initialValue = value;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EntityFieldBits EntityFieldBits
        {
            get;
            private set;
        }

        #region 设置值

        /// <summary>
        /// 设置值
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        public void SetValue(Edata data, object value)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            SetValueImpl(data, value);
        }

        /// <summary>
        /// 设置值
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected abstract void SetValueImpl(Edata data, object value);

        #endregion

        #region 获取值

        /// <summary>
        /// 获取值
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public object GetValue(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            return GetValueImpl(data);
        }

        /// <summary>
        /// 获取值
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        protected abstract object GetValueImpl(Edata data);

        #endregion

        #region 验证

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool ValidateImpl(IRunningContext runningContext, Edata data, bool silence)
        {
            if (!base.ValidateImpl(runningContext, data, silence))
            {
                return false;
            }

            if (Expression.IsNullOrEmpty(ValidationCondition))
            {
                return true;
            }

            if (IsEmptiable && IsEmpty(data))
            {
                return true;
            }

            object value = GetValue(data);
            if (BfieldValidation.IsValidated(runningContext, this, ValidationCondition, data, value, false))
            {
                return true;
            }

            if (silence)
            {
                return false;
            }

            string alertMessage = ValidationAlertMessage.Get(runningContext);
            if (string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = string.Format("值“{0}”不满足验证条件", Format(runningContext, value, null));
            }
            throw BentityValidatingException.Create(runningContext, alertMessage, data.DataKey, Name);
        }

        /// <summary>
        /// 判断候选值是否满足验证条件（供编辑控件逐项过滤）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data">当前数据行</param>
        /// <param name="value">候选值</param>
        /// <returns></returns>
        public bool IsValidatedValue(IRunningContext runningContext, Edata data, object value)
        {
            if (IsEmptiable && IsEmptyValue(value))
            {
                // 允许为空时，空值不参与条件判断
                return true;
            }
            return BfieldValidation.IsValidated(runningContext, this, ValidationCondition, data, value, true);
        }

        /// <summary>
        /// 判断候选值是否为空值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected virtual bool IsEmptyValue(object value)
        {
            return value == null;
        }

        #endregion

        #region 冗余字段

        /// <summary>
        /// 是否冗余字段
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsRedundant
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 冗余关联字段名（关联到冗余目标表）
        /// </summary>
        public string RedundantSiciteBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 冗余来源表的字段名
        /// </summary>
        public string BfieldNameOfRedundantSource
        {
            get;
            set;
        }

        /// <summary>
        /// 冗余关联字段（引用单表或字典关联）
        /// </summary>
        [XmlIgnore]
        public AbstractCiteBfield RedundantCiteBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 冗余关联字段（引用单表；字典关联时请使用 RedundantCiteBfield）
        /// </summary>
        [XmlIgnore]
        public AbstractSiciteBfield RedundantSiciteBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 冗余来源表的字段（被冗余的字段）
        /// </summary>
        [XmlIgnore]
        public AbstractNativeBfield BfieldOfRedundantSource
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取冗余依赖字段（本表）
        /// </summary>
        /// <returns></returns>
        public JoinEntityFieldBits GetRedundantDependentFields()
        {
            if (!IsRedundant)
            {
                throw new NotImplementedException();
            }

            JoinEntityFieldBits fieldBits = redundantDependentFields;
            if (fieldBits != null)
            {
                return fieldBits;
            }

            fieldBits = new JoinEntityFieldBits(new JoinSequence(Parent.Entity));
            fieldBits.Bits.Set(RedundantCiteBfield.EntityFields, true);
            return (redundantDependentFields = fieldBits);
        }

        /// <summary>
        /// 获取冗余来源表依赖字段
        /// </summary>
        /// <returns></returns>
        public JoinEntityFieldBits GetRedundantSourceDependentFields()
        {
            if (!IsRedundant)
            {
                throw new NotImplementedException();
            }

            JoinEntityFieldBits fieldBits = redundantSourceDependentFields;
            if (fieldBits != null)
            {
                return fieldBits;
            }

            // 引用单表按 EntitySicite 建片段，字典关联按 EntityIntCite 建片段
            JoinSegment joinSegment = RedundantCiteBfield is AbstractSiciteBfield siciteBfield
                ? JoinSegment.Positive(siciteBfield.EntitySicite)
                : JoinSegment.Positive(((IntCiteBfield)RedundantCiteBfield).EntityIntCite);
            fieldBits = new JoinEntityFieldBits(joinSegment.ToSequence());
            fieldBits.Bits.Set(BfieldOfRedundantSource.EntityFields, true);
            return (redundantSourceDependentFields = fieldBits);
        }

        #endregion

        #region 设计提示

        /// <summary>
        /// 添加设计提示
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected override void AppendDesignPrompt(IRunningContext runningContext, List<string> segments)
        {
            base.AppendDesignPrompt(runningContext, segments);

            if (!Expression.IsNullOrEmpty(InitialValue))
            {
                segments.Add(String.Format("初始值:{0}", InitialValue.GetDisplayPlain(runningContext, Parent.GetDynamicExpressionResource(runningContext))));
            }

            if (HasSameAsParentBfield(runningContext))
            {
                segments.Add(String.Format("同步:{0}", GetSameAsParentBfield(runningContext).GetDesigningDisplayName(runningContext)));
            }

            if (IsRedundant)
            {
                segments.Add("冗余");
            }

            foreach (EntityField field in EntityFields)
            {
                if (field.Unique)
                {
                    List<string> partners = new List<string>();
                    if (field.UniquePartners != null)
                    {
                        HashSet<Bfield> partnerBfields = new HashSet<Bfield>();
                        foreach (string uniquePartnerFieldName in field.UniquePartners)
                        {
                            Bfield partnerBfield;
                            if (Parent.Fields.TryGetByEntityItem(uniquePartnerFieldName, out partnerBfield))
                            {
                                if (partnerBfields.Contains(partnerBfield))
                                {
                                    continue;
                                }
                                else
                                {
                                    partnerBfields.Add(partnerBfield);
                                }
                                partners.Add(partnerBfield.DisplayName.Get(runningContext) ?? uniquePartnerFieldName);
                            }
                            else
                            {
                                partners.Add(uniquePartnerFieldName);
                            }
                        }
                    }
                    if (partners.Count == 0)
                    {
                        segments.Add("唯一");
                    }
                    else
                    {
                        segments.Add(string.Format("唯一({0})", CUtil.Join(partners, Formatter.COMMA_SPACE)));
                    }
                    break;
                }
            }

            if (Formula != null)
            {
                segments.Add(String.Format("公式: {0}", Formula.GetDesignPrompt(runningContext)));
            }

            if (ChildAggregation != null)
            {
                segments.Add(String.Format("子表聚合: {0}", ChildAggregation.GetDesignPrompt(runningContext)));
            }
        }

        #endregion

        #region 获取候选参数

        /// <summary>
        /// 获取候选参数
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public ICollection<IParameter> GetCandidateParameters(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            HashSet<IParameter> parameters = new HashSet<IParameter>();

            foreach(IParameter parameter in expressionResource.Parameters)
            {
                if (IsMatchImpl(runningContext, parameter))
                {
                    parameters.Add(parameter);
                }
            }

            // 系统参数
            foreach(IParameter parameter in SystemParameterManager.GetManager(runningContext.Kernel).GetAll())
            {
                if (IsMatchImpl(runningContext, parameter))
                {
                    parameters.Add(parameter);
                }
            }

            // 自定义参数
            foreach (IParameter parameter in runningContext.Service<IMetaParameterService>().Parameters)
            {
                if (IsMatchImpl(runningContext, parameter))
                {
                    parameters.Add(parameter);
                }
            }

            return parameters;
        }

        #endregion

        #region 获取常用候选表达式

        /// <summary>
        /// 获取值在设计器中的友好文本（如元枚举项的名称）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value">字段的值</param>
        /// <returns>无法翻译时返回 null，由调用方按原值显示</returns>
        public virtual string GetValueDisplayText(IRunningContext runningContext, object value)
        {
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public ICollection<DisplayNamedExpressions> GetCandidateExpressions(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            List<DisplayNamedExpressions> results = new List<DisplayNamedExpressions>();
            AddCandidateExpressions(runningContext, results);
            // 逐一分析变量
            foreach (DataItemResource variableSource in expressionResource.Variables)
            {
                Bentity bentity;
                if (!variableSource.TryGetSpec<Bentity>(out bentity))
                {
                    continue;
                }

                string sourcePrefix = variableSource.GetAliasOrGlobalName(expressionResource);
                string sourceDisplayName = variableSource.DisplayName.Get(runningContext) ?? variableSource.GlobalName;
                AddMatchedBfieldsExpressions(runningContext, sourceDisplayName, sourcePrefix, bentity, null, results);
                foreach(EntityJoin entityJoin in runningContext.Service<IEntityJoinsService>().Get(bentity.EntityName).Items)
                {
                    AddMatchedBfieldsExpressions(runningContext, sourceDisplayName, sourcePrefix, bentity, entityJoin.JoinPrefix, results);
                }
            }
            return DistinctCandidates(results);
        }

        /// <summary>
        /// 候选表达式去重：按表达式值（序列化文本）比较，保留首次出现的候选
        /// </summary>
        /// <remarks>
        /// 先加入者优先，因此需要更高优先级的候选（如元枚举项）应先于通用候选（如 Int32 的 0/最大值/最小值）加入。
        /// </remarks>
        /// <param name="candidates"></param>
        /// <returns></returns>
        internal static ICollection<DisplayNamedExpressions> DistinctCandidates(IEnumerable<DisplayNamedExpressions> candidates)
        {
            List<DisplayNamedExpressions> results = new List<DisplayNamedExpressions>();
            HashSet<string> keys = new HashSet<string>();
            foreach (DisplayNamedExpressions candidate in candidates)
            {
                string key = GetCandidateKey(candidate);
                if (key == null || keys.Add(key))
                {
                    results.Add(candidate);
                }
            }
            return results;
        }

        /// <summary>
        /// 获取候选的去重键（表达式值的序列化文本）
        /// </summary>
        /// <param name="candidate"></param>
        /// <returns>无法生成键时返回 null（保留该候选）</returns>
        private static string GetCandidateKey(DisplayNamedExpressions candidate)
        {
            if (candidate?.Expressions == null || candidate.Expressions.Length == 0)
            {
                return null;
            }

            StringBuilder builder = new StringBuilder();
            foreach (Expression expression in candidate.Expressions)
            {
                if (builder.Length > 0)
                {
                    builder.Append('\u0001');
                }
                builder.Append(expression?.ToString() ?? string.Empty);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 加入常用候选表达式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressions"></param>
        protected virtual void AddCandidateExpressions(IRunningContext runningContext, ICollection<DisplayNamedExpressions> expressions)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceDisplayName"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="start"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="results"></param>
        private void AddMatchedBfieldsExpressions(IRunningContext runningContext, string sourceDisplayName, string sourcePrefix, Bentity start, string joinPrefix, List<DisplayNamedExpressions> results)
        {
            Bentity bentity = start;
            if (!string.IsNullOrEmpty(joinPrefix))
            {
                bentity = runningContext.Service<IBentityService>().Get(JoinSequence.Parse(runningContext, start.EntityName, joinPrefix).EndEntity.Name);
            }

            string group = sourceDisplayName;
            JoinSequence joinSequence;
            if (!string.IsNullOrEmpty(joinPrefix))
            {
                joinSequence = JoinSequence.Parse(runningContext, start.EntityName, joinPrefix);
                group = $"{group} {JoinSequenceUtil.GetDisplayName(runningContext, joinSequence)}";
            }

            foreach (AbstractNativeBfield bfield in bentity.GetFields<AbstractNativeBfield>())
            {
                if (IsMatch(bfield))
                {
                    DisplayNamedExpressions dne = BuildCandidateExpressions(runningContext, sourcePrefix, joinPrefix, bfield);
                    dne.Group = group;
                    results.Add(dne);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="targetBfield"></param>
        /// <returns></returns>
        protected virtual DisplayNamedExpressions BuildCandidateExpressions(IRunningContext runningContext, string sourcePrefix, string joinPrefix, AbstractNativeBfield targetBfield)
        {
            List<Expression> expressions = new List<Expression>();
            foreach (EntityField entityField in targetBfield.EntityFields)
            {
                Expression expression = new VariableName(sourcePrefix, joinPrefix, entityField.Name).CreateVariable();
                expressions.Add(expression);
            }

            return new DisplayNamedExpressions()
            {
                DisplayName = targetBfield.DisplayName.Get(runningContext),
                Expressions = expressions.ToArray()
            };
        }

        #endregion

        #region 后初始化

        /// <summary>
        /// 后初始化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void PostInitialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.PostInitialize(runningContext, configurator);

            // 检查公式是否正确

            if (ChildAggregation != null && !ChildAggregation.IsEmpty)
            {
                ChildAggregation.InternalInitialize(runningContext, configurator);
            }

            editingDynamicCondition = Expression.And(EditingDynamicCondition, Expression.Not(SameAsParentPrecondition));

            if (!String.IsNullOrEmpty(SameAsParentBfieldName) && Parent.IsChild)
            {
                // 以后去掉
                // SameAsParentBfield = Parent.ParentBfield.TargetBentity.Fields.Get<AbstractNativeBfield>(SameAsParentBfieldName);
            }
            else
            {
                // 优先处理为主子表同步，其次才处理为冗余
                if (IsRedundant)
                {
                    if (string.IsNullOrEmpty(RedundantSiciteBfieldName))
                    {
                        IsRedundant = false;
                    }
                    else
                    {
                        // 冗余关联字段支持引用单表与字典关联两类
                        AbstractCiteBfield redundantCiteBfield = Parent.Fields.Get(RedundantSiciteBfieldName) as AbstractCiteBfield;
                        if (!(redundantCiteBfield is AbstractSiciteBfield) && !(redundantCiteBfield is IntCiteBfield))
                        {
                            throw new EaException(Formatter.String(Resources.Ex_Ea_Data_AbstractNativeBfield_InvalidRedundantCiteBfield, GetFullName(), RedundantSiciteBfieldName));
                        }

                        RedundantCiteBfield = redundantCiteBfield;
                        RedundantSiciteBfield = redundantCiteBfield as AbstractSiciteBfield;
                        Bentity targetBentity = redundantCiteBfield is AbstractSiciteBfield siciteBfield
                            ? siciteBfield.TargetBentity
                            : ((IntCiteBfield)redundantCiteBfield).TargetBentity;
                        BfieldOfRedundantSource = targetBentity.Fields.Get<AbstractNativeBfield>(BfieldNameOfRedundantSource);
                    }
                }
            }

            EntityFieldBits = new EntityFieldBits(Parent.Entity);
            EntityFieldBits.Set(EntityFields, true);
            EntityFieldBits = EntityFieldBits.AsReadOnly();
        }

        #endregion

        #region 创建视图相关方法

        /// <summary>
        /// 创建视图用字段，用于根据已有表单字符创建
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="displayName"></param>
        /// <param name="name"></param>
        /// <param name="aggregateMethod"></param>
        /// <param name="fields"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public virtual AbstractNativeBfield CreateForView(IRunningContext runningContext, string joinPrefix, string displayName, string name, AggregateMethod aggregateMethod, out EntityField[] fields, out EntityItem[] items)
        {
            AbstractNativeBfield bfield = CreateForViewBfield(runningContext, name);
            if (String.IsNullOrEmpty(name))
            {
                bfield.Name = Name;
            }
            else
            {
                bfield.Name = name;
            }
            CreateForViewEntityItems(runningContext, joinPrefix, bfield, aggregateMethod, out fields, out items);
            if (string.IsNullOrEmpty(displayName))
            {
                bfield.DisplayName.Designings.Set(new CultureText(DisplayName.Get(runningContext)));
            }
            else
            {
                // 指定显示名
                bfield.DisplayName.Designings.Set(new CultureText(displayName));
            }
            return bfield;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        protected virtual AbstractNativeBfield CreateForViewBfield(IRunningContext runningContext, string name)
        {
            AbstractNativeBfield bfield = (AbstractNativeBfield)runningContext.Kernel.CreateInstance(GetType());
            bfield.Id = Comb.NewComb();
            bfield.Name = name;
            return bfield;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <param name="aggregateMethod"></param>
        /// <param name="fields"></param>
        /// <param name="items"></param>
        protected abstract void CreateForViewEntityItems(IRunningContext runningContext, string joinPrefix, AbstractNativeBfield bfield, AggregateMethod aggregateMethod, out EntityField[] fields, out EntityItem[] items);

        #endregion
    }
}
