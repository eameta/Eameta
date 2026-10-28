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
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using Ea.Collections;
using Ea.Data;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class MetaModel: IMetaModel
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 上级元模型
        /// </summary>
        public abstract IMetaModel ParentModel { get; }

        /// <summary>
        /// 所属主元模型
        /// </summary>
        public IPrimaryMetaModel PrimaryModel
        {
            get
            {
                if (this is IPrimaryMetaModel)
                {
                    return (IPrimaryMetaModel)this;
                }
                return ParentModel.PrimaryModel;
            }
        }

        /// <summary>
        /// 模型备注
        /// </summary>
        [XmlIgnoreValue("")]
        public virtual string ModelComment
        {
            get;
            set;
        }

        /// <summary>
        /// 模型是否有错误
        /// </summary>
        [XmlIgnore]
        public bool HasError
        {
            get;
            set;
        }

        /// <summary>
        /// 模型是否处于设计中
        /// </summary>
        public virtual bool IsDesigning
        {
            get { return false; }
        }

        /// <summary>
        /// 是否为元模型（区别于程序动态生成的模型）
        /// </summary>
        public virtual bool IsMetaModel
        {
            get => !IsAutoModel;
        }

        /// <summary>
        /// 是否是自动生成，区别于从元数据反序列化来的模型，在依赖分析时自动排除
        /// </summary>
        [XmlIgnore]
        public bool IsAutoModel
        {
            get;
            protected set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual bool IsValid()
        {
            return !HasError;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDesigningDisplayName(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            try
            {
                return InnerGetDesigningDisplayName(runningContext);
            }
            catch(Exception ex)
            {
                Logger.Warn($"Fail to invoke {GetType().FullName}'s method {nameof(GetDesigningDisplayName)}.", ex);
                return String.Format(runningContext.Kernel.Resource.GetString(UsualTextTemplate.Exception0), EaException.Brief(ex));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetTypeAndDesigningDisplayName(IRunningContext runningContext)
        {
            return String.Format("{0}: {1}", runningContext.Kernel.Resource.GetString(GetType()) ?? GetType().Name, GetDesigningDisplayName(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (this is IMetaModelDisplayName metaModelDisplayName)
            {
                return metaModelDisplayName.DisplayName.Get(runningContext);
            }
            return runningContext.Kernel.Resource.GetString(GetType()) ?? MetaUtil.BuildKey(this).ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDesigningPrompt(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return InnerGetDesigningPrompt(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public abstract IMetaModel ToDesigning(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public abstract void ClearDesigning(IRunningContext runningContext);

        #region 新增或修改前调用

        /// <summary>
        /// 新增或修改前调用
        /// </summary>
        /// <param name="runningContext"></param>
        void IMetaModel.OnSetting(IRunningContext runningContext)
        {
            if (this is IPrimaryMetaModel primary)
            {
                // 缓存到上下文，因为模型尚未保存，可能在初始化时导致获取模型而报错。
                runningContext.SetObject(primary.MetaPath, this);
            }
            OnSetting(runningContext);
        }

        /// <summary>
        /// 新增或修改前调用
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void OnSetting(IRunningContext runningContext)
        {
        }

        #endregion

        #region 新增或修改后调用

        /// <summary>
        /// 新增或修改前调用
        /// </summary>
        /// <param name="runningContext"></param>
        void IMetaModel.OnSetted(IRunningContext runningContext)
        {
            OnSetted(runningContext);
        }

        /// <summary>
        /// 新增或修改后调用
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void OnSetted(IRunningContext runningContext)
        {
        }

        #endregion

        #region 删除前调用

        /// <summary>
        /// 删除前调用
        /// </summary>
        /// <param name="runningContext"></param>
        void IMetaModel.OnDeleting(IRunningContext runningContext)
        {
            OnDeleting(runningContext);
        }

        /// <summary>
        /// 删除前调用
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void OnDeleting(IRunningContext runningContext)
        {
        }

        #endregion

        #region 删除后调用

        /// <summary>
        /// 删除后调用
        /// </summary>
        /// <param name="runningContext"></param>
        void IMetaModel.OnDeleted(IRunningContext runningContext)
        {
            OnDeleted(runningContext);
        }

        /// <summary>
        /// 删除后调用
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void OnDeleted(IRunningContext runningContext)
        {
        }

        #endregion

        #region 表达式资源

        /// <summary>
        /// 
        /// </summary>
        public abstract ExpressionResource ExpressionResource
        {
            get;
        }

        /// <summary>
        /// 创建默认的元模型表达式资源提供器，模型应实现<see cref="IMetaModelEasyExpressionResource"/>接口
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IExpressionResourceProvider CreateMetaModelExpressionResourceProvider(IRunningContext runningContext)
        {
            return new MetaModelExpressionResourceProvider(runningContext, this);
        }

        /// <summary>
        /// 创建默认的元模型表达式资源提供器，传入变量属性数组和参数属性数组，通过放射方式从元模型中获取变量或参数
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="variables"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public IExpressionResourceProvider CreateMetaModelExpressionResourceProvider(IRunningContext runningContext, string[] variables, string[] parameters)
        {
            return new MetaModelExpressionResourceProvider(runningContext, this, variables, parameters);
        }

        #endregion

        #region 默认的表达式资源提供器

        /// <summary>
        /// 默认的表达式资源提供器，模型可实现<see cref="IMetaModelEasyExpressionResource"/>接口，或传入变量属性数组和参数属性数组
        /// </summary>
        internal sealed class MetaModelExpressionResourceProvider : AbstractMetaModelExpressionResourceProvider<IMetaModel>
        {
            private string[] variables;
            private string[] parameters;

            /// <summary>
            /// 
            /// </summary>
            public MetaModelExpressionResourceProvider()
            {
            }

            /// <summary>
            /// 提高效率的初始化方法，同时也可以避免服务启动时调用导致的服务循环启动错误。
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="metaModel"></param>
            public MetaModelExpressionResourceProvider(IRunningContext runningContext, IMetaModel metaModel): base(runningContext, metaModel)
            {
            }

            /// <summary>
            /// 提高效率的初始化方法，同时也可以避免服务启动时调用导致的服务循环启动错误。
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="metaModel"></param>
            /// <param name="variables"></param>
            /// <param name="parameters"></param>
            public MetaModelExpressionResourceProvider(IRunningContext runningContext, IMetaModel metaModel, string[] variables, string[] parameters): base(runningContext, metaModel, true)
            {
                this.variables = variables;
                this.parameters = parameters;
                CreateProviders(runningContext);
                SetInitialized();
            }

            /// <summary>
            /// 是否采用简便表达式资源接口
            /// </summary>
            private bool IsEasyExpressionResource
            {
                get => (variables == null || variables.Length == 0) && (parameters == null || parameters.Length == 0);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="metaModel"></param>
            /// <returns></returns>
            protected override IVariableSourceResourceProvider CreateVariableSource(IRunningContext runningContext, IMetaModel metaModel)
            {
                if (IsEasyExpressionResource)
                {
                    IMetaModelEasyExpressionResource easy = metaModel as IMetaModelEasyExpressionResource;
                    return easy == null ? null : new VariableSourceResourceProvider(easy);
                }
                else
                {
                    return new VariableSourceResource2Provider(runningContext, metaModel, variables);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="metaModel"></param>
            /// <returns></returns>
            protected override IParameterResourceProvider CreateParameter(IRunningContext runningContext, IMetaModel metaModel)
            {
                if (IsEasyExpressionResource)
                {
                    IMetaModelEasyExpressionResource easy = metaModel as IMetaModelEasyExpressionResource;
                    return easy == null ? null : new ParameterResourceProvider(easy);
                }
                else
                {
                    return new ParameterResource2Provider(runningContext, metaModel, parameters);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="arguments"></param>
            protected override void AppendArguments(Kernel kernel, List<string> arguments)
            {
                base.AppendArguments(kernel, arguments);
                arguments.Add(variables == null ? null : Plain.Serialize(variables));
                arguments.Add(parameters == null ? null : Plain.Serialize(parameters));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="arguments"></param>
            protected override void PostDeserialize(Kernel kernel, string[] arguments)
            {
                base.PostDeserialize(kernel, arguments);
                string variablesString = arguments[2],
                    parametersString = arguments[3];
                if (variablesString != null)
                {
                    variables = Plain.DeserializeStringArray(variablesString);
                }
                if (parametersString != null)
                {
                    parameters = Plain.DeserializeStringArray(parametersString);
                }
            }

            #region 变量源提供器，模型实现<see cref="IMetaModelEasyExpressionResource"/>接口

            /// <summary>
            /// 
            /// </summary>
            private sealed class VariableSourceResourceProvider : IVariableSourceResourceProvider
            {
                private readonly IMetaModelEasyExpressionResource metaModel;

                /// <summary>
                /// 
                /// </summary>
                /// <param name="metaModel"></param>
                public VariableSourceResourceProvider(IMetaModelEasyExpressionResource metaModel)
                {
                    this.metaModel = metaModel;
                }

                /// <summary>
                /// 获取指定数据源前缀的数据项资源
                /// </summary>
                /// <param name="sourcePrefix"></param>
                /// <param name="dataItemResource"></param>
                /// <returns></returns>
                public bool TryGet(string sourcePrefix, out DataItemResource dataItemResource)
                {
                    DataItemResource value;
                    if (metaModel.TryGetDataItemResource(sourcePrefix, out value))
                    {
                        if (value.IsVariableSource)
                        {
                            dataItemResource = value;
                            return true;
                        }
                    }

                    dataItemResource = null;
                    return false;
                }

                /// <summary>
                ///
                /// </summary>
                /// <returns></returns>
                public IEnumerator<DataItemResource> GetEnumerator()
                {
                    return new DataItemResourceVariableSourceEnumerator(metaModel.GetDataItemResourceEnumerator());
                }

                /// <summary>
                /// 
                /// </summary>
                /// <returns></returns>
                IEnumerator IEnumerable.GetEnumerator()
                {
                    return new DataItemResourceVariableSourceEnumerator(metaModel.GetDataItemResourceEnumerator());
                }
            }

            #endregion

            #region 变量源提供器，采用反射方式获取多个变量源

            /// <summary>
            /// 
            /// </summary>
            private sealed class VariableSourceResource2Provider : IVariableSourceResourceProvider
            {
                private readonly IMetaModel metaModel;
                private readonly DataItemResourceMap dataItemResources;

                /// <summary>
                /// 
                /// </summary>
                /// <param name="runningContext"></param>
                /// <param name="metaModel"></param>
                /// <param name="variables"></param>
                public VariableSourceResource2Provider(IRunningContext runningContext, IMetaModel metaModel, string[] variables)
                {
                    this.metaModel = metaModel;
                    dataItemResources = new DataItemResourceMap();
                    if (variables != null)
                    {
                        foreach(string variable in variables)
                        {
                            DataItemResource dataItemResource = Eval.Do<DataItemResource>(runningContext.Kernel, metaModel, variable);
                            dataItemResources.Add(dataItemResource);
                        }
                    }
                }

                /// <summary>
                /// 获取指定数据源前缀的数据项资源
                /// </summary>
                /// <param name="sourcePrefix"></param>
                /// <param name="dataItemResource"></param>
                /// <returns></returns>
                public bool TryGet(string sourcePrefix, out DataItemResource dataItemResource)
                {
                    return dataItemResources.TryGetValue(sourcePrefix, out dataItemResource);
                }

                /// <summary>
                ///
                /// </summary>
                /// <returns></returns>
                public IEnumerator<DataItemResource> GetEnumerator()
                {
                    return dataItemResources.GetEnumerator();
                }

                /// <summary>
                /// 
                /// </summary>
                /// <returns></returns>
                IEnumerator IEnumerable.GetEnumerator()
                {
                    return dataItemResources.GetEnumerator();
                }
            }

            #endregion

            #region 参数源提供器，模型实现<see cref="IMetaModelEasyExpressionResource"/>接口

            /// <summary>
            /// 
            /// </summary>
            private sealed class ParameterResourceProvider : IParameterResourceProvider
            {
                private readonly IMetaModelEasyExpressionResource metaModel;

                /// <summary>
                /// 
                /// </summary>
                /// <param name="metaModel"></param>
                public ParameterResourceProvider(IMetaModelEasyExpressionResource metaModel)
                {
                    this.metaModel = metaModel;
                }

                /// <summary>
                /// 获取指定名称的参数
                /// </summary>
                /// <param name="sourcePrefix"></param>
                /// <param name="parameter"></param>
                /// <returns></returns>
                public bool TryGet(string sourcePrefix, out IParameter parameter)
                {
                    DataItemResource dataItemResource;
                    if (metaModel.TryGetDataItemResource(sourcePrefix, out dataItemResource))
                    {
                        parameter = new DataItemResourceParameterWrapper(dataItemResource);
                        return true;
                    }

                    parameter = null;
                    return false;
                }

                /// <summary>
                ///
                /// </summary>
                /// <returns></returns>
                public IEnumerator<IParameter> GetEnumerator()
                {
                    return new DataItemResourceParameterEnumerator(metaModel.GetDataItemResourceEnumerator());
                }

                /// <summary>
                /// 
                /// </summary>
                /// <returns></returns>
                IEnumerator IEnumerable.GetEnumerator()
                {
                    return new DataItemResourceParameterEnumerator(metaModel.GetDataItemResourceEnumerator());
                }
            }

            #endregion

            #region 参数源提供器，采用反射方式获取多个参数源

            /// <summary>
            /// 
            /// </summary>
            private sealed class ParameterResource2Provider : IParameterResourceProvider
            {
                private readonly IMetaModel metaModel;
                private readonly DataItemResourceMap dataItemResources;

                /// <summary>
                /// 
                /// </summary>
                /// <param name="runningContext"></param>
                /// <param name="metaModel"></param>
                /// <param name="parameters"></param>
                public ParameterResource2Provider(IRunningContext runningContext, IMetaModel metaModel, string[] parameters)
                {
                    this.metaModel = metaModel;
                    dataItemResources = new DataItemResourceMap();
                    if (parameters != null)
                    {
                        foreach(string parameter in parameters)
                        {
                            DataItemResource dataItemResource = Eval.Do<DataItemResource>(runningContext.Kernel, metaModel, parameter);
                            dataItemResources.Add(dataItemResource);
                        }
                    }
                }

                /// <summary>
                /// 获取指定名称的参数
                /// </summary>
                /// <param name="sourcePrefix"></param>
                /// <param name="parameter"></param>
                /// <returns></returns>
                public bool TryGet(string sourcePrefix, out IParameter parameter)
                {
                    return dataItemResources.TryGetValue(sourcePrefix, out parameter);
                }

                /// <summary>
                ///
                /// </summary>
                /// <returns></returns>
                public IEnumerator<IParameter> GetEnumerator()
                {
                    return dataItemResources.GetParameterEnumerator();
                }

                /// <summary>
                /// 
                /// </summary>
                /// <returns></returns>
                IEnumerator IEnumerable.GetEnumerator()
                {
                    return dataItemResources.GetParameterEnumerator();
                }
            }

            #endregion
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level1"></param>
        /// <param name="level2"></param>
        /// <returns></returns>
        protected static MetaModelDependentLevel MaxDependentLevel(MetaModelDependentLevel level1, MetaModelDependentLevel level2)
        {
            return level1 < level2 ? level2 : level1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        protected static (MetaModelDependentLevel, IMetaModel) Max( params (MetaModelDependentLevel Level, IMetaModel MetaModel)[] values)
        {
            if (values.Length == 0)
            {
                return (MetaModelDependentLevel.None, null);
            }

            (MetaModelDependentLevel Level, IMetaModel MetaModel) breakable = (MetaModelDependentLevel.None, null);
            foreach(var value in values)
            {
                if (value.Level == MetaModelDependentLevel.Strong)
                {
                    return value;
                }
                else if (breakable.Level == MetaModelDependentLevel.None && value.Level == MetaModelDependentLevel.Breakable)
                {
                    breakable = value;
                }
            }

            return breakable;
        }

        #region 设计显示名称比较

        /// <summary>
        /// 创建设计显示名称比较方法
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Comparison<T> CreateDesigningDisplayNameComparer<T>(IRunningContext runningContext) where T: MetaModel
        {
            return new DesigningDisplayNameComparer<T>(runningContext).Compare;
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class DesigningDisplayNameComparer<T> where T: MetaModel
        {
            private readonly IRunningContext runningContext;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            public DesigningDisplayNameComparer(IRunningContext runningContext)
            {
                this.runningContext = runningContext;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="model1"></param>
            /// <param name="model2"></param>
            /// <returns></returns>
            public int Compare(T model1, T model2)
            {
                if (model1 == null)
                {
                    return model2 == null ? 0 : 1;
                }
                else if (model2 == null)
                {
                    return -1;
                }

                return Comparer<string>.Default.Compare(model1.GetDesigningDisplayName(runningContext), model2.GetDesigningDisplayName(runningContext));
            }
        }

        #endregion
    }
}
