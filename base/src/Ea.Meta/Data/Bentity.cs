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
using System.Runtime.InteropServices;
using Ea.Collections;
using Ea.Json;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;
using System.Text;
using Ea.Expressive;
using Ea.Authentication;
using Ea.Data.Operational;
using System.Reflection;
using System.IO;
using System.Text.Json;

namespace Ea.Data
{
    /// <summary>
    /// 表
    /// </summary>
    [MetaModelRequires(typeof (Module), typeof (Entity))]
    [XmlSerializable]
    [GuidAttribute("c9d37403-79cf-46b5-8cb4-e0ff0c4b2d91")] //0374d3c9cf79b5468cb4e0ff0c4b2d91
    public sealed class Bentity : PrimaryMetaModelWithDisplayNameCombIdentified, IMetaModelIsogenies, IPrimaryMetaModelClone, IDataItemSpecInspect, IMetaModelEasyExpressionResource, IByModule
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @"Data\Bentity";

        /// <summary>
        /// 
        /// </summary>
        public const string PROPERTY_FIELDS_COUNT = nameof(Fields) + Formatter.DOT + nameof(BfieldCollection.Count);

        private Module module;
        private string entityName;
        private Entity entity;

        private BfieldCollection fields;

        private IdBfield idBfield;
        private IntIdBfield intIdBfield;
        private Bfield tokenBfield;
        private AbstractSiciteBfield parentBfield;
        private int rightFieldCount;

        private AbstractSiciteBfield treeParentBfield;

        private DataItemResource dataItemResource;
        private ExpressionResource dynamicExpressionResource;

