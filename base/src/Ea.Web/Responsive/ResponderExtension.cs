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
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Meta;
using Ea.Text;
using Ea.Web.Properties;
using Ea.Web.Responsive.RequestParams;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using FormatWith;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class ResponderExtension<T> : ResponderExtension where T: AbstractDesignablePageControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected ResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="responderId"></param>
        protected ResponderExtension(Kernel kernel, Comb responderId): base(kernel, typeof(T), responderId)
        {
        }
    }

    /// <summary>
    /// 响应者扩展，用于描述页面的可自定义特征
    /// </summary>
    [MetaModelRequires(typeof(Module))]
    [GuidAttribute("38d77403-de3f-4528-a883-91dcb57b8ee7")] //0374d7383fde2845a88391dcb57b8ee7
    public class ResponderExtension : PrimaryMetaModelWithDisplayName, IByModule
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = WebUtil.META_PATH_SEGMENT_WEB + MetaUtil.PATH_SEPARATOR + "ResponderExtension";

        private Comb responderMoldId;
        private Comb responderId;
        private RequestParameterCollection requestParameters;
        private ActionSet beforeReadyActionSet;
        private string urlRewritingPattern;

        private Module module;
        private ExpressionResource expressionResource;

        /// <summary>
        /// 
        /// </summary>
        public ResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="moldType"></param>
        /// <param name="responderId"></param>
        protected ResponderExtension(Kernel kernel, Type moldType, Comb responderId)
        {
            ArgumentValidation.CheckEmpty(nameof(responderId), responderId);
            ResponderMoldId = ResponderMold.GetManager(kernel).Get(moldType).Id;
            ResponderId = responderId;
        }

        /// <summary>
        /// 页面标题动态计算
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool DisplayNameEvaluable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal string GetPageTitle(IRunningContext runningContext)
        {
            if (IsMetaModel)
            {
                string title = DisplayName.Get(runningContext);
                if (DisplayNameEvaluable && !string.IsNullOrEmpty(title))
                {
                    title = new DynamicText(title).Evaluate(runningContext, ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext, false)));
                }
                return string.IsNullOrEmpty(title) ? GetDefaultPageTitle(runningContext) : title;
            }
            else
            {
                // 虽然可自定义，但没有自定义
                return GetDefaultPageTitle(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual string GetDefaultPageTitle(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(Responder.Mold.Type);
        }

        /// <summary>
        /// 响应者模板标识
        /// </summary>
        public Comb ResponderMoldId
        {
            get { return responderMoldId; }
            set
            {
                responderMoldId = value;
                ClearMetaPath();
            }
        }

        /// <summary>
        /// 响应者标识
        /// </summary>
        public Comb ResponderId
        {
            get { return responderId; }
            set
            {
                responderId = value;
                ClearMetaPath();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Responder Responder
        {
            get;
            internal set;
        }

        #region Url重写

        /// <summary>
        /// Url重写模板，据此生成重写配置用的Regex和Replacement
        /// </summary>
        [XmlIgnoreValue("")]
        public string UrlRewritingPattern
        {
            get => urlRewritingPattern ?? Responder?.Mold?.UrlRewritingPattern;
            set => urlRewritingPattern = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal UrlRewritingItem GetUrlRewritingItem()
        {
            if (string.IsNullOrWhiteSpace(UrlRewritingPattern))
            {
                return null;
            }

            string pattern = UrlRewritingPattern.Trim();
            HashSet<string> parameters = new();
            string regex = pattern.FormatWith((parameter, format) =>
            {
                DataType parameterDataType = null;

                if (Responder.Mold.QueryStrings.TryGet(parameter, out QueryString queryString))
                {
                    parameterDataType = queryString.DataType;
                }
                else if (RequestParameters.TryGet(parameter, out RequestParameter requestParameter))
                {
                    parameterDataType = requestParameter.DataType;
                }

                if (parameterDataType == null)
                {
                    // 请求参数不存在，保持原状
                    return new ReplacementResult(true, $"{{{parameter}}}");
                }

                parameters.Add(parameter);
                return new ReplacementResult(true, GetRegex(parameter, parameterDataType));
            });

            StringBuilder replaceBuilder = new(Responder.Path);
            if (parameters.Count > 0)
            {
                bool first = true;
                foreach(string parameter in parameters)
                {
                    if (first)
                    {
                        replaceBuilder.Append('?');
                        first = false;
                    }
                    else
                    {
                        replaceBuilder.Append('&');
                    }
                    replaceBuilder.Append(parameter).Append('=').Append($"${{{parameter}}}");
                }
            }

            return new UrlRewritingItem()
            {
                Regex = "^" + regex + "$",
                Replace = replaceBuilder.ToString(),
                Pattern = pattern,
                ResponderKey = Responder.Key
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        private static string GetRegex(string name, DataType dataType)
        {
            if (dataType is StringType stringType)
            {
                return $"(?<{name}>[.]{{1,{stringType.Length}}})";
            }
            else if (dataType is CombType)
            {
                return $"(?<{name}>[0-9a-fA-F]{{32}})";
            }
            else if (dataType is DataKeyType)
            {
                return $"?<{name}>([0-9]{1,7}\\.[0-9a-fA-F]{{32}})";
            }
            else if (dataType is BooleanType)
            {
                return $"?<{name}>([01]{{1}}|true|false)";
            }
            else if (dataType is Int32Type
                || dataType is Int64Type
                || dataType is Int16Type)
            {
                return $"(?<{name}>[0-9]+)";
            }
            else if (dataType is DecimalType
                || dataType is DoubleType
                || dataType is SingleType)
            {
                return $"(?<{name}>[0-9\\.]+)";
            }
            else
            {
                throw new NotSupportedException($"Url rewriting isnot support {dataType} parameter.");
            }
        }

        #endregion

        /// <summary>
        /// 特别指定所属模块
        /// </summary>
        public Comb AssignedModuleId
        {
            get;
            set;
        }

        /// <summary>
        /// 所属模块（优先采用特别指定模块，否则采用系统默认模块）
        /// </summary>
        public Module Module
        {
            get { return module ?? Module.Unknow; }
        }

        /// <summary>
        /// 能发起单点登录认证（无身份认证且本属性为真的页面可以发起单点登录认证）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool CanInvokeSso
        {
            get;
            set;
        }

        /// <summary>
        /// 启用客户端缓存（即相同路径及参数时直接使用缓存，不再请求服务器端）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool EnableClientCache
        {
            get;
            set;
        }

        /// <summary>
        /// 启用数据岛
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool EnableDataIsland
        {
            get { return false; }
            set {}
        }

        /// <summary>
        /// 获取启用数据岛
        /// </summary>
        /// <returns></returns>
        public bool GetEnableDataIsland()
        {
            if (EnableDataIsland)
            {
                return true;
            }

            if (Responder.Mold.EnableDataIsland != NullableBoolean.Null)
            {
                return Responder.Mold.EnableDataIsland == NullableBoolean.True;
            }
            return false;
        }

        /// <summary>
        /// 启用模块权限检查
        /// </summary>
        [XmlIgnoreValue(true)]
        public virtual bool EnableModuleCheck
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual bool IsSkipModuleCheck(IRunningContext runningContext)
        {
            return Responder.Mold.IsSkipModuleCheck(Module) || !EnableModuleCheck;
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是整高布局
        /// </summary>
        /// <returns></returns>
        public virtual bool IsHeight100()
        {
            return false;
        }

        /// <summary>
        /// 显示设计入口
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool ShowDesignEntry
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 请求参数集合
        /// </summary>
        public RequestParameterCollection RequestParameters
        {
            get { return requestParameters ??= new RequestParameterCollection(this); }
        }

        /// <summary>
        /// 数据资源
        /// </summary>
        /// <returns></returns>
        internal DataResource DataResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public ExpressionContext CreateExpressionContext(IRunningContext runningContext, HttpContext httpContext)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            Responder.Mold.QueryStrings.InitializeExpressionContext(runningContext, httpContext, expressionContext);
            RequestParameters.InitializeExpressionContext(runningContext, httpContext, expressionContext);
            return expressionContext;
        }

        /// <summary>
        /// 创建数据上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public DataContext CreateDataContext(IRunningContext runningContext, HttpContext httpContext)
        {
            DataContext dataContext = new DataContext(DataResource, Responder.Mold.CreateDataContext(runningContext, httpContext), Comb.Empty, 0);
            RequestParameters.InitializeDataContext(runningContext, dataContext, httpContext);
            return dataContext;
        }

        /// <summary>
        /// 页面准备前动作集
        /// </summary>
        public ActionSet BeforeReadyActionSet
        {
            get
            {
                if (beforeReadyActionSet == null)
                {
                    ActionSet value = new ActionSet();
                    value.SetParentMetaModel(this);
                    value.PropertyName = nameof(BeforeReadyActionSet);
                    beforeReadyActionSet = value;
                }
                return beforeReadyActionSet;
            }
            set
            {
                if (value != null)
                {
                    value.SetParentMetaModel(this);
                    value.PropertyName = nameof(BeforeReadyActionSet);
                }
                beforeReadyActionSet = value;
            }
        }

        #region 验证权限

        /// <summary>
        /// 验证权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        internal bool CheckInternal(IRunningContext runningContext, Principal principal, bool silence)
        {
            return CheckImpl(runningContext, principal, silence);
        }

        /// <summary>
        /// 验证权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected virtual bool CheckImpl(IRunningContext runningContext, Principal principal, bool silence)
        {
            return CheckModuleImpl(runningContext, principal, silence) && CheckPrecondition(runningContext, principal, silence);
        }

        /// <summary>
        /// 验证模块权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected virtual bool CheckModuleImpl(IRunningContext runningContext, Principal principal, bool silence)
        {
            return IsSkipModuleCheck(runningContext) || Module.Check(runningContext, principal, silence);
        }

        /// <summary>
        /// 验证先决条件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected bool CheckPrecondition(IRunningContext runningContext, Principal principal, bool silence)
        {
            if (Expression.IsNullOrEmpty(Precondition))
            {
                return true;
            }

            if (Precondition.Evaluate<bool>(runningContext, ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext))))
            {
                return true;
            }

            return UnauthorizedException.ReturnOrThrow(silence, Resources.TypeRes_Ea_Web_Responsive_ResponderExtension_NotMeetPreconditionMessage);
        }

        #endregion

        #region 元模型相关方法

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
            return MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(responderMoldId), Plain.Serialize(responderId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return DisplayName.Get(runningContext) ?? runningContext.Kernel.Resource.GetString(Responder.Mold.Type) ?? Responder.Mold.Type.Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetted(IRunningContext runningContext)
        {
            base.OnSetted(runningContext);

            // 这里考虑实现精准的局部刷新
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

            // 用于设计时直接通过Xml定义克隆模型的情况
            if (Responder == null)
            {
                ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(ResponderMoldId);
                Responder = mold.InternalGetResponder(runningContext, ResponderId);
            }

            InitializeModule(runningContext);
            DataResource = new DataResource(ResponderId, Responder.Mold.DataResource, DataResourceCreatingType.Inherit);
            RequestParameters.InternalInitialize(runningContext, DataResource);
            expressionResource = ExpressionResource.Create(runningContext);
            expressionResource.Providers.Add(new ExpressionResourceProvider(DataResource, Responder.Key));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeModule(IRunningContext runningContext)
        {
            if (AssignedModuleId != Comb.Empty)
            {
                Module assignedModule;
                if (runningContext.Service<IModuleService>().TryGet(AssignedModuleId, out assignedModule))
                {
                    module = assignedModule;
                }
            }

            if (module == null)
            {
                module = GetDefaultModule(runningContext) ?? Module.Unknow;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual Module GetDefaultModule(IRunningContext runningContext)
        {
            return Module.Unknow;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="models"></param>
        public void RegisterMetaModel(IRunningContext runningContext, ICollection<IMetaModel> models)
        {
            InnerRegisterMetaModel(runningContext, models);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="models"></param>
        protected virtual void InnerRegisterMetaModel(IRunningContext runningContext, ICollection<IMetaModel> models)
        {
            models.Add(this);

            if (!Module.IsUnknow)
            {
                models.Add(Module);
            }

            if (Responder.Mold.IsSupportPresence)
            {
                Presence presence;
                if (Responder.PresenceKey.TryGet(runningContext, out presence))
                {
                    models.Add(presence);
                }
            }
        }

        #endregion

        #region 事件处理

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnDeleting(IRunningContext runningContext)
        {
            base.OnDeleting(runningContext);

            // 同步删除布局
            if (Responder.Mold.IsSupportPresence)
            {
                Presence presence;
                if (Responder.PresenceKey.TryGet(runningContext, out presence))
                {
                    runningContext.Execute(MetaUtil.CreateDeleteCommand(presence));
                }
            }
        }

        #endregion

        #region 静态方法 - 加载或创建响应者扩展

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        internal static ResponderExtension LoadOrCreate(IRunningContext runningContext, Responder responder)
        {
            ResponderMold mold = responder.Mold;
            ResponderExtension extension = null;
            string metaPath = MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(mold.Id), Plain.Serialize(responder.Id));

            // 获取初始化中的响应者扩展
            if (runningContext.TryGetTemporary(metaPath, out IPrimaryMetaModel initializingModel))
            {
                return (ResponderExtension)initializingModel;
            }

            // 这里判断一下内核情况，尽可能确保页面能正常响应
            if (mold.Configurable)
            {
                if (MetaUtil.TryGetEvery(runningContext, metaPath, false, out MetaItem metaItem))
                {
                    try
                    {
                        extension = metaItem.Deserialize<ResponderExtension>(runningContext.Kernel);
                    }
                    catch (Exception ex)
                    {
                        if (runningContext.Kernel.SkipMetaError)
                        {
                            Logger.Error(String.Format("MetaItem {0} fail to create {1}.", metaItem.Path, typeof(ResponderExtension).FullName), ex);
                        }
                        else
                        {
                            throw;
                        }
                    }
                }
            }

            if (extension == null)
            {
                if (mold.ExtensionType != null)
                {
                    extension = runningContext.Kernel.CreateInstance<ResponderExtension>(mold.ExtensionType);
                }
                else
                {
                    if (mold.IsWebForm)
                    {
                        extension = new WebFormResponderExtension();
                    }
                    else
                    {
                        extension = new ResponderExtension();
                    }
                }
                extension.ResponderId = responder.Id;
                extension.ResponderMoldId = mold.Id;
            }

            extension.Responder = responder;
            runningContext.SetTemporary(extension);
            try
            {
                ((IPrimaryMetaModel)extension).Initialize(runningContext);
            }
            catch (Exception ex)
            {
                if (runningContext.Kernel.SkipMetaError && extension.MetaModelSource != MetaModelSource.None)
                {
                    Logger.Error(extension, String.Format("Failed to initialize. MoldType = {0} MetaPath = ({1}){2}", responder.Mold.Type, extension.MetaModelSource, extension.MetaPath), ex);
                }
                else
                {
                    throw;
                }
            }
            return extension;
        }

        #endregion

        #region 表达式资源提供器

        /// <summary>
        /// 表达式资源提供器
        /// </summary>
        internal sealed class ExpressionResourceProvider : DataResourceToExpressionResourceProvider
        {
            private ResponderKey responderKey;
            private DataResource dataResource;

            /// <summary>
            /// 
            /// </summary>
            public ExpressionResourceProvider()
            {
            }

            /// <summary>
            /// 控件表达式资源提供器
            /// </summary>
            /// <param name="dataResource"></param>
            /// <param name="responderKey"></param>
            public ExpressionResourceProvider(DataResource dataResource, ResponderKey responderKey)
            {
                this.dataResource = dataResource;
                this.responderKey = responderKey;
                SetInitialized();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            protected override void InnerInitialize(IRunningContext runningContext)
            {
                base.InnerInitialize(runningContext);

                if (dataResource != null)
                {
                    return;
                }

                Responder responder = Responder.Get(runningContext, responderKey);
                dataResource = responder.GetExtension(runningContext).DataResource;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override DataResource DataResource
            {
                get { return dataResource; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="arguments"></param>
            protected override void PostDeserialize(Kernel kernel, string[] arguments)
            {
                base.PostDeserialize(kernel, arguments);
                responderKey = kernel.Plain.Deserialize<ResponderKey>(arguments[1]);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="arguments"></param>
            protected override void AppendArguments(Kernel kernel, List<string> arguments)
            {
                base.AppendArguments(kernel, arguments);
                arguments.Add(kernel.Plain.Serialize(responderKey));
            }
        }

        #endregion
    }
}
