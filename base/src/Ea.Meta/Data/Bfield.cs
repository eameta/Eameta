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

using Ea.Authorization;
using Ea.Authorization.Field;
using Ea.Collections;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Data.FileStoring;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Json;
using Ea.Meta;
using Ea.Properties;
using Ea.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [DebuggerDisplay("{Parent.EntityName,nq}.{Name,nq}")]
    public abstract class Bfield : SecondaryMetaModelWithDisplayName
    {
        /// <summary>
        /// 
        /// </summary>
        public const string RES_DISABLE_EDITING = "DisableEditing";

        /// <summary>
        /// 
        /// </summary>
        protected static readonly IList<EntityField> EmptyEntityFields = new List<EntityField>().AsReadOnly();

        /// <summary>
        /// 
        /// </summary>
        protected static readonly IList<EntityItem> EmptyEntityItems = new List<EntityItem>().AsReadOnly();

        private Comb id;
        private Bentity parent;

        /// <summary>
        /// 字段标识，用于数据中的持久化引用（避免暴露字段名以及控制字段长度）
        /// </summary>
        public Comb Id
        {
            get { return id != Comb.Empty ? id : (id = Comb.NewComb()); }
            set { id = value; }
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
        /// 
        /// </summary>
        public string GetFullName()
        {
            return Parent == null ? Name : String.Concat(Parent.EntityName, Formatter.DOT, Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetFullDisplayName(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return Parent == null
                ? DisplayName.Get(runningContext)
                : Formatter.String(runningContext.Kernel, UsualTextTemplate.Dot0_1, Parent.DisplayName.Get(runningContext), DisplayName.Get(runningContext));
        }

        /// <summary>
        /// 默认常用宽度
        /// </summary>
        public virtual Grid12Colspan DefaultWidth
        {
            get { return Grid12Colspan.Auto; }
        }

        /// <summary>
        /// 常用宽度
        /// </summary>
        [XmlIgnoreValue(Grid12Colspan.Auto)]
        public Grid12Colspan UsualWidth
        {
            get;
            set;
        } = Grid12Colspan.Auto;

        /// <summary>
        /// 获取常用宽度
        /// </summary>
        /// <returns></returns>
        public Grid12Colspan GetUsualWidth()
        {
            if (UsualWidth != Grid12Colspan.Auto)
            {
                return UsualWidth;
            }
            return DefaultWidth;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity Parent
        {
            get { return parent; }
            set
            {
                ArgumentValidation.CheckNull(nameof(value), value);
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 支持查询
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool EnableQuery
        {
            get => false;
            set { }
        }

        /// <summary>
        /// 支持快捷查询
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool EnableQueryShortcut
        {
            get => false;
            set { }
        }

        /// <summary>
        /// 是否有对应的查询项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryItem"></param>
        /// <returns></returns>
        public bool TryGetMetaModelQueryItem(IRunningContext runningContext, out QueryItem queryItem)
        {
            if (runningContext.Service<IBentityQueryService>().TryGet(Parent.EntityName, out BentityQuery bentityQuery))
            {
                if (bentityQuery.Items.TryGet(Id, out QueryItem _queryItem))
                {
                    if (_queryItem.IsMetaModel)
                    {
                        queryItem = _queryItem;
                        return true;
                    }
                }
            }

            queryItem = null;
            return false;
        }

        /// <summary>
        /// 启用排序
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool EnableOrdering
        {
            get => false;
            set { }
        }

        /// <summary>
        /// 禁止新增编辑
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool DisableEditingAdd
        {
            get;
            set;
        }

        /// <summary>
        /// 禁止修改编辑
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool DisableEditingModify
        {
            get;
            set;
        }

        /// <summary>
        /// 可编辑性静态条件（仅在界面绑定数据时运行一次）
        /// </summary>
        public Expression EditingStaticCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 可编辑性动态条件，在编辑界面随着数据变化而动态估值判断
        /// </summary>
        /// <remarks>不建议单独使用，而是使用<see cref="HasEditingDynamicCondition"/>和<see cref="GetEditingDynamicCondition"/>两个方法</remarks>
        public Expression EditingDynamicCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 是否有可编辑性动态条件
        /// </summary>
        /// <returns></returns>
        public virtual bool HasEditingDynamicCondition()
        {
            return !Expression.IsNullOrEmpty(EditingDynamicCondition);
        }

        /// <summary>
        /// 获取可编辑性动态条件，包括直接的条件以及其它一些条件，如：公式先决条件、同步主表先决条件
        /// </summary>
        /// <returns></returns>
        public virtual Expression GetEditingDynamicCondition()
        {
            return EditingDynamicCondition;
        }

        /// <summary>
        /// 字段授权模式
        /// </summary>
        [XmlIgnoreValue(BfieldRightMode.None)]
        public virtual BfieldRightMode RightMode
        {
            get;
            set;
        }

        /// <summary>
        /// 查询授权条件（仅在条件授权模式下使用，为空表示允许）
        /// </summary>
        public Expression QueryRightCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 新增授权条件（仅在条件授权模式下使用，为空表示允许）
        /// </summary>
        public Expression AddRightCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 修改授权条件（仅在条件授权模式下使用，为空表示允许）
        /// </summary>
        public Expression ModifyRightCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 获取当前用户对该字段的权限集合
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public BfieldPurviewTypes GetPurviewTypes(IRunningContext runningContext)
        {
            return BfieldPurviewEvaluator.GetPurviewTypes(this, runningContext);
        }

        /// <summary>
        /// 检查当前用户是否拥有该字段在指定场景下的权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="usage"></param>
        /// <returns></returns>
        public bool CheckPurview(IRunningContext runningContext, BfieldRightUsage usage)
        {
            return BfieldPurviewEvaluator.CheckPurview(this, runningContext, usage);
        }

        /// <summary>
        /// 是否启用独立授权
        /// </summary>
        /// <returns></returns>
        public bool IsIndependentRight()
        {
            return RightMode == BfieldRightMode.Independent;
        }

        #region 判断数据的可编辑性

        /// <summary>
        /// 判断数据的可编辑性（字段本身并不控制读权限，所以这里只判断可编辑性）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public BfieldRuntimeAccess EvaluateAccess(IRunningContext runningContext, Edata data)
        {
            if (!GetIsInputable(runningContext))
            {
                return BfieldRuntimeAccess.ReadOnly;
            }

            if (data.Status == DataStatus.New)
            {
                // 新增时
                if (DisableEditingAdd)
                {
                    return BfieldRuntimeAccess.ReadOnly;
                }
            }
            else if (data.Status == DataStatus.Existing)
            {
                // 修改时
                if (DisableEditingModify)
                {
                    return BfieldRuntimeAccess.ReadOnly;
                }
            }
            else
            {
                throw new NotSupportedException();
            }

            if (EditingStaticCondition == null && !HasEditingDynamicCondition())
            {
                // 
                return BfieldRuntimeAccess.ReadWriteOnly;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, Parent.ExpressionResource);
            expressionContext.VariableSources.Set(Parent.SourcePrefix, data);

            // 静态可编辑条件
            if (EditingStaticCondition != null && !EditingStaticCondition.Evaluate<bool>(runningContext, expressionContext))
            {
                return BfieldRuntimeAccess.ReadOnly;
            }

            // 动态可编辑条件
            if (HasEditingDynamicCondition())
            {
                if (GetEditingDynamicCondition().Evaluate<bool>(runningContext, expressionContext))
                {
                    return BfieldRuntimeAccess.WriteOrRead;
                }
                else
                {
                    return BfieldRuntimeAccess.ReadOrWrite;
                }
            }

            return BfieldRuntimeAccess.ReadWriteOnly;
        }

        #endregion

        /// <summary>
        /// 是否允许为空
        /// </summary>
        [XmlIgnoreValue(true)]
        public virtual bool IsEmptiable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 是否在更新是检查数据版本（表单有版本号时，检查版本号，无版本号时，检查旧数据）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsUpdatingWithCheckVersion
        {
            get;
            set;
        }

        /// <summary>
        /// 是否支持输入（人机交互输入、程序装填等）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public virtual bool GetIsInputable(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<IBfieldInputableService>().GetIsInputable(this);
        }

        #region 编辑提示信息

        /// <summary>
        /// 获取编辑提示信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetEditTip(IRunningContext runningContext)
        {
            return GetEditTipImpl(runningContext);
        }

        /// <summary>
        /// 获取编辑提示信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string GetEditTipImpl(IRunningContext runningContext)
        {
            return null;
        }

        #endregion

        /// <summary>
        /// 实体字段集合
        /// </summary>
        [XmlIgnore]
        public abstract IList<EntityField> EntityFields { get; }

        /// <summary>
        /// 实体模型集合（不包括实体字段）
        /// </summary>
        [XmlIgnore]
        public abstract IList<EntityItem> EntityItems { get; }

        /// <summary>
        /// 是否含有指定名称的字段或模型
        /// </summary>
        /// <param name="entityItemName"></param>
        /// <returns></returns>
        public virtual bool ContainsEntityFieldOrItem(string entityItemName)
        {
            foreach(EntityField entityField in EntityFields)
            {
                if (entityField.Name == entityItemName)
                {
                    return true;
                }
            }
            foreach (EntityItem entityItem in EntityItems)
            {
                if (entityItem.Name == entityItemName)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldNames"></param>
        /// <returns></returns>
        public virtual bool ContainsFields(params string[] fieldNames)
        {
            if (fieldNames == null || fieldNames.Length == 0)
            {
                return false;
            }

            foreach (EntityField entityField in EntityFields)
            {
                if (fieldNames.Contains(entityField.Name))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 是否是自动字段
        /// </summary>
        public bool IsAuto
        {
            get { return this is IAutoBfield; }
        }

        /// <summary>
        /// 缺省的文本对齐方式
        /// </summary>
        public virtual TextAlign DefaultTextAlign
        {
            get { return TextAlign.Auto; }
        }

        /// <summary>
        /// 当前文本对齐方式
        /// </summary>
        [XmlIgnoreValue(TextAlign.Auto)]
        public TextAlign TextAlign
        {
            get;
            set;
        }

        /// <summary>
        /// 获取文本对齐方式（无设置值时，使用缺省值）
        /// </summary>
        /// <returns></returns>
        public TextAlign GetTextAlign()
        {
            return TextAlign == TextAlign.Auto ? DefaultTextAlign : TextAlign;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public virtual void Initialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public virtual void PostInitialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
        }

        #endregion

        #region 获取设计信息

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return string.Format("{0}({1})", DisplayName.Get(runningContext), Name);
        }

        /// <summary>
        /// 获取设计提示
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="includeName">包括名称</param>
        /// <param name="includeType">包括类型</param>
        /// <returns></returns>
        public string GetDesigningPrompt(IRunningContext runningContext, bool includeName, bool includeType)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            StringBuilder builder = new StringBuilder();
            List<string> segments = new List<string>();
            if (includeName)
            {
                segments.Add(parent == null ? Name : GetFullName());
            }
            if (includeType)
            {
                segments.Add(runningContext.Kernel.Resource.GetString(GetType()) ?? GetType().Name);
            }

            AppendDesignPrompt(runningContext, segments);

            return string.Join(", ", segments);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected virtual void AppendDesignPrompt(IRunningContext runningContext, List<string> segments)
        {
        }

        #endregion

        #region 验证元模型是否设置正确

        /// <summary>
        /// 验证元模型是否设置正确
        /// </summary>
        public virtual void ValidateMetaModel()
        {
            if (!ArgumentValidation.IsVariableName(Name))
            {
                throw new BentityException(Formatter.String(Resources.Ex_Ea_Data_Bfield_InvalidName, Name));
            }
        }

        #endregion

        #region 获取格式化为文本的数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        public string Format(IRunningContext runningContext, Edata data, string formatString)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);
            return InnerFormat(runningContext, data, formatString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        protected virtual string InnerFormat(IRunningContext runningContext, Edata data, string formatString)
        {
            throw new NotImplementedException(GetType().FullName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        public string Format(IRunningContext runningContext, object value, string formatString)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return InnerFormat(runningContext, value, formatString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected virtual string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            if (value is IFormattable formattable)
            {
                return formattable.ToString(formatString, null);
            }
            return value == null ? null : runningContext.Kernel.Plain.Serialize(value);
        }

        #endregion

        #region 初始值数据处理

        /// <summary>
        /// 填充初始值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="data"></param>
        /// <param name="initials"></param>
        internal void FillInitialValueInternal(IRunningContext runningContext, ExpressionContext expressionContext, Edata data, IDataIsland initials = null)
        {
            FillInitialValue(runningContext, expressionContext, data, initials);
        }

        /// <summary>
        /// 填充初始值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="data"></param>
        /// <param name="initials"></param>
        protected virtual void FillInitialValue(IRunningContext runningContext, ExpressionContext expressionContext, Edata data, IDataIsland initials = null)
        {
        }

        #endregion

        #region 新增数据处理

        /// <summary>
        /// 填充初始值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        internal void FillOnAddInternal(IRunningContext runningContext, Edata data)
        {
            FillOnAdd(runningContext, data);
        }

        /// <summary>
        /// 填充初始值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected virtual void FillOnAdd(IRunningContext runningContext, Edata data)
        {
        }

        #endregion

        #region 修改数据处理

        /// <summary>
        /// 填充初始值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        internal void FillOnModifyInternal(IRunningContext runningContext, Edata data)
        {
            FillOnModify(runningContext, data);
        }

        /// <summary>
        /// 填充初始值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected virtual void FillOnModify(IRunningContext runningContext, Edata data)
        {
        }

        #endregion

        #region 数据置空

        /// <summary>
        /// 是否为空值
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool IsEmpty(Edata data)
        {
            return IsEmptyImpl(data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        protected virtual bool IsEmptyImpl(Edata data)
        {
            foreach (EntityField field in EntityFields)
            {
                if (!Equals(data[field.Index], field.DataType.EmptyValue))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 将数据置空
        /// </summary>
        /// <param name="data"></param>
        public void Empty(Edata data)
        {
            EmptyImpl(data);
        }

        /// <summary>
        /// 将数据置空
        /// </summary>
        /// <param name="data"></param>
        protected virtual void EmptyImpl(Edata data)
        {
            foreach(EntityField field in EntityFields)
            {
                data[field.Index] = field.DataType.EmptyValue;
            }
        }

        #endregion

        #region 验证数据

        /// <summary>
        /// 验证数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        internal bool Validate(IRunningContext runningContext, Edata data, bool silence)
        {
            return ValidateImpl(runningContext, data, silence);
        }

        /// <summary>
        /// 验证数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected virtual bool ValidateImpl(IRunningContext runningContext, Edata data, bool silence)
        {
            return true;
        }

        #endregion

        #region 元模型相关属性和方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(Bentity.Fields), Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnDeleted(IRunningContext runningContext)
        {
            base.OnDeleted(runningContext);

            Entity entity = Parent.Entity;

            // 同步删除字段及模型
            foreach(EntityField entityField in EntityFields)
            {
                entity.RemoveItem(entityField.Name);
            }
            foreach(EntityItem entityItem in EntityItems)
            {
                entity.RemoveItem(entityItem.Name);
            }

            // 处理文件型字段的所属表具有“可承载文件”标签，表没有任何文件型字段时，去掉标签
            if (this is IFileBfield)
            {
                if (!Parent.Fields.Contains<IFileBfield>())
                {
                    entity.RemoveTag(FileHostEntityTag.NAME);
                }
            }

            runningContext.Transact(MetaUtil.CreateSetCommand(entity));

            // 删除字段
            // 删除实体字段对应的物理字段
            if (entity.Writable)
            {
                IDao dao = runningContext.Actuator<IDao>();
                if (entity.Fields.Count == 0)
                {
                    // 所有字段都删除，则将物理表删除
                    SchemaUtil.DeleteTable(runningContext, entity);
                }
                else
                {
                    // 主键字段不一定就是实体表的主键，可能有定义错乱的情况，所以这里多判断一次比较稳妥
                    if (this is IdBfield idBfield && entity.IdFieldName == idBfield.EntityFieldName)
                    {
                        SchemaUtil.DeletePrimaryKey(runningContext, entity);
                    }
                    foreach (EntityField field in EntityFields)
                    {
                        SchemaUtil.DeleteField(runningContext, field);
                    }
                }
            }
        }

        #endregion

        #region 获得范例文本

        /// <summary>
        /// 获得范例文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetSampleText(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return InnerGetSampleText(runningContext);
        }

        /// <summary>
        /// 获得范例文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string InnerGetSampleText(IRunningContext runningContext)
        {
            return string.Empty;
        }

        #endregion

        #region 处理客户端选项（去掉不安全信息）

        /// <summary>
        /// 处理客户端选项（去掉不安全信息）
        /// </summary>
        /// <param name="root"></param>
        internal void ProcessClientOptionsImpl(JsonObject root)
        {
            ProcessClientOptions(root);
        }

        /// <summary>
        /// 处理客户端选项（去掉不安全信息）
        /// </summary>
        /// <param name="root"></param>
        protected virtual void ProcessClientOptions(JsonObject root)
        {
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T As<T>() where T: Bfield
        {
            return (T) this;
        }

        #region 克隆字段并加入目标表

        /// <summary>
        /// 克隆字段并加入目标表
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetBentity"></param>
        /// <param name="rename"></param>
        /// <returns></returns>
        public Bfield CloneTo(IRunningContext runningContext, Bentity targetBentity, string rename)
        {
            Bfield targetBfield = XmlUtil.Clone<Bfield>(runningContext.Kernel, this);
            targetBfield.Id = Comb.NewComb();
            targetBfield.Name = rename ?? Name;
            CloneToBeforeAdded(runningContext, targetBentity, targetBfield, rename);
            targetBentity.Fields.Add(targetBfield);
            targetBfield.DisplayName.Designings.Set(new CultureText(Thread.CurrentThread.CurrentUICulture, DisplayName.Get(runningContext)));
            return targetBfield;
        }

        /// <summary>
        /// 克隆字段并加入目标表，加入目标表前调用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetBentity"></param>
        /// <param name="targetBfield"></param>
        /// <param name="rename"></param>
        protected virtual void CloneToBeforeAdded(IRunningContext runningContext, Bentity targetBentity, Bfield targetBfield, string rename)
        {
        }

        #endregion

        #region 排序

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Comparison<Bfield> CreateComparison(IRunningContext runningContext)
        {
            return CompareUtil.CreateComparison<Bfield>(runningContext, Compare);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="item1"></param>
        /// <param name="item2"></param>
        /// <returns></returns>
        public static int Compare(IRunningContext runningContext, Bfield item1, Bfield item2)
        {
            int result = Bentity.Compare(runningContext, item1.Parent, item2.Parent);
            if (result != 0)
            {
                return result;
            }

            result = string.Compare(item1.DisplayName.Get(runningContext), item2.DisplayName.Get(runningContext), true, CultureInfo.InvariantCulture);
            if (result != 0)
            {
                return result;
            }
            return string.Compare(item1.Name, item2.Name, true, CultureInfo.InvariantCulture);
        }

        #endregion

        #region 获取实体字段（字段未初始化时可用本方法）

        /// <summary>
        /// 获取实体字段（字段未初始化时可用本方法）
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        internal IEnumerable<EntityField> GetFields(Entity entity)
        {
            if (this is AbstractFieldBfield fieldBfield)
            {
                yield return entity.Fields[fieldBfield.EntityFieldName];
            }
            else if (this is AbstractSiciteBfield siciteBfield)
            {
                yield return entity.Fields[entity.Sicites[siciteBfield.EntityCiteName].LocalIdFieldName];
            }
            else if (this is AbstractBiciteBfield biciteBfield)
            {
                yield return entity.Fields[entity.Bicites[biciteBfield.EntityCiteName].LocalIdFieldName];
                yield return entity.Fields[entity.Bicites[biciteBfield.EntityCiteName].LocalTargetFieldName];
            }
            else if (this is IntCiteBfield intCiteBfield)
            {
                yield return entity.Fields[entity.IntCites[intCiteBfield.EntityCiteName].LocalIdFieldName];
            }
            else
            {
                throw new NotSupportedException($"Unsupported bfield type: {GetType().Name}");
            }
        }

        #endregion

        #region 分析表达式中是否含有字段

        /// <summary>
        /// 分析表达式中是否含有字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        public bool Contains(IRunningContext runningContext, ExpressionResource expressionResource, Expression expression)
        {
            ArgumentNullException.ThrowIfNull(runningContext);
            ArgumentNullException.ThrowIfNull(expressionResource);
            
            if (Expression.IsNullOrEmpty(expression))
            {
                return false;
            }

            bool result = false;
            expression.Recurse(runningContext, expressionResource, (rc, er, item) =>
            {
                if (item is VariableExpression variable)
                {
                    EntityField field = variable.VariableName.GetField(rc, er);
                    if (field.Parent.Name == Parent.EntityName)
                    {
                        if (ContainsFields(field.Name))
                        {
                            result = true;
                            return false;
                        }
                    }
                }
                return true;
            });

            return result;
        }

        #endregion

        #region AI分析类方法

        /// <summary>
        /// 导出Turtle定义（便于AI读取分析）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public virtual void ExportTurtle(IRunningContext runningContext, TextWriter writer)
        {
            ExportTurtleHeader(runningContext, writer);
            writer.WriteLine($"    rdfs:label \"{DisplayName.Get(runningContext)?.EscapeTtl()}\" ;");
            writer.WriteLine($"    meta:name \"{Name}\" ;");
            writer.WriteLine($"    meta:type \"{GetType().Name}\" ;");
            writer.WriteLine($"    meta:isRequired {IsEmptiable} ;");
            ExportTurtleMore(runningContext, writer);
            writer.WriteLine($"    meta:comment \"{ModelComment?.EscapeTtl()}\" .");
            writer.WriteLine();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected virtual void ExportTurtleHeader(IRunningContext runningContext, TextWriter writer)
        {
            writer.WriteLine($"meta:{GetFullName()} a meta:Bfield ;");
        }

        /// <summary>
        /// 导出Turtle更多定义
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected virtual void ExportTurtleMore(IRunningContext runningContext, TextWriter writer)
        {
        }

        /// <summary>
        /// 导出易于AI分析的JSON格式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public virtual void ExportAiJson(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            writer.WritePropertyName(Name);

            writer.WriteStartObject();

            writer.WriteString(nameof(DisplayName), DisplayName.Get(runningContext));
            writer.WriteString(UsualProperty.TYPE, GetType().Name);
            writer.WriteBoolean(nameof(IsEmptiable), IsEmptiable);
            ExportAiJsonMore(runningContext, writer);
            if (!string.IsNullOrEmpty(ModelComment))
            {
                writer.WriteString(nameof(ModelComment), ModelComment);
            }

            writer.WriteEndObject();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected virtual void ExportAiJsonMore(IRunningContext runningContext, Utf8JsonWriter writer)
        {

        }

        #endregion
    }
}