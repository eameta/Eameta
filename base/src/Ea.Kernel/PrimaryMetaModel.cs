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
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Ea.Collections;
using Ea.Concurrent;
using Ea.Expressive;
using Ea.Meta;
using Ea.Properties;
using Ea.Security;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class PrimaryMetaModel : MetaModel, IPrimaryMetaModel, IXmlCloneable
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private string metaPath;
        private bool isInitialized;
        private ExpressionResource expressionResource;
        private IList<Exception> xmlExceptions;

        private bool isDesigning;

        /// <summary>
        /// 元数据路径
        /// </summary>
        public string MetaPath
        {
            get { return metaPath ??= BuildMetaPath(); }
        }

        #region 元数据路径方法

        /// <summary>
        /// 清空元数据路径（目的是重新计算路径）
        /// </summary>
        protected void ClearMetaPath()
        {
            metaPath = null;
        }

        /// <summary>
        /// 计算元数据路径
        /// </summary>
        /// <returns></returns>
        protected abstract string BuildMetaPath();

        #endregion

        /// <summary>
        /// 元数据存储类型
        /// </summary>
        public MetaStoreType MetaStoreType
        {
            get;
            private set;
        }

        /// <summary>
        /// 元模型来源类型
        /// </summary>
        public MetaModelSource MetaModelSource
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public MetaItem GetMetaItem(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return MetaUtil.Get(runningContext, MetaStoreType, MetaPath);
        }

        /// <summary>
        /// 上级元模型（可能是主要元模型，也可能是二级元模型），
        /// 一般不需要重载本属性，直接调用设置上级元模型的方法即可。
        /// </summary>
        [XmlIgnore]
        public override sealed IMetaModel ParentModel
        {
            get { return null; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb MetaId
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public long MetaVersion
        {
            get;
            private set;
        }

        /// <summary>
        /// 元数据的Hash值
        /// </summary>
        public string MetaHash
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否是设计时
        /// </summary>
        public override bool IsDesigning
        {
            get => isDesigning;
        }

        /// <summary>
        /// 是否是运行时（即非设计时）
        /// </summary>
        public bool IsRunning
        {
            get { return !IsDesigning; }
        }

        #region 元数据项设置方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        /// <param name="_xmlExceptions"></param>
        public void SetMetaItem(MetaItem metaItem, IList<Exception> _xmlExceptions)
        {
            ArgumentValidation.CheckNull(nameof(metaItem), metaItem);

            if (metaItem.Path != MetaPath)
            {
                throw new MetaException(Formatter.String(Resources.Ex_Ea_AbstractPrimaryMetaModel_MetaPathNotMatch, metaItem.Path, MetaPath));
            }

            MetaId = metaItem.Id;
            MetaStoreType = metaItem.StoreType;
            MetaModelSource = metaItem.AllSource;
            MetaHash = metaItem.Hash;
            MetaVersion = metaItem.Version;
            xmlExceptions = _xmlExceptions;
            OnMetaItemSetted(metaItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        protected virtual void OnMetaItemSetted(MetaItem metaItem)
        {
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public MetaItem CreateCurrentMetaItem(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);

            // 设计写入统一落到“设计等级”指定的元数据存储；未配置可写等级时设计功能不可用
            MetaStoreType storeType = kernel.DesignStoreType;
            if (storeType == MetaStoreType.None)
            {
                throw new MetaException("当前未配置可写的设计等级（DesignStoreType），设计功能不可用。");
            }
            return new MetaItem(storeType, MetaPath, MetaId);
        }

        /// <summary>
        /// Xml反序列化错误
        /// </summary>
        public IList<Exception> XmlExceptions
        {
            get { return xmlExceptions; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource
        {
            get => expressionResource;
        }

        #region 克隆

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="source"></param>
        void IXmlCloneable.Clone(Kernel kernel, XmlCloner cloner, object source)
        {
            PrimaryMetaModel sourceModel = (PrimaryMetaModel) source;
            metaPath = sourceModel.metaPath;
            MetaStoreType = sourceModel.MetaStoreType;
            MetaModelSource = sourceModel.MetaModelSource;
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 是否初始化完成
        /// </summary>
        public bool IsInitialized
        {
            get { return isInitialized; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        void IPrimaryMetaModel.Initialize(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (isInitialized)
            {
                return;
            }

            try
            {
                Initialize(runningContext);
                isInitialized = true;
            }
            catch(Exception ex)
            {
                HasError = true;
                MetaModelException mme = new MetaModelException(this, String.Format("Fail to initialize primary meta model {0}.", GetType()), ex);
                Logger.Error(this, mme.Message, mme, new StackTrace());
                if (!IsIgnoreInitializeError)
                {
                    throw mme;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Initialize(IRunningContext runningContext)
        {
            expressionResource = ExpressionResource.Create(runningContext, (runningContext.Kernel.Status == KernelStatus.Normal) && IsDynamicExpressionResource);

            if (!IsAutoModel)
            {
                if (this is ILocalIdMetaModel localIdMetaModel)
                {
                    if (localIdMetaModel.LocalId <= 0)
                    {
                        SetIncorrect("本地Id未分配");
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual bool IsDynamicExpressionResource
        {
            get => true;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool IsIgnoreInitializeError
        {
            get { return false; }
        }

        #endregion

        #region 小错误

        /// <summary>
        /// 设置小错误详情
        /// </summary>
        /// <param name="details"></param>
        protected void SetIncorrect(string details)
        {
            IsIncorrect = true;
            CorrectionDetails = details;
        }

        /// <summary>
        /// 有待修正小错误
        /// </summary>
        public bool IsIncorrect
        {
            get;
            private set;
        }

        /// <summary>
        /// 小错误详情
        /// </summary>
        public string CorrectionDetails
        {
            get;
            private set;
        }

        /// <summary>
        /// 修正小错误
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        bool IPrimaryMetaModel.Correct(IRunningContext runningContext)
        {
            if (!((IPrimaryMetaModel)this).IsMetaModel)
            {
                // 忽略自动创建的模型
                return false;
            }

            if (!((IPrimaryMetaModel)this).IsIncorrect)
            {
                return false;
            }

            try
            {
                return Correct(runningContext);
            }
            catch(Exception ex)
            {
                throw new MetaModelException(this, "修正小错误时发生异常。", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual bool Correct(IRunningContext runningContext)
        {
            bool result = false;

            // 处理本地Id模型接口
            if (this is ILocalIdMetaModel localIdMetaModel)
            {
                if (localIdMetaModel.LocalId <= 0)
                {
                    // 设置本地Id值
                    IPrimaryMetaModelProvider provider = MetaModelManager.GetInstance(runningContext.Kernel).GetProvider(GetType());
                    localIdMetaModel.LocalId = provider.GetMaxLocalId(runningContext) + 1;
                    result = true;
                }
            }

            return result;
        }

        #endregion

        #region 分析模型的依赖情况

        /// <summary>
        /// 分析模型的依赖情况
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        PrimaryMetaModelDependant IPrimaryMetaModel.ParseDependant(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = ParsePrimaryDependantLevel(runningContext, targetModel);
            // Model 恒为当前主模型，Dependant 记录实际持有依赖的模型（可能是下级模型）
            PrimaryMetaModelDependant primary = new PrimaryMetaModelDependant(level, this, model ?? this);
            return primary;
        }

        /// <summary>
        /// 分析主模型本身的依赖情况
        /// <para>
        /// 返回依赖程度，以及实际持有该依赖的模型：默认是当前主模型本身，也可能是当前主模型的下级模型（如字段、控件等）。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected virtual (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            return (MetaModelDependentLevel.None, this);
        }

        #endregion

        #region 设计类方法（暂存编辑中的模型，方便其它页面取用，比如表达式编辑页面）

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private void SetIsDesigning(bool value)
        {
            isDesigning = value;
        }

        /// <summary>
        /// 创建新模型（状态为设计中）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T CreateDesigning<T>() where T: PrimaryMetaModel, new()
        {
            T model = new T();
            model.SetIsDesigning(true);
            return model;
        }

        /// <summary>
        /// 转变当前模型为设计中模型（设置设计中状态、克隆、存放到设计缓存）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override IMetaModel ToDesigning(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (IsDesigning)
            {
                // 已经是设计时
                return this;
            }

            Kernel kernel = runningContext.Kernel;
            string xml = XmlUtil.Serialize(kernel, this);

            PrimaryMetaModel current = XmlUtil.Deserialize<PrimaryMetaModel>(kernel, xml);
            current.MetaModelSource = MetaModelSource;
            current.MetaStoreType = MetaStoreType;
            current.MetaHash = MetaHash;
            current.MetaVersion = MetaVersion;
            current.xmlExceptions = xmlExceptions;

            current.SetIsDesigning(true);

            // 缓存设计时模型到runningContext中，避免初始化时重复获取模型导致死循环
            // 比如：初始化模型的表达式资源时，有些表达式资源提供器需要获取当前模型，导致在重复获取自身而死循环。
            runningContext.SetTemporary(current);
            ((IPrimaryMetaModel)current).Initialize(runningContext);

            MetaDesigningCache designingCache = GetDesigningCache(kernel);
            designingCache.Save(MetaPath, xml);
            return current;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public override void ClearDesigning(IRunningContext runningContext)
        {
            GetDesigningCache(runningContext.Kernel).Delete(MetaPath);
        }

        /// <summary>
        /// 尝试从编辑缓存中获取模型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public static bool TryGetDesigning(IRunningContext runningContext, string path, out IPrimaryMetaModel model)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(path), path);

            // 先尝试从运行上下文中获取
            if (runningContext.TryGetTemporary(path, out model))
            {
                return true;
            }

            // 其次从缓存的Xml反序列化
            MetaDesigningCache designingCache = GetDesigningCache(runningContext.Kernel);
            string xml;
            if (!designingCache.TryGet(path, out xml))
            {
                // 没有缓存，返回空值
                model = null;
                return false;
            }

            // 反序列化（此时还未初始化）
            model = XmlUtil.Deserialize<PrimaryMetaModel>(runningContext.Kernel, xml);
            ((PrimaryMetaModel)model).SetIsDesigning(true);
            // 在 Initialize 之前，先放入临时缓存！
            // 这样即使 Initialize 内部再次请求同一个 path，也能命中缓存，避免递归。
            runningContext.SetTemporary(model);
            // 初始化
            model.Initialize(runningContext);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static MetaDesigningCache GetDesigningCache(Kernel kernel)
        {
            return MetaStorageManager.GetManager(kernel).DesigningCache;
        }

        #endregion

        #region 按显示名比较大小

        /// <summary>
        /// 获取按显示名比较大小的比较器
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Comparison<T> CreateComparison<T>(IRunningContext runningContext) where T : PrimaryMetaModel, IMetaModelDisplayName
        {
            return CompareUtil.CreateComparison<T>(runningContext, Compare);
        }

        /// <summary>
        /// 按显示名比较大小
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model1"></param>
        /// <param name="model2"></param>
        /// <returns></returns>
        public static int Compare<T>(IRunningContext runningContext, T model1, T model2) where T : PrimaryMetaModel, IMetaModelDisplayName
        {
            int result = string.Compare(model1.DisplayName.Get(runningContext), model2.DisplayName.Get(runningContext), true);
            if (result != 0)
            {
                return result;
            }

            return string.Compare(model1.MetaPath, model2.MetaPath, true);
        }

        #endregion
    }
}
