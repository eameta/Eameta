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

using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Data.Properties;
using Ea.Expressive;
using Ea.Security;
using Ea.Text;
using Ea.Xml;
using Microsoft.CodeAnalysis;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 实体字段
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8ed77403-695e-42eb-a5cc-fe75a84064d9")] //0374d78e5e69eb42a5ccfe75a84064d9
    public sealed class EntityField : EntityItem
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private object initialObjectValue;
        private bool isUpdatingWithOffset;
        private string uniqueName;
        private IList<string> uniqueFieldNames;
        private IList<EntityField> fields;

        /// <summary>
        /// 
        /// </summary>
        public DataType DataType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Nullable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object InitialObjectValue
        {
            get { return initialObjectValue; }
        }

        /// <summary>
        /// 初始值
        /// </summary>
        [XmlIgnoreValue("")]
        public string InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 是否采用偏移更新方式（只能用于数值字段）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsUpdatingWithOffset
        {
            get { return isUpdatingWithOffset && (DataType != null && DataType.IsNumerical); }
            set { isUpdatingWithOffset = value; }
        }

        /// <summary>
        /// 是否在更新是检查数据版本（表单有版本号时，检查版本号，无版本号时，检查旧数据）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsUpdatingWithCheckVersion
        {
            get;
            set;
        }

        #region 唯一约束相关属性及方法

        /// <summary>
        /// 唯一约束
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Unique
        {
            get;
            set;
        }

        /// <summary>
        /// 唯一约束补充成员集合
        /// </summary>
        public string[] UniquePartners
        {
            get;
            set;
        }

        /// <summary>
        /// 获取唯一约束名（根据表名和成员名计算Hash）
        /// </summary>
        /// <returns></returns>
        public string GetUniqueName()
        {
            return uniqueName ??= CalculateUniqueName();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string CalculateUniqueName()
        {
            StringBuilder builder = new StringBuilder().AppendLine(Parent.Name).AppendLine(Name);
            if (UniquePartners != null)
            {
                foreach(string uniquePartner in UniquePartners)
                {
                    builder.AppendLine(uniquePartner);
                }
            }
            return $"Ea_Unique_{Parent.Name}_{Name}_{HashUtil.Compute(HashType.Md5, BinaryFormatType.ZBase32, builder.ToString()).Substring(0, 10)}";
        }

        /// <summary>
        /// 获取唯一字段成员（包括自身）
        /// </summary>
        /// <returns></returns>
        public IList<string> GetUniqueFieldNames()
        {
            return uniqueFieldNames ??= CalculateUniqueFieldNames();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private IList<string> CalculateUniqueFieldNames()
        {
            if (!Unique)
            {
                return CUtil.EmptyStrings;
            }

            List<string> list = new List<string>(1 + (UniquePartners != null ? UniquePartners.Length : 0));
            list.Add(Name);
            if (UniquePartners != null && UniquePartners.Length > 0)
            {
                foreach(string uniquePartner in UniquePartners)
                {
                    list.Add(uniquePartner);
                }
            }

            return list.AsReadOnly();
        }

        /// <summary>
        /// 唯一约束是否检查
        /// </summary>
        public bool UniqueIsChecked
        {
            get;
            internal set;
        }

        /// <summary>
        /// 唯一约束检查时间
        /// </summary>
        public DateTime UniqueCheckedAt
        {
            get;
            internal set;
        }

        /// <summary>
        /// 唯一约束已建立到数据库
        /// </summary>
        public bool UniqueIsCreated
        {
            get;
            internal set;
        }

        /// <summary>
        /// 唯一约束创建异常
        /// </summary>
        public Exception UniqueException
        {
            get;
            internal set;
        }

        #endregion

        #region 字符串相关属性和方法

        /// <summary>
        /// 是否去掉首尾空白（只针对短文本）
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool IsTrim
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 字符过滤器类型，如字符串类型对非法字符的过滤，默认对短字符串进行过滤，也可以单独去掉过滤或设计层面全局去掉过滤
        /// </summary>
        public Type CharInputFilterType
        {
            get;
            set;
        }

        /// <summary>
        /// 字符过滤器
        /// </summary>
        [XmlIgnore]
        public ICharFilter CharInputFilter
        {
            get;
            private set;
        }

        /// <summary>
        /// 过滤字符
        /// </summary>
        /// <param name="chars"></param>
        /// <returns></returns>
        internal string FilterChars(string chars)
        {
            if (CharInputFilter == null || CharInputFilter is NoneCharFilter)
            {
                return chars;
            }

            // 第一次遍历：检查是否有无效字符，并统计有效字符数
            int validCount = 0;
            bool hasInvalid = false;
            for (int i = 0; i < chars.Length; i++)
            {
                if (CharInputFilter.IsInvalid(chars[i]))
                {
                    hasInvalid = true;
                }
                else
                {
                    validCount++;
                }
            }

            if (!hasInvalid)
                return chars;

            const int MaxStackAlloc = 256; // 字符串小于这个值时，避免堆分配

            if (chars.Length <= MaxStackAlloc)
            {
                Span<char> buffer = stackalloc char[chars.Length];
                int writeIndex = 0;

                for (int i = 0; i < chars.Length; i++)
                {
                    char c = chars[i];
                    if (!CharInputFilter.IsInvalid(c))
                    {
                        buffer[writeIndex++] = c;
                    }
                }

                return writeIndex == chars.Length ? chars : new string(buffer.Slice(0, writeIndex));
            }
            else
            {
                // 第二次遍历：构建结果字符串
                return String.Create(validCount, chars, (span, source) =>
                {
                    int writeIndex = 0;
                    for (int i = 0; i < source.Length; i++)
                    {
                        char c = source[i];
                        if (!CharInputFilter.IsInvalid(c))
                        {
                            span[writeIndex++] = c;
                        }
                    }
                });
            }
        }

        #endregion

        #region 小数舍入方式的属性和方法

        /// <summary>
        /// 小数舍入方式，为空时采用全局设置（Global.DecimalRounding）
        /// </summary>
        [XmlIgnoreValue(null)]
        public DecimalRounding? Rounding
        {
            get;
            set;
        }

        /// <summary>
        /// 实际生效的小数舍入方式（字段级设置优先，其次全局设置，最后为平台默认的银行家舍入）
        /// </summary>
        [XmlIgnore]
        public DecimalRounding EffectiveRounding
        {
            get { return Rounding ?? GlobalRounding; }
        }

        /// <summary>
        /// 全局的小数舍入方式（字段级未设置舍入方式时生效），初始值为平台默认的银行家舍入
        /// </summary>
        [XmlIgnore]
        public DecimalRounding GlobalRounding
        {
            get;
            private set;
        }

        #endregion

        /// <summary>
        /// 是否为长数据
        /// </summary>
        [XmlIgnore]
        public bool IsLob
        {
            get;
            private set;
        }

        /// <summary>
        /// 强制支持多行输入（一般用于短文本，长数据默认支持）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool ForceMultiple
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是多行输入
        /// </summary>
        /// <returns></returns>
        public bool IsMultiple()
        {
            return IsLob || ForceMultiple;
        }

        /// <summary>
        /// 同步存储实体字段名
        /// </summary>
        [XmlIgnoreValue("")]
        public string LinkedFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 同步存储实体字段
        /// </summary>
        [XmlIgnore]
        public EntityField LinkedField
        {
            get;
            private set;
        }

        /// <summary>
        /// 同步存储源字段
        /// </summary>
        [XmlIgnore]
        public EntityField LinkedByField
        {
            get;
            private set;
        }

        /// <summary>
        /// 短键（面向AI暴露，隐藏真实列名）
        /// </summary>
        public string ShortKey
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式（字段可能是表达式，比如视图）
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 获取表达式，即字段的表达式形式
        /// </summary>
        /// <returns></returns>
        public Expression ToExpression()
        {
            return new VariableExpression(Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public Expression ToExpression(string sourcePrefix, string joinPrefix)
        {
            return new VariableName(sourcePrefix, joinPrefix, Name).CreateVariable();
        }

        /// <summary>
        /// 视图是否含有聚合
        /// </summary>
        public bool HasAggregation
        {
            get;
            private set;
        }

        /// <summary>
        /// 字段集合中的索引号
        /// </summary>
        [XmlIgnore]
        public int Index
        {
            get;
            internal set;
        }

        public override ICollection<EntityField> Fields => fields;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        protected override bool IsIncludeFieldImpl(string fieldName)
        {
            return Name == fieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        protected override bool InnerIsCompatible(EntityItem target)
        {
            EntityField targetField = target as EntityField;
            if (targetField != null)
            {
                return DataType.IsMatched(targetField.DataType);
            }

            EntitySicite targetSicite = target as EntitySicite;
            if (targetSicite != null)
            {
                return IsCompatible(targetSicite);
            }

            EntityBicite targetBicite = target as EntityBicite;
            if (targetBicite != null)
            {
                return IsCompatible(targetBicite);
            }

            EntityIntCite targetIntCite = target as EntityIntCite;
            if (targetIntCite != null)
            {
                return IsCompatible(targetIntCite);
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetSicite"></param>
        /// <returns></returns>
        internal bool IsCompatible(EntitySicite targetSicite)
        {
            return Parent.HasIdField && Parent.IdField == this && targetSicite.TargetEntityName == Parent.Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetBicite"></param>
        /// <returns></returns>
        internal bool IsCompatible(EntityBicite targetBicite)
        {
            return Parent.HasIdField && Parent.IdField == this && targetBicite.Items.Contains(Parent.Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetIntCite"></param>
        /// <returns></returns>
        internal bool IsCompatible(EntityIntCite targetIntCite)
        {
            return Parent.HasIntIdField && Parent.IntIdField == this && targetIntCite.TargetEntityName == Parent.Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal override void Initialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
            try
            {
                fields = new List<EntityField>() { this }.AsReadOnly();

                if (Expression != null)
                {
                    HasAggregation = DataExpression.CheckAggregation(Expression);
                }
                IsLob = entityConfigurator.DaoFactory.Driver.DataTypes.IsBlob(DataType);

                // 初始值
                ReparseInitialValue(runningContext);

                // 字符输入过滤器
                if (DataType is StringType)
                {
                    // 这里调用任何服务都会导致循环依赖，因此必须进行先决条件判断
                    // 如果是元数据相关的表，都不允许调用任何服务
                    if (!Parent.IsMetaStorage && !runningContext.Kernel.Properties.ConfigurationSection.UnitTest)
                    {
                        Type charInputFilterType = CharInputFilterType;
                        if (charInputFilterType == null)
                        {
                            if (IsMultiple())
                            {
                                // 多行输入的文本默认不过滤
                                charInputFilterType = typeof(NoneCharFilter);
                            }
                            else
                            {
                                // 单行文本采用全局的表字符输入过滤器，该全局设置的默认值为过滤
                                charInputFilterType = runningContext.Service<IGlobalService>().Model.EdataCharInputFilterType;
                            }
                        }
                        CharInputFilter = CharFilterManager.GetInstance(runningContext.Kernel).Get(charInputFilterType ?? typeof(NoneCharFilter));
                    }
                }

                // 小数舍入方式（字段级未设置时采用全局设置，全局设置的默认值为银行家舍入）
                if (!Rounding.HasValue && !Parent.IsMetaStorage && !runningContext.Kernel.Properties.ConfigurationSection.UnitTest)
                {
                    // 这里调用任何服务都会导致循环依赖，因此必须进行先决条件判断
                    // 如果是元数据相关的表，都不允许调用任何服务
                    GlobalRounding = runningContext.Service<IGlobalService>().Model.DecimalRounding;
                }

                if (!string.IsNullOrEmpty(LinkedFieldName))
                {
                    LinkedField = Parent.Fields[LinkedFieldName];
                    LinkedField.LinkedByField = this;
                }
            }
            catch(Exception ex)
            {
                throw new EntityException($"初始化{Parent.Name}.{Name}实体字段出错。", ex);
            }
        }

        /// <summary>
        /// 按当前 DataType 解析初始值，结果存入 InitialObjectValue。
        ///
        /// 字段定义的数据类型可能在 EntityField.Initialize 之后被纠正（如历史 DateTime 定义被纠正为 DateTimeOffset），
        /// 此时必须重新调用本方法，否则 InitialObjectValue 会停留在旧类型的值上（如 DateTime），
        /// 进而导致写入（驱动期望 DateTimeOffset）与生成列默认值时出错。
        /// </summary>
        /// <param name="runningContext"></param>
        internal void ReparseInitialValue(IRunningContext runningContext)
        {
            try
            {
                if (string.IsNullOrEmpty(InitialValue))
                {
                    initialObjectValue = DataType.DefaultValue;
                }
                else
                {
                    initialObjectValue = runningContext.Kernel.Plain.Deserialize(DataType.NetType, InitialValue);
                }
            }
            catch (Exception)
            {
                // 文本仍是旧类型的写法时（如历史 DateTime 值在本地时区换算后越界），
                // 退回按旧值做类型归一，保证 InitialObjectValue 的类型与当前 DataType 一致；
                // 归一失败则回落到该类型的默认值。
                initialObjectValue = initialObjectValue == null
                    ? DataType.DefaultValue
                    : DataType.Regular(initialObjectValue);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public object Regular(object value)
        {
            try
            {
                return value == null ? InitialObjectValue : DataType.Regular(value, EffectiveRounding);
            }
            catch (Exception ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Data_EntityField_FailToRegularValue, Parent.Name, Name), ex);
            }
        }

        #region 表达式

        #region 等于

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public Expression BuildEq(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            return VariableExpression.Eq(Name, data[Name]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public Expression BuildEq(string sourcePrefix, string joinPrefix, object value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return VariableExpression.Eq(new VariableName(sourcePrefix, joinPrefix, Name), value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public Expression BuildEq(string sourcePrefix, string joinPrefix, Expression value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return new EqExpression(new VariableName(sourcePrefix, joinPrefix, Name).CreateVariable(), value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Expression BuildEq(object value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            if (value.GetType().IsEnum)
            {
                return VariableExpression.Eq(new VariableName(null, null, Name), (int)value);
            }
            else
            {
                return VariableExpression.Eq(new VariableName(null, null, Name), value);
            }
        }

        #endregion

        #region 不等于

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public Expression BuildNe(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            return VariableExpression.Ne(Name, data[Name]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public Expression BuildNe(string sourcePrefix, string joinPrefix, object value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return VariableExpression.Ne(new VariableName(sourcePrefix, joinPrefix, Name), value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public Expression BuildNe(string sourcePrefix, string joinPrefix, Expression value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return new NeExpression(new VariableName(sourcePrefix, joinPrefix, Name).CreateVariable(), value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Expression BuildNe(object value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            if (value.GetType().IsEnum)
            {
                return VariableExpression.Ne(new VariableName(null, null, Name), (int)value);
            }
            else
            {
                return VariableExpression.Ne(new VariableName(null, null, Name), value);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public Expression BuildIn(params object[] values)
        {
            return BuildIn(null, null, values);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        public Expression BuildIn(string sourcePrefix, string joinPrefix, params object[] values)
        {
            object first = values.First();
            if (first.GetType().IsEnum)
            {
                int[] intValues = values.Select<object, int>(value => (int)value).ToArray();
                return new InExpression(new VariableName(sourcePrefix, joinPrefix, Name).CreateVariable(), intValues);
            }
            else
            {
                Expression[] valueExpressions = values.Select<object, Expression>(value => ValueExpression.Create(value)).ToArray();
                return new InExpression(new VariableName(sourcePrefix, joinPrefix, Name).CreateVariable(), valueExpressions);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public static EntityField Create(string name, DataType dataType)
        {
            EntityField field = new EntityField();
            field.Name = name;
            field.DataType = dataType;
            return field;
        }
    }
}