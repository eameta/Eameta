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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Data.Properties;
using Ea.Expressive;
using Ea.Text;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("29d67403-3c0e-4ed3-8288-3fb4ffb41fe2")] //0374d6290e3cd34e82883fb4ffb41fe2
    public sealed class Entity : PrimaryMetaModel, IMetaModelEasyExpressionResource, IDataItemSpecInspect
    {
        /// <summary>
        /// 主键字段
        /// </summary>
        public const string DEFAULT_FIELD_ID = "Id";

        /// <summary>
        /// 字典的整数键字段
        /// </summary>
        public const string DEFAULT_FIELD_INT_ID = "IntId";

        /// <summary>
        /// 主键来源引用单表
        /// </summary>
        public const string DEFAULT_SICITE_ID_SOURCE = "IdSource";

        /// <summary>
        /// 树形表的上级字段
        /// </summary>
        public const string DEFAULT_FIELD_PARENT_ID = "ParentId";

        /// <summary>
        /// 树形表的上级引用单表
        /// </summary>
        public const string DEFAULT_SICITE_PARENT = "Parent";

        /// <summary>
        /// 树形表的树形码字段
        /// </summary>
        public const string DEFAULT_FIELD_TREECODE = "Treecode";

        /// <summary>
        /// 树形表的子节点数字段
        /// </summary>
        public const string DEFAULT_FIELD_CHILD_COUNT = "ChildCount";

        /// <summary>
        /// 树形表的层级字段
        /// </summary>
        public const string DEFAULT_FIELD_LEVEL = "Level";

        /// <summary>
        /// 树形表的名称字段
        /// </summary>
        public const string DEFAULT_FIELD_NAME = "Name";

        /// <summary>
        /// 视图表的记录数字段
        /// </summary>
        public const string DEFAULT_FIELD_RECORD_COUNT = "RecordCount";

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @"Data\Entity";

        /// <summary>
        /// 
        /// </summary>
        const string SHORT_KEY_PREFIX = "t_";

        /// <summary>
        /// 空单级分类字典项
        /// </summary>
        public const int EMPTY_INT_CITE = 0;

        private EntityFieldCollection fields;
        private EntitySiciteCollection sicites;
        private EntityBiciteCollection bicites;
        private EntityIntCiteCollection intCites;
        private EntityChildCollection children;

        private PrivateEntityItemCollection items;

        private EntityTree tree;

        private DataItemResource dataItemResource;
        private ExpressionResource expressionResource;

        private bool initialized;

        /// <summary>
        /// 
        /// </summary>
        public Entity()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isAuto"></param>
        public Entity(bool isAuto)
        {
            IsAutoModel = isAuto;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 唯一标识（用于一些需要唯一Id的场合）
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 唯一编号（用于外部引用等，避免直接使用名字导致安全问题）
        /// </summary>
        public int Sn
        {
            get;
            set;
        }

        /// <summary>
        /// 短键（面向AI暴露，隐藏真实表名;无短键属于自动生成表，忽略;Id太长，Sn会暴露表单数量）
        /// </summary>
        public string ShortKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        internal string EnsureShortKey(Predicate<string> handler)
        {
            if (!string.IsNullOrEmpty(ShortKey))
            {
                return ShortKey;
            }

            int counter = 0;
            const int Max = 100;
            do
            {
                if (++counter > Max)
                {
                    throw new CodeException($"{counter}次生成重复的随机短键。");
                }
                ShortKey = ShortKeyGenerator.Generate(SHORT_KEY_PREFIX);
            } while (handler(ShortKey));

            return ShortKey;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityType Type
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IdFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EntityField IdField
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public bool HasIdField
        {
            get { return IdField != null; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string TokenFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 补充标志字段名集合（引用单表控件下拉/查询时，关键字检索除标志字段外再模糊匹配的短文本字段）
        /// </summary>
        public string[] ExtraTokenFieldNames
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EntityField TokenField
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IntIdFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 整数Id的空值（默认为0，即不允许为空值）
        /// </summary>
        [XmlIgnoreValue(0)]
        public int IntIdEmpty
        {
            get;
            set;
        }

        /// <summary>
        /// 整数键下限值
        /// </summary>
        [XmlIgnoreValue(1)]
        public int IntIdLowerLimit
        {
            get;
            set;
        } = 1;

        /// <summary>
        /// 整数键上限值
        /// </summary>
        [XmlIgnoreValue(int.MaxValue)]
        public int IntIdUpperLimit
        {
            get;
            set;
        } = int.MaxValue;

        /// <summary>
        /// 是否是元数据存储表，这种最底层表在初始化时不能依赖其它服务，否则会导致死循环
        /// </summary>
        [XmlIgnore]
        public bool IsMetaStorage
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="argName"></param>
        /// <param name="value"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        public bool Validate(IRunningContext runningContext, string argName, int value, bool silence)
        {
            if (IntIdEmpty == value)
            {
                if (silence)
                {
                    return false;
                }
                else
                {
                    throw new ValidatingException($"【{argName}】不能为空");
                }
            }

            if (value >= IntIdLowerLimit && value <= IntIdUpperLimit)
            {
                return true;
            }

            if (silence)
            {
                return false;
            }
            else
            {
                throw new ValidatingException($"【{argName}】的值超出字典允许范围");
            }
        }

        /// <summary>
        /// 流水号
        /// </summary>
        [XmlIgnoreValue("")]
        public string RunningNumberFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 回收流水号，运行上下文结束后释放流水号，下次重新查询
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool RunningNumberRecycling
        {
            get;
            set;
        }

        /// <summary>
        /// 作为只读常量（不可编辑且与元数据一起导出）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsConstant
        {
            get;
            set;
        }

        /// <summary>
        /// 只读例外字段集合（即导出时，例外字段的值为空）
        /// </summary>
        public string[] ConstantIgnoreFieldNames
        {
            get;
            set;
        }

        /// <summary>
        /// 是否有主键来源，为真则当前表的所有数据都引用目标表
        /// </summary>
        public bool HasIdSource
        {
            get => IdSource != null;
        }

        /// <summary>
        /// 主键来源，即当前表的所有数据都引用目标表
        /// </summary>
        public EntitySicite IdSource
        {
            get;
            private set;
        }

        /// <summary>
        /// 启用日志
        /// </summary>
        public bool? EnableLogger
        {
            get;
            set;
        }

        /// <summary>
        /// 是否启用日志记录
        /// </summary>
        /// <param name="_default"></param>
        /// <returns></returns>
        public bool IsEnableLogger(bool _default)
        {
            if (!Writable || !HasIdField)
            {
                return false;
            }

            return EnableLogger == null ? _default : EnableLogger.Value;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EntityField IntIdField
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public bool HasIntIdField
        {
            get { return IntIdField != null; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public bool HasTokenField
        {
            get { return TokenField != null; }
        }

        /// <summary>
        /// 补充标志字段（仅在已存在且为短文本字段时保留，见 <see cref="ResolveExtraTokenFields"/>）
        /// </summary>
        [XmlIgnore]
        public EntityField[] ExtraTokenFields
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否存在补充标志字段
        /// </summary>
        [XmlIgnore]
        public bool HasExtraTokenFields
        {
            get { return ExtraTokenFields != null && ExtraTokenFields.Length > 0; }
        }

        /// <summary>
        /// 是否存在版本控制字段
        /// </summary>
        [XmlIgnore]
        public bool IsUpdatingWithCheckVersion
        {
            get;
            private set;
        }

        /// <summary>
        /// 流水号字段
        /// </summary>
        [XmlIgnore]
        public EntityField RunningNumberField
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        private string RunningNumberKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public EntityRunningNumber GetRunningNumber(IRunningContext runningContext)
        {
            if (RunningNumberField == null)
            {
                throw new NotSupportedException($"Entity {Name} is not support RunningNumber.");
            }

            if (RunningNumberRecycling)
            {
                // 仅缓存在运行上下文中
                return (EntityRunningNumber)runningContext.GetObject(RunningNumberKey, () => new EntityRunningNumber(runningContext, RunningNumberField));
            }
            else
            {
                // 缓存在全局
                return (EntityRunningNumber)runningContext.Kernel.ObjectPool.EnsureGet(RunningNumberKey, () => new EntityRunningNumber(runningContext, RunningNumberField));
            }
        }

        /// <summary>
        /// 确保已填入流水号
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void EnsureRunningNumber(IRunningContext runningContext, Edata data)
        {
            if (RunningNumberField == null)
            {
                throw new NotSupportedException($"Entity {Name} is not support RunningNumber.");
            }

            if (RunningNumberField.DataType is Int64Type)
            {
                if (data.GetInt64(RunningNumberField) == 0L)
                {
                    data[RunningNumberField] = GetRunningNumber(runningContext).GetNext();
                }
            }
            else
            {
                if (data.GetInt32(RunningNumberField) == 0)
                {
                    data[RunningNumberField] = GetRunningNumber(runningContext).GetNext();
                }
            }
        }

        /// <summary>
        /// 默认数据源前缀（建议尽量用Bentity）
        /// </summary>
        public string SourcePrefix
        {
            get { return dataItemResource.GlobalName; }
        }

        /// <summary>
        /// 所属标签集合
        /// </summary>
        public string[] Tags
        {
            get;
            set;
        }

        /// <summary>
        /// 加入标签
        /// </summary>
        /// <param name="tag"></param>
        public void AddTag(string tag)
        {
            ArgumentValidation.CheckEmpty(nameof(tag), tag);
            if (Tags == null || Tags.Length == 0)
            {
                Tags = new string[] { tag };
            }
            else
            {
                if (!CUtil.Contains(Tags, tag))
                {
                    Tags = CUtil.Merge(Tags, new string[] { tag });
                }
            }
        }

        /// <summary>
        /// 删除标签
        /// </summary>
        /// <param name="tag"></param>
        public void RemoveTag(string tag)
        {
            ArgumentValidation.CheckEmpty(nameof(tag), tag);
            if (Tags == null || Tags.Length == 0)
            {
                return;
            }

            if (CUtil.Contains(Tags, tag))
            {
                Tags = CUtil.Without(Tags, tag);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        /// <returns></returns>
        public bool ContainsTag(string tag)
        {
            ArgumentValidation.CheckEmpty(nameof(tag), tag);
            return CUtil.Contains<string>(Tags, tag);
        }

        /// <summary>
        /// 
        /// </summary>
        public string Brief
        {
            get { return Name; }
        }

        /// <summary>
        /// 默认排序
        /// </summary>
        public OrderCollection DefaultOrders
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        public void AddDefaultOrders(ICriteria criteria)
        {
            OrderCollection orders = GetDefaultOrders();
            if (orders != null && orders.Count > 0)
            {
                criteria.AddOrder(orders);
            }
        }

        /// <summary>
        /// 获取默认的排序
        /// </summary>
        /// <returns></returns>
        public OrderCollection GetDefaultOrders()
        {
            if (DefaultOrders != null && DefaultOrders.Count > 0)
            {
                return DefaultOrders;
            }

            if (HasIntIdField)
            {
                return new OrderCollection(Order.Asc(IntIdField.ToExpression()), Order.Asc(IdField.ToExpression()));
            }

            if (HasIdField)
            {
                return Order.Asc(IdField.ToExpression()).ToOrders();
            }

            return GetAnyOrder()?.ToOrders();
        }

        /// <summary>
        /// 获取任意排序，用于无任何排序时，避免排序语句出错
        /// </summary>
        /// <returns></returns>
        public Order GetAnyOrder()
        {
            if (HasIdField)
            {
                return Order.Desc(IdField.ToExpression());
            }

            if (DefaultOrders != null && DefaultOrders.Count > 0)
            {
                return DefaultOrders[0];
            }

            // 任一支持排序的字段
            foreach (EntityField field in Fields)
            {
                if (!field.IsLob)
                {
                    return Order.Asc(field.ToExpression());
                }
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityFieldCollection Fields
        {
            get { return fields ??= new EntityFieldCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntitySiciteCollection Sicites
        {
            get { return sicites ??= new EntitySiciteCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityBiciteCollection Bicites
        {
            get { return bicites ??= new EntityBiciteCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityIntCiteCollection IntCites
        {
            get { return intCites ??= new EntityIntCiteCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityChildCollection Children
        {
            get { return children ??= new EntityChildCollection(this); }
        }

        /// <summary>
        /// 实体项集合（包括字段、引用单表、引用多表、引用字典、子表）
        /// </summary>
        [XmlIgnore]
        internal PrivateEntityItemCollection Items
        {
            get { return items ??= new PrivateEntityItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityItem"></param>
        public void AddItem(EntityItem entityItem)
        {
            ArgumentValidation.CheckNull(nameof(entityItem), entityItem);

            if (entityItem is EntityField field)
            {
                Fields.Add(field);
            }
            else if (entityItem is EntitySicite)
            {
                Sicites.Add((EntitySicite)entityItem);
            }
            else if (entityItem is EntityBicite)
            {
                Bicites.Add((EntityBicite)entityItem);
            }
            else if (entityItem is EntityIntCite)
            {
                IntCites.Add((EntityIntCite)entityItem);
            }
            else if (entityItem is EntityChild)
            {
                Children.Add((EntityChild)entityItem);
            }
            else
            {
                throw new NotSupportedException(entityItem.GetType().FullName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public bool ContainsItem(string itemName)
        {
            ArgumentValidation.CheckNull(nameof(itemName), itemName);
            return Items.Contains(itemName);
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityTree Tree
        {
            get { return tree; }
            set
            {
                tree = value;
                if (value != null)
                {
                    value.Parent = this;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsTree()
        {
            return tree != null;
        }

        /// <summary>
        /// 可写入
        /// </summary>
        public bool Writable
        {
            get;
            set;
        }

        /// <summary>
        /// 视图主表名
        /// </summary>
        public string ViewPrimaryEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 视图主表条件
        /// </summary>
        public Expression ViewPrimaryCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsView
        {
            get { return !String.IsNullOrEmpty(ViewPrimaryEntityName); }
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
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        /// <summary>
        /// 
        /// </summary>
        protected override bool IsDynamicExpressionResource => false;

        #region 架构同步相关属性

        /// <summary>
        /// 待删除数据列名集合（这些字段已在定义中删除，但尚未从物理表中删除对应列）
        /// </summary>
        [XmlIgnore]
        public string[] DeletingColumnNames
        {
            get;
            internal set;
        }

        /// <summary>
        /// 待新增字段名集合
        /// </summary>
        [XmlIgnore]
        public string[] AddingFieldNames
        {
            get;
            internal set;
        }

        /// <summary>
        /// 待变更字段名集合
        /// </summary>
        [XmlIgnore]
        public string[] AlteringFieldNames
        {
            get;
            internal set;
        }

        /// <summary>
        /// 架构是否不一致（即定义表是否与物理表结构是否不相等）
        /// </summary>
        [XmlIgnore]
        public bool IsSchemaInequality
        {
            get;
            internal set;
        }

        /// <summary>
        /// 架构是否存在有损型不一致
        /// </summary>
        public bool IsSchemaLossInequality
        {
            get { return DeletingColumnNames != null && DeletingColumnNames.Length > 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSchemaDiffDescription()
        {
            StringBuilder builder = new StringBuilder();

            if (AddingFieldNames != null && AddingFieldNames.Length > 0)
            {
                builder.AppendFormat("待新增字段: {0}; ", CUtil.Join(AddingFieldNames, ","));
            }

            if (AlteringFieldNames != null && AlteringFieldNames.Length > 0)
            {
                builder.AppendFormat("有更改字段: {0}; ", CUtil.Join(AlteringFieldNames, ","));
            }

            if (DeletingColumnNames != null && DeletingColumnNames.Length > 0)
            {
                builder.AppendFormat("待删除列: {0}; ", CUtil.Join(DeletingColumnNames, ","));
            }

            if (builder.Length > 2)
            {
                builder.Length -= 2;
            }

            return builder.ToString();
        }

        #endregion

        #region 初始化及后初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            Initialize(runningContext, entityConfigurator);
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal void Initialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(entityConfigurator);
#endif

            if (initialized)
            {
                return;
            }

            try
            {
                initialized = true;

                // 初始化表达式资源（当前表）
                dataItemResource = DataItemResource.Create<Edata>(false, Id, string.Empty, string.Empty)
                    .AddSpecs(this).AddDisplayName((_) => Resources.TypeRes_Ea_Data_Entity_DataItemResource);
                expressionResource = new ExpressionResource(base.ExpressionResource);
                expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));
                expressionResource.Queriables.Set(dataItemResource.GlobalName);

                foreach (EntityField field in Fields)
                {
                    field.Initialize(runningContext, entityConfigurator);
                    if(!IsUpdatingWithCheckVersion && field.IsUpdatingWithCheckVersion)
                    {
                        IsUpdatingWithCheckVersion = true;
                    }
                }

                if (!String.IsNullOrEmpty(IdFieldName))
                {
                    IdField = Fields[IdFieldName];
                }
                if (!String.IsNullOrEmpty(TokenFieldName))
                {
                    TokenField = Fields[TokenFieldName];
                }
                ResolveExtraTokenFields();
                if (!String.IsNullOrEmpty(IntIdFieldName))
                {
                    IntIdField = Fields[IntIdFieldName];
                    IntIdField.Unique = true;
                }
                if (!string.IsNullOrEmpty(RunningNumberFieldName))
                {
                    RunningNumberField = Fields[RunningNumberFieldName];
                    RunningNumberKey = $"{MetaPath}:RunningNumber";
                }

                foreach (EntitySicite sicite in Sicites)
                {
                    sicite.Initialize(runningContext, entityConfigurator);
                }

                foreach (EntityIntCite intCite in IntCites)
                {
                    intCite.Initialize(runningContext, entityConfigurator);
                }

                foreach (EntityBicite bicite in Bicites)
                {
                    bicite.Initialize(runningContext, entityConfigurator);
                }

                foreach (EntityChild child in Children)
                {
                    child.Initialize(runningContext, entityConfigurator);
                }

                // 树形表
                if (tree != null)
                {
                    tree.Initialize(runningContext, entityConfigurator);
                }

                // 主键来源
                if (Type == EntityType.Table && HasIdField)
                {
                    IdSource = Sicites.FirstOrDefault(sicite => sicite.LocalIdFieldName == IdFieldName);
                }

                // 验证字段空值和范围
                if (IntIdField != null)
                {
                    if (IntIdLowerLimit > IntIdUpperLimit)
                    {
                        throw new EntityException("整数键下限不能大于上限。");
                    }

                    if (IntIdEmpty >= IntIdLowerLimit && IntIdEmpty <= IntIdUpperLimit)
                    {
                        throw new EntityException("整数键空值应在取值范围之外（及不能处于上下限之间）。");
                    }
                }
                HasAggregation = Fields.CheckAggregation();

                if (string.IsNullOrEmpty(ShortKey) && !IsAutoModel)
                {
                    SetIncorrect("ShortKey为空");
                }
            }
            catch(Exception)
            {
                initialized = false;
                throw;
            }
        }

        /// <summary>
        /// 解析补充标志字段：只保留确实存在且为短文本的字段，并跳过与标志字段重复的项
        /// </summary>
        internal void ResolveExtraTokenFields()
        {
            if (ExtraTokenFieldNames == null || ExtraTokenFieldNames.Length == 0)
            {
                ExtraTokenFields = null;
                return;
            }

            List<EntityField> fields = new List<EntityField>(ExtraTokenFieldNames.Length);
            foreach (string fieldName in ExtraTokenFieldNames)
            {
                if (string.IsNullOrEmpty(fieldName) || fieldName == TokenFieldName)
                {
                    continue;
                }
                if (!Fields.TryGet(fieldName, out EntityField field))
                {
                    // 历史元数据或手工编辑可能残留已删除的字段名，忽略而不是让整张实体加载失败
                    continue;
                }
                if (!(field.DataType is StringType))
                {
                    // 关键字检索按 LIKE 匹配，只有文本字段可用
                    continue;
                }
                if (!fields.Exists(item => item.Name == fieldName))
                {
                    fields.Add(field);
                }
            }

            ExtraTokenFields = fields.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal void PostInitialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
            foreach (EntityItem item in Items)
            {
                item.PostInitialize(runningContext, entityConfigurator);
            }
        }

        #endregion

        /// <summary>
        /// 修正短键为空的问题
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override bool Correct(IRunningContext runningContext)
        {
            bool result = base.Correct(runningContext);
            if (string.IsNullOrEmpty(ShortKey))
            {
                ShortKey = EnsureShortKey(shortKey => runningContext.Service<IEntityService>().ContainsShortKey(shortKey));
                result = true;
            }
            return result;
        }

        /// <summary>
        /// 验证数据的有效性
        /// </summary>
        public void Validate()
        {
            if (!ArgumentValidation.IsVariableName(Name))
            {
                throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Data_Entity_InvalidName, Name));
            }
        }

        /// <summary>
        /// 转换为<see cref="SimpleTableDefine"/>，方便序列化传输。
        /// </summary>
        /// <returns></returns>
        public SimpleTableDefine ToSimpleTableDefine()
        {
            SimpleTableDefine define = new SimpleTableDefine();
            foreach(EntityField field in Fields)
            {
                define.Add(new SimpleTableField(field.Name, field.DataType.NetType));
            }
            return define;
        }

        #region 实体成员项相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public EntityItem GetItem(string itemName)
        {
            ArgumentValidation.CheckNull(nameof(itemName), itemName);
            return Items[itemName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemName"></param>
        public void RemoveItem(string itemName)
        {
            ArgumentValidation.CheckNull(nameof(itemName), itemName);
            EntityItem item = Items[itemName];
            if (item is EntityField)
            {
                Fields.Remove(itemName);
                if (IdFieldName == itemName)
                {
                    IdFieldName = null;
                }
                if (IntIdFieldName == itemName)
                {
                    IntIdFieldName = null;
                }
                if (TokenFieldName == itemName)
                {
                    TokenFieldName = null;
                }
                if (ExtraTokenFieldNames != null && ExtraTokenFieldNames.Contains(itemName))
                {
                    ExtraTokenFieldNames = ExtraTokenFieldNames.Where(name => name != itemName).ToArray();
                }
                if (ExtraTokenFields != null && ExtraTokenFields.Any(field => field.Name == itemName))
                {
                    ExtraTokenFields = ExtraTokenFields.Where(field => field.Name != itemName).ToArray();
                }
            }
            else if (item is EntitySicite)
            {
                Sicites.Remove(itemName);
            }
            else if (item is EntityIntCite)
            {
                IntCites.Remove(itemName);
            }
            else if (item is EntityBicite)
            {
                Bicites.Remove(itemName);
            }
            else if (item is EntityChild)
            {
                Children.Remove(itemName);
            }
        }

        #region 实体成员集合

        /// <summary>
        /// 实体成员集合
        /// </summary>
        internal sealed class PrivateEntityItemCollection : EntityItemCollection<EntityItem>
        {
            /// <summary>
            /// 实体成员集合
            /// </summary>
            /// <param name="owner"></param>
            public PrivateEntityItemCollection(Entity owner) : base(owner, true)
            {
            }
        }

        #endregion

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IList<JoinSequence> GetUsualPostiveJoinSequences(IRunningContext runningContext)
        {
            List<JoinSequence> sequences = new List<JoinSequence>();
            sequences.Add(new JoinSequence(this));
            foreach(EntitySicite sicite in Sicites)
            {
                sequences.Add(sicite.CreatePositiveJoinSegment().ToSequence());
            }
            return sequences;
        }

        /// <summary>
        /// 实体表是否含有任何指向目标表的Id引用模型
        /// </summary>
        /// <param name="citeTargetEntityName"></param>
        /// <returns></returns>
        public bool HasAnyIdCiteTo(string citeTargetEntityName)
        {
            foreach (EntitySicite sicite in Sicites)
            {
              if (sicite.TargetEntityName == citeTargetEntityName)
              {
                  return true;
              }
            }

            foreach(EntityBicite bicite in Bicites)
            {
                if (bicite.Items.Contains(citeTargetEntityName))
                {
                    return true;
                }
            }

            return false;
        }

        #region 流水号

        //

        #endregion

        #region 模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnDeleted(IRunningContext runningContext)
        {
            base.OnDeleted(runningContext);
            if (Type == EntityType.Table)
            {
                SchemaUtil.DeleteTable(runningContext, this);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetting(IRunningContext runningContext)
        {
            base.OnSetting(runningContext);
            Tags = runningContext.Service<IEntityService>().Configurator.TagManager.GetFull(Tags);
            if (Tree != null)
            {
                Tree.OnSetting(runningContext);
            }
        }

        #region IMetaModelEasyExpressionResource 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="globalName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        bool IMetaModelEasyExpressionResource.TryGetDataItemResource(string globalName, out DataItemResource value)
        {
            return dataItemResource.IsEquals(globalName, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<DataItemResource> IMetaModelEasyExpressionResource.GetDataItemResourceEnumerator()
        {
            return dataItemResource.CreateEnumerator();
        }

        #endregion

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        string IDataItemSpecInspect.Inspect(IRunningContext runningContext, DataItemResource dataItemResource)
        {
            return Name;
        }
    }
}