        /// <summary>
        /// 
        /// </summary>
        public Bentity()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        public Bentity(Entity entity)
        {
            this.entity = entity;
            entityName = entity.Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isAuto"></param>
        public Bentity(bool isAuto)
        {
            IsAutoModel = isAuto;
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityType Type
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ModuleId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Module Module
        {
            get { return module; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
            set
            {
                entityName = value;
                ClearMetaPath();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Entity Entity
        {
            get
            {
                if (entity == null)
                {
                    throw new EaException($"Bentity \"{entityName}\" hasn't initialized.");
                }
                return entity;
            }
        }

        /// <summary>
        /// 作为只读常量（不可编辑且与元数据一起导出）
        /// </summary>
        [XmlIgnore]
        public bool IsConstant
        {
            get => Entity.IsConstant;
        }

        #region 标记删除

        /// <summary>
        /// 标记删除字段
        /// </summary>
        public string DeleteFlagBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 标记删除字段
        /// </summary>
        public AbstractBooleanBfield DeleteFlagBfield
        {
            get;
            private set;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public BfieldCollection Fields
        {
            get { return fields ??= new BfieldCollection(this); }
        }

        /// <summary>
        /// 主键字段
        /// </summary>
        public IdBfield IdBfield
        {
            get { return idBfield; }
        }

        #region 字典表的属性及方法

        /// <summary>
        /// 整数键字段
        /// </summary>
        public IntIdBfield IntIdBfield
        {
            get { return intIdBfield; }
        }

        /// <summary>
        /// 分组字段名（字典表分组）
        /// </summary>
        public string GroupBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 分组字段（字典表分组）
        /// </summary>
        [XmlIgnore]
        public Bfield GroupBfield
        {
            get;
            private set;
        }

        #endregion

        /// <summary>
        /// 标志字段
        /// </summary>
        public Bfield TokenBfield
        {
            get { return tokenBfield; }
        }

        #region 子表相关属性及方法

        /// <summary>
        /// 主表
        /// </summary>
        public Bentity Parent
        {
            get => parentBfield?.TargetBentity;
        }

        /// <summary>
        /// 子表的所属主表字段
        /// </summary>
        public AbstractSiciteBfield ParentBfield
        {
            get { return parentBfield; }
        }

        /// <summary>
        /// 本表是否为子表
        /// </summary>
        public bool IsChild
        {
            get { return ParentBfield != null; }
        }

        /// <summary>
        /// 获取该子表在父表上对应的子表字段（AbstractChildBfield），非子表时返回 null
        /// </summary>
        /// <returns></returns>
        public AbstractChildBfield GetChildBfield()
        {
            if (!IsChild)
            {
                return null;
            }

            foreach (AbstractChildBfield childBfield in ParentBfield.TargetBentity.GetFields<AbstractChildBfield>())
            {
                if (childBfield.ChildBentity == this)
                {
                    return childBfield;
                }
            }
            return null;
        }

        /// <summary>
        /// 删除先决条件（仅用于子表编辑时）
        /// </summary>
        public Expression DeletingPrecondition
        {
            get;
            set;
        }

        #endregion

        #region 树形表相关属性及方法

        /// <summary>
        /// 树形表的上级字段
        /// </summary>
        public AbstractSiciteBfield TreeParentBfield
        {
            get { return treeParentBfield; }
        }

        #endregion

        /// <summary>
        /// 启用授权字段数
        /// </summary>
        public int RightFieldCount
        {
            get { return rightFieldCount; }
        }

        /// <summary>
        /// 动态编辑性的字段数
        /// </summary>
        public int DynamicEditingFieldCount
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否支持统计总记录数（用于批量查询）
        /// </summary>
        /// <remarks>海量数据表不建议返回总记录数</remarks>
        public bool IsSupportTotalCount
        {
            get;
            set;
        } = true;

        #region 内存表模式，可将表缓存于内存中，方便随时读取

        /// <summary>
        /// 是否启用内存表模式（频繁更新的表或大数据量的表，都不应该启用内存表模式）
        /// </summary>
        /// <remarks>
        /// 可以用GetInMemoryData(Sn, Id)获取Edata，任何更新都会自动同步更新内存中的数据。
        /// 可以设置有效期字段，到期后触发动作集来更新（考虑有多个AccessToken的情况，比如微信的JsTicket和AccessToken）
        /// </remarks>
        public bool EnableInMemory
        {
            get;
            set;
        }

        #endregion

        #region 无操作查询

        /// <summary>
        /// 无操作查询模式
        /// </summary>
        public NonoperationInquiryMode NonoperationInquiry
        {
            get;
            set;
        } = NonoperationInquiryMode.Id & NonoperationInquiryMode.Token;

        /// <summary>
        /// 指定实体字段是否包含在无操作模式中
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public bool IsFieldInNonoperationInquiry(string fieldName)
        {
            if ((NonoperationInquiry & NonoperationInquiryMode.AllFields) > 0)
            {
                return true;
            }

            if ((NonoperationInquiry & NonoperationInquiryMode.Token) > 0)
            {
                if (Entity.TokenFieldName == fieldName)
                {
                    return true;
                }
            }

            if ((NonoperationInquiry & NonoperationInquiryMode.Id) > 0)
            {
                if (Entity.IdFieldName == fieldName)
                {
                    return true;
                }
                if (Entity.IntIdFieldName == fieldName)
                {
                    return true;
                }
            }

            return false;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public Bfield Get(string bfieldName)
        {
            return Fields.Get(bfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public T Get<T>(string bfieldName) where T : Bfield
        {
            return Fields.Get<T>(bfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public List<T> GetFields<T>() where T : Bfield
        {
            List<T> list = new List<T>();
            foreach (Bfield item in Fields)
            {
                if (item is T)
                {
                    list.Add((T) item);
                }
            }
            return list;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<Bfield> GetFields(Type type)
        {
            List<Bfield> list = new List<Bfield>();
            foreach (Bfield item in Fields)
            {
                if (type.IsAssignableFrom(item.GetType()))
                {
                    list.Add(item);
                }
            }
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SourcePrefix
        {
            get => dataItemResource.GlobalName;
        }

        /// <summary>
        /// 获取动态表达式资源（包含动态表达式资源，如：当前人员）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ExpressionResource GetDynamicExpressionResource(IRunningContext runningContext)
        {
            return dynamicExpressionResource ??= CreateDynamicExpressionResource(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private ExpressionResource CreateDynamicExpressionResource(IRunningContext runningContext)
        {
            ExpressionResource der = new ExpressionResource(ExpressionResource);
            der.Providers.Add(new IdentityExpressionResourceProvider().Initialize(runningContext));
            return der;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            BentityConfigurator bentityConfigurator = runningContext.Service<IBentityService>().Configurator;
            Duality<Func<string, Entity>, BentityConfigurator> duality = new Duality<Func<string, Entity>, BentityConfigurator>(entityConfigurator.Get, bentityConfigurator);
            Initialize(runningContext, duality.One, duality.Two);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        /// <param name="entityProvider"></param>
        internal void Initialize(IRunningContext runningContext, Func<string, Entity> entityProvider, BentityConfigurator configurator)
        {
            base.Initialize(runningContext);

            entity = entityProvider(entityName);

            // 所属模块
            if (!runningContext.Service<IModuleService>().TryGet(ModuleId, out module))
            {
                module = Module.Unknow;
            }

            foreach (Bfield bfield in Fields)
            {
                bfield.Initialize(runningContext, configurator);
            }

            // 设置标识和整数标识字段的缺省显示名
            if (entity.HasIdField)
            {
                if (Fields.TryGet(Entity.DEFAULT_FIELD_ID, out idBfield))
                {
                    idBfield.DisplayName.AddCandidate(new ObjectMultilingualText(UsualBfield.Id));
                }
            }
            if (entity.HasIntIdField)
            {
                if (Fields.TryGet(Entity.DEFAULT_FIELD_INT_ID, out intIdBfield))
                {
                    intIdBfield.DisplayName.AddCandidate(new ObjectMultilingualText(UsualBfield.IntId));
                }
            }
            if (entity.HasTokenField)
            {
                if (Fields.TryGet(Entity.DEFAULT_FIELD_NAME, out tokenBfield))
                {
                    tokenBfield.DisplayName.AddCandidate(new ObjectMultilingualText(UsualBfield.Name));
                }
            }

            if (!string.IsNullOrEmpty(DeleteFlagBfieldName))
            {
                if (Fields.TryGet(DeleteFlagBfieldName, out AbstractBooleanBfield deleteFlagBfield))
                {
                    DeleteFlagBfield = deleteFlagBfield;
                }
                else
                {
                    Logger.Error(this, $"Cannot found {nameof(DeleteFlagBfield)}: {DeleteFlagBfieldName}.");
                }
            }

            // 树形表字段的缺省显示名
            if (entity.Tree != null)
            {
                if (Fields.TryGet(Entity.DEFAULT_SICITE_PARENT, out treeParentBfield))
                {
                    treeParentBfield.DisplayName.AddCandidate(new ObjectMultilingualText(UsualBfield.Parent));
                }

                TextBfield treecode;
                if (Fields.TryGet(Entity.DEFAULT_FIELD_TREECODE, out treecode))
                {
                    treecode.DisplayName.AddCandidate(new ObjectMultilingualText(UsualBfield.Treecode));
                }

                Int32Bfield childCount;
                if (Fields.TryGet(Entity.DEFAULT_FIELD_CHILD_COUNT, out childCount))
                {
                    childCount.DisplayName.AddCandidate(new ObjectMultilingualText(UsualBfield.ChildCount));
                }

                Int32Bfield level;
                if (Fields.TryGet(Entity.DEFAULT_FIELD_LEVEL, out level))
                {
                    level.DisplayName.AddCandidate(new ObjectMultilingualText(UsualBfield.Level));
                }
            }

            // 分析子表中的引用主表字段
            foreach (EntityChild entityChild in Entity.Children)
            {
                Bentity childBentity = configurator.Get(entityChild.ChildEntityName);
                foreach (Bfield childBentityBfield in childBentity.Fields)
                {
                    AbstractSiciteBfield childBentitySiciteBfield = childBentityBfield as AbstractSiciteBfield;
                    if (childBentitySiciteBfield != null && childBentitySiciteBfield.EntityCiteName == entityChild.ChildSiciteName)
                    {
                        childBentity.parentBfield = childBentitySiciteBfield;
                    }
                }
            }

            // 分组字段
            if (!string.IsNullOrEmpty(GroupBfieldName))
            {
                GroupBfield = Get(GroupBfieldName);
            }

            // 字段后初始化
            rightFieldCount = 0;
            int editingDynamicFieldCount = 0;
            foreach (Bfield bfield in Fields)
            {
                bfield.PostInitialize(runningContext, configurator);
                if (bfield.IsIndependentRight())
                {
                    rightFieldCount++;
                }
                if (bfield.HasEditingDynamicCondition())
                {
                    editingDynamicFieldCount++;
                }
            }
            DynamicEditingFieldCount = editingDynamicFieldCount;

            // 表达式资源
            dataItemResource = DataItemResource.Create<Edata>(false, Entity.Id, string.Empty, string.Empty)
                .AddSpecs(this).AddDisplayName(DisplayName);
            ExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));
            ExpressionResource.Queriables.Set(dataItemResource.GlobalName);
        }

        /// <summary>
        /// 默认不包含动态表达式资源，因为动态资源依赖表服务，会导致服务循环依赖
        /// </summary>
        protected override bool IsDynamicExpressionResource => false;

        #endregion

        #region 特殊克隆接口

        /// <summary>
        /// 特殊克隆接口
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IPrimaryMetaModel IPrimaryMetaModelClone.Clone(IRunningContext runningContext)
        {
            Bentity clone = XmlUtil.Clone(runningContext.Kernel, this);
            clone.parentBfield = parentBfield;
            clone.Initialize(runningContext);
            return clone;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override IMetaModel ToDesigning(IRunningContext runningContext)
        {
            Bentity designing = (Bentity)base.ToDesigning(runningContext);

            if (parentBfield != null)
            {
                designing.parentBfield = parentBfield;
                designing.Initialize(runningContext);
            }

            return designing;
        }

        #endregion

        /// <summary>
        /// 验证原模型的有效性
        /// </summary>
        public void ValidateMetaModel()
        {
            if (Id == Comb.Empty)
            {
                throw new ArgumentNullException();
            }

            if (string.IsNullOrEmpty(entityName))
            {
                throw new ArgumentNullException();
            }
        }

        /// <summary>
        /// 创建客户端选项（屏蔽敏感设计信息，如：字段名、表名等）
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public JsonObject CreateClientOptions(Kernel kernel)
        {
            JsonObject json = JsonUtil.Serialize(kernel, true, this);
            json.AddValue(nameof(Entity.Sn), Entity.Sn);

            if (Fields.Count > 0)
            {
                JsonArray fieldJsons = json.Get<JsonArray>(nameof(Fields));
                json.Remove(nameof(Fields));

                JsonObject fieldJsonMap = new JsonObject();
                json.Add(nameof(Fields), fieldJsonMap);
                foreach (JsonObject fieldJson in fieldJsons)
                {
                    Bfield bfield = Fields.Get(fieldJson.GetValue<string>(nameof(Bfield.Name)));
                    bfield.ProcessClientOptionsImpl(fieldJson);
                    fieldJsonMap.Add(Plain.Serialize(bfield.Id), fieldJson);
                }
            }

            return json;
        }

        #region 数据处理

        /// <summary>
        /// 创建新数据，填入数据Id和初始值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creatingInIsland">是否在数据岛中同步创建新数据</param>
        /// <returns></returns>
        public Edata CreateNew(IRunningContext runningContext, bool creatingInIsland = false)
        {
            return CreateNew(runningContext, Entity.HasIdField ? Comb.NewComb() : Comb.Empty, creatingInIsland);
        }

        /// <summary>
        /// 创建新数据，填入数据Id和初始值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="creatingInIsland">是否在数据岛中同步创建新数据</param>
        /// <param name="initials">存放初始值的数据岛</param>
        /// <returns></returns>
        /// <remarks>
        /// 如果需要执行数据保存命令，请务必在数据岛中同步创建数据，否则在执行命令时会报数据岛找不到数据的错误。
        /// </remarks>
        public Edata CreateNew(IRunningContext runningContext, Comb id, bool creatingInIsland = false, IDataIsland initials = null)
        {
            Edata data = new Edata(Entity);
            if (Entity.HasIdField)
            {
                data.SetId(id);
            }
            FillInitialValue(runningContext, data, initials);
            if (Entity.HasIdField && creatingInIsland)
            {
                IDataIsland island = runningContext.EnsureDataIsland();
                island.Create(data.DataKey);
                island.Set(data.DataKey, data.Diff());
            }
            return data;
        }

        /// <summary>
        /// 填充初始值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="initials">存放初始值的数据岛</param>
        public void FillInitialValue(IRunningContext runningContext, Edata data, IDataIsland initials = null)
        {
            // 继承输入数据岛中同一条数据的不可输入字段（如联动模型目标引用字段）：
            // AddOperation 新建数据岛时只按操作可写范围从输入岛复制，不可输入字段若不在此处继承会退回默认值（如引用全空）
            CopyUninputableInitialValues(runningContext, data, initials);

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, GetDynamicExpressionResource(runningContext));
            expressionContext.VariableSources.Set(SourcePrefix, data);

            if (Entity.RunningNumberField != null)
            {
                Entity.EnsureRunningNumber(runningContext, data);
            }

            foreach (Bfield bfield in Fields)
            {
                bfield.FillInitialValueInternal(runningContext, expressionContext, data, initials);
            }
        }

        /// <summary>
        /// 从输入数据岛继承不可输入字段的初始值
        /// <para>
        /// 仅处理标记为不可输入的平台托管字段（如联动模型目标引用、线索目标、公式/冗余/与主表同步等），
        /// 可输入字段仍由编辑操作按可写字段范围从输入岛筛选复制，避免绕开操作的字段边界。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="initials">存放初始值的数据岛</param>
        private void CopyUninputableInitialValues(IRunningContext runningContext, Edata data, IDataIsland initials)
        {
            if (initials == null || !Entity.HasIdField || data.Id.IsEmpty)
            {
                return;
            }

            DataIslandData initialData;
            if (!initials.TryGet(data.DataKey, out initialData))
            {
                return;
            }

            foreach (Bfield bfield in Fields)
            {
                if (bfield.GetIsInputable(runningContext) || bfield.EntityFields == null)
                {
                    continue;
                }

                foreach (EntityField entityField in bfield.EntityFields)
                {
                    object value = initialData[entityField.Name];
                    if (value != null)
                    {
                        data[entityField.Name] = value;
                    }
                }
            }
        }

        /// <summary>
        /// 新增保存前填充值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void FillOnAdd(IRunningContext runningContext, Edata data)
        {
            foreach (Bfield bfield in Fields)
            {
                bfield.FillOnAddInternal(runningContext, data);
            }
        }

        /// <summary>
        /// 修改保存前填充值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void FillOnModify(IRunningContext runningContext, Edata data)
        {
            foreach (Bfield bfield in Fields)
            {
                bfield.FillOnModifyInternal(runningContext, data);
            }
        }

        #endregion

        #region 重算公式

        /// <summary>
        /// 计算（重算）全部公式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void CalculateFormulas(IRunningContext runningContext, Edata data)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(string.Empty, data);
            foreach (AbstractNativeBfield bfield in GetFields<AbstractNativeBfield>())
            {
                if (bfield.Formula == null || bfield.Formula.IsEmpty)
                {
                    continue;
                }

                if (bfield.Formula.Precondition == null || bfield.Formula.Precondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    object value = bfield.Formula.Expression.Evaluate(runningContext, expressionContext, typeof(object));
                    bfield.SetValue(data, value);
                }
            }
        }

        #endregion

        #region 重算子表同步主表

        /// <summary>
        /// 重算子表同步主表
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void CalculateBfieldSameAses(IRunningContext runningContext, Edata data)
        {
            DataKey parentKey = data.GetDataKey(ParentBfield.EntitySicite);
            if (parentKey.IsEmpty)
            {
                return;
            }
            Edata parentData = Inquiry.Get(runningContext, parentKey);

            foreach(AbstractNativeBfield bfield in GetFields<AbstractNativeBfield>())
            {
                if (bfield.HasSameAsParentBfield(runningContext))
                {
                    IList<EntityField> sourceFields = bfield.GetSameAsParentBfield(runningContext).EntityFields;
                    IList<EntityField> targetFields = bfield.EntityFields;
                    for (int i = 0; i < sourceFields.Count; i++)
                    {
                        data[targetFields[i].Name] = parentData[sourceFields[i].Name];
                    }
                }
            }
        }

        #endregion

        #region 验证

        /// <summary>
        /// 验证
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        public bool Validate(IRunningContext runningContext, Edata data, bool silence)
        {
            foreach(Bfield bfield in Fields)
            {
                // 修改数据时，仅当字段变化时才进行验证
                if (data.Status == DataStatus.Existing && !data.IsUpdated(bfield.EntityFields))
                {
                    continue;
                }

                if (!bfield.Validate(runningContext, data, silence))
                {
                    if (silence)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        #endregion

        #region IMetaModelIsogenies

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<IMetaModel> IMetaModelIsogenies.GetIsogenies()
        {
            return new IMetaModel[] { Entity };
        }

        #endregion

        #region IPrimaryMetaModel

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        Comb IByModule.GetModuleId(IRunningContext runningContext)
        {
            return Module == null ? Module.Unknow.Id : Module.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnDeleted(IRunningContext runningContext)
        {
            base.OnDeleted(runningContext);
            runningContext.Execute(MetaUtil.CreateDeleteCommand(Entity));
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

            // 分析表之间的关联关系
            string targetEntityName = null;
            if (targetModel is Bentity targetBentity)
            {
                targetEntityName = targetBentity.EntityName;
            }
            else if (targetModel is Entity targetEntity)
            {
                targetEntityName = targetEntity.Name;
            }
            if (targetEntityName != null)
            {
                foreach (AbstractCiteBfield citeBfield in GetFields<AbstractCiteBfield>())
                {
                    if (citeBfield is AbstractSiciteBfield siciteBfield)
                    {
                        if (siciteBfield.EntitySicite.TargetEntityName == targetEntityName)
                        {
                            // 依赖由该引用字段持有
                            return (MetaModelDependentLevel.Strong, citeBfield);
                        }
                    }
                    else if (citeBfield is IntCiteBfield intCiteBfield)
                    {
                        if (intCiteBfield.EntityIntCite.TargetEntityName == targetEntityName)
                        {
                            // 依赖由该引用字段持有
                            return (MetaModelDependentLevel.Strong, citeBfield);
                        }
                    }
                    else
                    {
                        EntityBicite entityBicite = ((AbstractBiciteBfield)citeBfield).EntityBicite;
                        if (entityBicite.Items.TryGet(targetEntityName, out EntityBiciteItem entityBiciteItem) && !entityBiciteItem.FromTag)
                        {
                            // 直接指定的关联表为可断开关系，因为可以删除
                            // 如果是通过标签关联的，就不算是依赖关系
                            // 依赖由该引用字段持有
                            return (MetaModelDependentLevel.Breakable, citeBfield);
                        }
                    }
                }
            }

            if (MetaUtil.IsSameKey(targetModel, Module))
            {
                return (MaxDependentLevel(level, MetaModelDependentLevel.Breakable), this);
            }

            return (MetaModelDependentLevel.None, this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return $"{base.InnerGetDesigningDisplayName(runningContext)}({EntityName})";
        }

        #endregion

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

        #region 设计辅助

        /// <summary>
        /// 实体字段友好显示
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityIndex"></param>
        /// <returns></returns>
        public string GetFriendlyDisplayName(IRunningContext runningContext, EntityIndex entityIndex)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entityIndex), entityIndex);

            List<string> fieldDisplayNames = new List<string>();
            foreach(EntityIndexField indexField in entityIndex.Fields)
            {
                fieldDisplayNames.Add(GetFriendlyDisplayName(runningContext, indexField));
            }

            if (entityIndex.Includes != null && entityIndex.Includes.Length > 0)
            {
                foreach (string include in entityIndex.Includes)
                {
                    fieldDisplayNames.Add(include + " *");
                }
            }

            StringBuilder builder = new StringBuilder();
            builder.Append("(").Append(CUtil.Join(fieldDisplayNames, Formatter.COMMA_SPACE)).Append(")");

            return builder.ToString();
        }

        /// <summary>
        /// 索引字段友好显示
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityIndex"></param>
        /// <returns></returns>
        public string GetFriendlyDisplayName(IRunningContext runningContext, EntityIndexField entityIndexField)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entityIndexField), entityIndexField);
            return GetFriendlyDisplayName(runningContext, entityIndexField.FieldName) + (entityIndexField.IsDesc ? Formatter.SPACE + runningContext.Kernel.Resource.GetString(OrderDirection.Desc) : string.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityFieldName"></param>
        /// <returns></returns>
        public string GetFriendlyDisplayName(IRunningContext runningContext, string entityFieldName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(entityFieldName), entityFieldName);

            Bfield bfield;
            if (Fields.TryGetByEntityItem(entityFieldName, out bfield))
            {
                if (bfield.EntityFields.Count == 1)
                {
                    return bfield.DisplayName.Get(runningContext);
                }
                else if (bfield.EntityFields.Count > 1)
                {
                    return bfield.DisplayName.Get(runningContext) + entityFieldName;
                }
            }

            return entityFieldName;
        }

        #endregion

        #region 转换为数据资源项规格数组

        /// <summary>
        /// 转换为数据资源项规格数组
        /// </summary>
        /// <returns></returns>
        public object[] ToSpecs()
        {
            return new object[] { this, Entity };
        }

        #endregion

        /// <summary>
        /// 探查
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataItemResource"></param>
        /// <returns></returns>
        string IDataItemSpecInspect.Inspect(IRunningContext runningContext, DataItemResource dataItemResource)
        {
            return DisplayName.Get(runningContext);
        }

        #region AI分析方法

        /// <summary>
        /// 导出Turtle定义（便于AI读取分析）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public void ExportTurtle(IRunningContext runningContext, TextWriter writer)
        {
            writer.WriteLine($"meta:{EntityName} a meta:Bentity ;");
            writer.WriteLine($"    rdfs:label \"{DisplayName.Get(runningContext)?.EscapeTtl()}\" ;");
            writer.WriteLine($"    meta:entityName \"{EntityName}\" ;");
            writer.WriteLine($"    meta:type \"{Type}\" ;");
            writer.WriteLine($"    meta:comment \"{ModelComment?.EscapeTtl()}\" ;");

            if (Fields.Count > 0)
            {
                writer.Write("    meta:hasField ");
                bool first = true;
                foreach (Bfield bfield in Fields)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        writer.Write(", ");
                    }
                    writer.Write($"meta:{bfield.GetFullName()}");
                }
                writer.WriteLine(" .");
            }
            else
            {
                writer.WriteLine("    meta:hasField meta:EmptyFieldList .");
            }

            writer.WriteLine();

            // 字段定义
            foreach(Bfield bfield in Fields)
            {
                bfield.ExportTurtle(runningContext, writer);
            }
        }

        /// <summary>
        /// 写入可查询表架构
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public void WriteQueryableJson(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            writer.WritePropertyName(EntityName);
            writer.WriteStartObject();
            writer.WriteString(nameof(DisplayName), DisplayName.Get(runningContext));

            if (!string.IsNullOrEmpty(ModelComment))
            {
                writer.WriteString(nameof(UsualText.Comment), ModelComment);
            }

            writer.WriteEndObject();
        }

        /// <summary>
        /// 写入可查询表详情架构
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public void WriteQueryableDetailJson(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            writer.WritePropertyName(EntityName);
            writer.WriteStartObject();
            writer.WriteString(nameof(DisplayName), DisplayName.Get(runningContext));

            if (TokenBfield != null && TokenBfield is AbstractFieldBfield tokenFieldBfield)
            {
                writer.WriteString("DisplayField", tokenFieldBfield.EntityFieldName);
            }

            if (!string.IsNullOrEmpty(ModelComment))
            {
                writer.WriteString(nameof(UsualText.Comment), ModelComment);
            }

            // 字段
            writer.WritePropertyName(nameof(Fields));
            writer.WriteStartObject();
            foreach (EntityField field in Entity.Fields)
            {
                if (!Fields.TryGetByEntityItem(field.Name, out Bfield bfield) || bfield is not AbstractNativeBfield nativeBfield)
                {
                    continue;
                }

                if (nativeBfield.EntityFields.Count > 1)
                {
                    // 暂时忽略引用多表
                    continue;
                }

                writer.WritePropertyName(field.Name);
                writer.WriteStartObject();
                writer.WriteString(nameof(DisplayName), bfield.DisplayName.Get(runningContext));
                writer.WriteString(nameof(EntityField.DataType), field.DataType.ToString());
                if (nativeBfield is EnumBfield enumBfield)
                {
                    // 枚举
                    writer.WritePropertyName("Options");
                    writer.WriteStartObject();
                    foreach(object enumValue in EnumUtil.GetSingles(enumBfield.EnumType))
                    {
                        writer.WriteString(((int)enumValue).ToString(), runningContext.GetString(enumValue));
                    }
                    writer.WriteEndObject();
                }
                else if (nativeBfield is AbstractSiciteBfield siciteBfield)
                {
                    // 引用单表
                    writer.WritePropertyName("Foreign");
                    writer.WriteStartObject();
                    writer.WriteString("Target", siciteBfield.TargetBentity.EntityName);
                    writer.WriteEndObject();
                }

                if (!string.IsNullOrEmpty(bfield.ModelComment))
                {
                    writer.WriteString(nameof(UsualText.Comment), bfield.ModelComment);
                }
                writer.WriteEndObject();

            }
            writer.WriteEndObject();

            writer.WriteEndObject();
        }

        /// <summary>
        /// 导入AI摘要
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public void ExportAiBriefJson(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            writer.WritePropertyName(EntityName);
            writer.WriteStartObject();
            writer.WriteString(nameof(DisplayName), DisplayName.Get(runningContext));
            writer.WriteString(nameof(Type), Type.ToString());

            //writer.WritePropertyName(nameof(Module));
            //Module.WriteTypeLocalId(runningContext, writer);

            if (!string.IsNullOrEmpty(ModelComment))
            {
                writer.WriteString(nameof(ModelComment), ModelComment);
            }

            // 字段
            writer.WritePropertyName(nameof(Fields));
            writer.WriteStartArray();
            foreach (Bfield bfield in Fields)
            {
                writer.WriteStringValue(bfield.DisplayName.Get(runningContext));
            }
            writer.WriteEndArray();

            writer.WriteEndObject();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public void ExportAiJson(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            writer.WritePropertyName(EntityName);
            writer.WriteStartObject();
            writer.WriteString(nameof(DisplayName), DisplayName.Get(runningContext));
            writer.WriteString(nameof(Type), Type.ToString());

            //writer.WritePropertyName(nameof(Module));
            //Module.WriteTypeLocalId(runningContext, writer);

            if (IdBfield != null)
            {
                writer.WriteString(nameof(IdBfield), IdBfield.Name);
            }
            if (TokenBfield != null)
            {
                writer.WriteString(nameof(TokenBfield), TokenBfield.Name);
            }
            if (!string.IsNullOrEmpty(ModelComment))
            {
                writer.WriteString(nameof(ModelComment), ModelComment);
            }

            // 字段
            writer.WritePropertyName(nameof(Fields));
            writer.WriteStartObject();
            foreach(Bfield bfield in Fields)
            {
                bfield.ExportAiJson(runningContext, writer);
            }
            writer.WriteEndObject();

            writer.WriteEndObject();
        }

        #endregion

        #region 指定操作类型是否匹配表

        /// <summary>
        /// 指定操作类型是否匹配表
        /// </summary>
        /// <param name="operationType"></param>
        /// <returns></returns>
        public bool IsMatchOperation(Type operationType)
        {
            if (!typeof(BentityOperation).IsAssignableFrom(operationType))
            {
                return false;
            }

            if (entity.Type == EntityType.View || !entity.HasIdField)
            {
                return !typeof(MutateOperation).IsAssignableFrom(operationType);
            }

            return true;
        }

        #endregion

        #region 比较

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity1"></param>
        /// <param name="bentity2"></param>
        /// <returns></returns>
        public static int Compare(IRunningContext runningContext, Bentity bentity1, Bentity bentity2)
        {
            int result = Module.Compare(bentity1.Module, bentity2.Module);
            if (result != 0)
            {
                return result;
            }

            result = string.Compare(bentity1.DisplayName.Get(runningContext), bentity2.DisplayName.Get(runningContext), true);
            if (result != 0)
            {
                return result;
            }

            return string.Compare(bentity1.EntityName, bentity2.EntityName, true);
        }

        #endregion
    }
}