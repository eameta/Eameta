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
using Ea.Data;
using Ea.Extensive;
using Ea.Meta;
using Ea.Web.Authorization;
using Ea.Web.Css;
using Ea.Web.Mold;
using Ea.Web.Properties;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Web;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 响应者模版
    /// </summary>
    [GuidAttribute("15d77403-0054-4c7a-98fe-55886719d715")] //0374d71554007a4c98fe55886719d715
    public sealed class ResponderMold
    {
        /// <summary>
        /// 
        /// </summary>
        internal static readonly Type DefaultResponderType = typeof (Default);

        private readonly Type multipleResponderProcessorType;
        private readonly bool isWebForm;
        private readonly QueryStringCollection queryStrings;
        private readonly IList<string> cssResources;

        private readonly bool hasExtension;
        private readonly bool isDesign;
        private readonly SystemRoles systemRoles;
        private readonly DataResource dataResource;

        #region 创建

        /// <summary>
        /// 响应者模版
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="type"></param>
        internal ResponderMold(Kernel kernel, Type type)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif

            Type = type;
            Id = kernel.GetTypeId(Type);
            IsDefault = Type == typeof(Default);

            IsLogging = Type.FullName.StartsWith(typeof(Logging.LogDetail).Namespace + ".");

            ApiAttribute apiAttr = Util.GetSingleAttribute<ApiAttribute>(Type, false);
            if (apiAttr != null)
            {
                IsApi = true;
                ApiMethod = apiAttr.Method;
                ApiInputType = apiAttr.InputType;
                ApiInputJsonGetterType = apiAttr.InputJsonGetterType;
                ApiOutputType = apiAttr.OutputType;
                ApiOutputJsonGetterType = apiAttr.OutputJsonGetterType;
            }

            // 多响应者
            MultipleResponderAttribute multipleResponderAttribute = Util.GetSingleAttribute<MultipleResponderAttribute>(Type, false);
            if (multipleResponderAttribute != null)
            {
                IsMultiple = true;
                multipleResponderProcessorType = multipleResponderAttribute.ProcessorType;
            }
            else
            {
                SingleResponderKey = new ResponderKey(Id, Id);
            }

            // 响应者扩展
            ResponderExtensionAttribute extensionAttribute = Util.GetSingleAttribute<ResponderExtensionAttribute>(Type, false);
            if (extensionAttribute != null)
            {
                ExtensionType = extensionAttribute.ExtensionType;
                Category = extensionAttribute.Category;
            }

            // 响应内容模式
            ResponseExceptionAttribute exceptionAttribute = Util.GetSingleAttribute<ResponseExceptionAttribute>(Type, true);
            if (exceptionAttribute != null)
            {
                ExceptionResponseHandler = kernel.CreateInstance<IExceptionResponseHandler>(exceptionAttribute.HandlerType);
            }

            // Url重写
            UrlRewritingAttribute urlRewritingAttribute = Util.GetSingleAttribute<UrlRewritingAttribute>(Type, false);
            if (urlRewritingAttribute != null)
            {
                UrlRewritingRegex = urlRewritingAttribute.Regex;
                UrlRewritingReplace = urlRewritingAttribute.Replace;
                UrlRewritingPattern = urlRewritingAttribute.Pattern;
            }

            isWebForm = typeof (AbstractPageControl).IsAssignableFrom(Type);

            if (isWebForm)
            {
                object[] attrs = Type.GetCustomAttributes(typeof (PageTypeAttribute), true);
                if (attrs.Length == 0)
                {
                    // 默认为MDI页面
                    PageType = PageType.Mdi;
                    PageStyle = PageStyle.Fluid;
                    FormType = FormType.Normal;
                    DisableCss = false;
                    DisableJs = false;
                }
                else
                {
                    PageTypeAttribute attr = (PageTypeAttribute) attrs[0];
                    PageType = attr.DefaultType;
                    PageStyle = attr.PageStyle;
                    FormType = attr.FormType;
                    DisableCss = attr.DisableCss;
                    DisableJs = attr.DisableJs;
                    DisableDesignEntry = attr.DisableDesignEntry;
                    EnableDataIsland = attr.EnableDataIsland;
                    NewWindow = attr.NewWindow;
                }
            }

            PresenceAttribute presenceAttribute = Util.GetSingleAttribute<PresenceAttribute>(Type, false);
            IsSupportPresence = (presenceAttribute != null);

            DesignIgnore = Type.GetCustomAttributes(typeof (DesignIgnoreAttribute), true).Length > 0;
            Obsolete = Util.ContainsAttribute<ObsoleteAttribute>(Type, false);

            if (Type == DefaultResponderType)
            {
                Path = string.Empty;
            }
            else if (Type.IsNested)
            {
                Path = Type.FullName.ToLower().Replace("+", "-");
            }
            else
            {
                Path = Type.FullName.ToLower();
            }

            queryStrings = new QueryStringCollection(Type);

            cssResources = CssResource.InternalParseReferences(Type).AsReadOnly();

            hasExtension = (ExtensionType != null);

            // 系统角色权限限制
            systemRoles = new ResponderMoldSystemRolesParser(Type).Roles;
            // 设计类插件的响应者默认限制系统角色为系统角色
            if ((kernel.Addin.Get(Type.Assembly).AddinTypes & AddinTypes.Design) > 0)
            {
                systemRoles |= SystemRoles.Designers;
            }
            // 仅设计页面
            isDesign = systemRoles == SystemRoles.Designers;

            HasModuleCheckSkip = Util.ContainsAttribute<ModuleCheckSkipAttribute>(Type, true);

            // 数据资源
            dataResource = new DataResource(Id);
            queryStrings.InternalInitialize(kernel, this, dataResource);
        }

        #endregion

        #region 属性

        /// <summary>
        /// 唯一标识
        /// </summary>
        public Comb Id { get; }

        /// <summary>
        /// 模版类型
        /// </summary>
        public Type Type
        {
            get;
        }

        /// <summary>
        /// 是否是默认页
        /// </summary>
        public bool IsDefault
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsMultiple
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsSingle
        {
            get { return !IsMultiple; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ResponderKey SingleResponderKey
        {
            get;
        }

        #region API相关属性

        /// <summary>
        /// 是否为API
        /// </summary>
        public bool IsApi
        {
            get;
        }

        /// <summary>
        /// API请求方式
        /// </summary>
        public Ea.Net.WebRequestMethod ApiMethod
        {
            get;
        }

        /// <summary>
        /// API输入类型
        /// </summary>
        public Type ApiInputType
        {
            get;
        }

        /// <summary>
        /// API输入的Json格式范例获取器类型，必须实现接口<see cref="IKernelGetter"/>
        /// </summary>
        public Type ApiInputJsonGetterType
        {
            get;
        }

        /// <summary>
        /// API输出类型
        /// </summary>
        public Type ApiOutputType
        {
            get;
        }

        /// <summary>
        /// API输出的Json格式范例获取器类型，必须实现接口<see cref="IKernelGetter"/>
        /// </summary>
        public Type ApiOutputJsonGetterType
        {
            get;
        }

        #endregion

        /// <summary>
        /// 是否是日志类页面
        /// </summary>
        public bool IsLogging
        {
            get;
        }

        /// <summary>
        /// 响应者扩展类型
        /// </summary>
        public Type ExtensionType
        {
            get;
        }

        /// <summary>
        /// 响应者分类
        /// </summary>
        public ResponderCategory Category
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否为设计类页面
        /// </summary>
        public bool IsDesign
        {
            get { return isDesign; }
        }

        /// <summary>
        /// 是否可配置（仅实现了扩展才可配置）
        /// </summary>
        public bool Configurable
        {
            get { return hasExtension; }
        }

        /// <summary>
        /// URL重写正则，不用开头的^
        /// </summary>
        public string UrlRewritingRegex
        {
            get;
        }

        /// <summary>
        /// URL重写替换，不含路径，只含?后的参数部分，不含参数
        /// </summary>
        public string UrlRewritingReplace
        {
            get;
        }

        /// <summary>
        /// 样板，即按照样板创建
        /// </summary>
        public string UrlRewritingPattern
        {
            get;
        }

        /// <summary>
        /// 是否是WebForm类型响应者
        /// </summary>
        public bool IsWebForm
        {
            get { return isWebForm; }
        }

        /// <summary>
        /// 页面类型
        /// </summary>
        public PageType PageType
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public PageStyle PageStyle
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public FormType FormType
        {
            get;
        }

        /// <summary>
        /// 异常响应处理器
        /// </summary>
        public IExceptionResponseHandler ExceptionResponseHandler
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool DisableCss
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool DisableJs
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool DisableDesignEntry
        {
            get;
        }

        /// <summary>
        /// 是否支持自定义布局（类型上有布局特征，就表示支持自定义布局）
        /// </summary>
        public bool IsSupportPresence
        {
            get;
        }

        /// <summary>
        /// 设计忽略（设计时忽略本页面，一般系统级页面可以利用本属性来防止不必要的干扰）
        /// </summary>
        public bool DesignIgnore
        {
            get;
        }

        /// <summary>
        /// 废弃
        /// </summary>
        public bool Obsolete
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Path
        {
            get;
        }

        /// <summary>
        /// 是否有模块权限跳过检查特征
        /// </summary>
        public bool HasModuleCheckSkip
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public QueryStringCollection QueryStrings
        {
            get { return queryStrings; }
        }

        /// <summary>
        /// CSS样式表资源集合
        /// </summary>
        public IList<string> CssResources
        {
            get { return cssResources; }
        }

        /// <summary>
        /// 系统角色限制
        /// </summary>
        public SystemRoles SystemRoles
        {
            get { return systemRoles; }
        }

        /// <summary>
        /// 启用数据岛
        /// </summary>
        public NullableBoolean EnableDataIsland
        {
            get;
        }

        /// <summary>
        /// 新窗口打开
        /// </summary>
        public bool NewWindow
        {
            get;
        }

        #endregion

        #region 验证权限

        /// <summary>
        /// 验证权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        public bool Check(IRunningContext runningContext, bool silence)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return CheckInternal(runningContext, Principal.Current, silence);
        }

        /// <summary>
        /// 验证权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        internal bool CheckInternal(IRunningContext runningContext, Principal principal, bool silence)
        {
            // 设计类页面仅在开启设计时允许访问
            if (IsDesign && !runningContext.Kernel.Properties.ConfigurationSection.Designable)
            {
                if (silence)
                {
                    return false;
                }
                throw new UnauthorizedException(Resources.Ex_Ea_Web_Responsive_ResponderMold_CheckAuthorization_IsNotDesignable);
            }

            // 非设计角色不能进入设计类页面
            if (!principal.IsInRole(systemRoles))
            {
                if (silence)
                {
                    return false;
                }
                throw new UnauthorizedException(Formatter.String(Resources.Ex_Ea_Web_Responsive_ResponderMold_CheckAuthorization_SystemRoles, runningContext.GetString(systemRoles)));
            }
            return true;
        }

        /// <summary>
        /// 是否跳过模块权限验证，针对不可配置的系统页面及其他可配置的特殊页面（如：首页、单点登录接口页等）
        /// </summary>
        /// <param name="module"></param>
        /// <returns></returns>
        internal bool IsSkipModuleCheck(Module module)
        {
            return (!Configurable && module.IsUnknow) || HasModuleCheckSkip;
        }

        #endregion

        /// <summary>
        /// 获取页面模型所在的插件
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public Addin GetAddin(Kernel kernel)
        {
            return kernel.Addin.Get(Type.Assembly);
        }

        /// <summary>
        /// 数据资源
        /// </summary>
        public DataResource DataResource
        {
            get { return dataResource; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        internal AbstractPageControl CreatePageControl(IRunningContext runningContext, Responder responder)
        {
            return runningContext.Kernel.CreateInstance<AbstractPageControl>(Type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        internal IHttpHandler CreateHandler(IRunningContext runningContext, Responder responder, out object instance)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(responder);
            Debug.Assert(responder.Mold == this);
#endif

            instance = runningContext.Kernel.CreateInstance(Type);

            if (instance is AbstractHttpHandler httpHandler)
            {
                // 同步 HttpHandler
                httpHandler.Responder = responder;
                return new HttpHandler(httpHandler);
            }
            else if (instance is AbstractAsyncHttpHandler asyncHttpHandler)
            {
                // 异步 HttpHandler
                asyncHttpHandler.Responder = responder;
                return new AsyncHttpHandler(asyncHttpHandler);
            }

            // 页面
            Page page = new Page();
            page.InternalResponder = responder;
            return page;
        }

        /// <summary>
        /// 获取显示名，没有在资源中定义显示名时，以类型全名替代。
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string GetDisplayName(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.Resource.GetString(Type) ?? Type.FullName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responderId"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        internal bool InternalTryGetResponder(IRunningContext runningContext, Comb responderId, out Responder responder)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif
            if (IsMultiple)
            {
                return TryGetMultiple(runningContext, responderId, out responder);
            }

            responder = GetSingle(runningContext);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responderId"></param>
        /// <returns></returns>
        internal Responder InternalGetResponder(IRunningContext runningContext, Comb responderId)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif
            return IsMultiple ? GetMultiple(runningContext, responderId) : GetSingle(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal ICollection<Responder> GetResponders(IRunningContext runningContext)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
#endif
            return IsMultiple ? (ICollection<Responder>) GetMultipleResponders(runningContext).Values : new List<Responder>(new Responder[] {GetSingle(runningContext)});
        }

        /// <summary>
        /// 获取依附的缓存数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public T GetItems<T>(IRunningContext runningContext, string key)
        {
            object value = GetMultipleItems(runningContext)[key];
            return (T)value;
        }

        #region 表达式上下文和数据上下文

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <param name="expressionContext"></param>
        public void ProcessExpressionContext(IRunningContext runningContext, HttpContext httpContext, ExpressionContext expressionContext)
        {
            QueryStrings.InitializeExpressionContext(runningContext, httpContext, expressionContext);
        }

        /// <summary>
        /// 创建数据上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public DataContext CreateDataContext(IRunningContext runningContext, HttpContext httpContext)
        {
            DataContext dataContext = new DataContext(DataResource, null, Comb.Empty, 0);
            QueryStrings.InitializeDataContext(runningContext, dataContext, httpContext);
            return dataContext;
        }

        #endregion

        #region 多响应获取

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responderId"></param>
        /// <returns></returns>
        private Responder GetMultiple(IRunningContext runningContext, Comb responderId)
        {
            try
            {
                return GetMultipleResponders(runningContext)[responderId];
            }
            catch (KeyNotFoundException ex)
            {
                throw new ResponderException(Formatter.String(Resources.Ex_Ea_Web_Responsive_ResponderMold_ResponderNotFoundByKey, Type, Plain.Serialize(responderId)), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responderId"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        private bool TryGetMultiple(IRunningContext runningContext, Comb responderId, out Responder responder)
        {
            return GetMultipleResponders(runningContext).TryGetValue(responderId, out responder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private Dictionary<Comb, Responder> GetMultipleResponders(IRunningContext runningContext)
        {
            return runningContext.Service<IResponderCacheService>().GetMultiple(runningContext, Id, LoadOrCreateMultiple,
                multipleResponderProcessorType == null ? null : runningContext.Kernel.CreateInstance<IMultipleResponderProcessor>(multipleResponderProcessorType));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private Dictionary<string, object> GetMultipleItems(IRunningContext runningContext)
        {
            return runningContext.Service<IResponderCacheService>().GetMultipleItems(runningContext, Id, LoadOrCreateMultiple,
                multipleResponderProcessorType == null ? null : runningContext.Kernel.CreateInstance<IMultipleResponderProcessor>(multipleResponderProcessorType));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private Dictionary<Comb, Responder> LoadOrCreateMultiple(IRunningContext runningContext)
        {
            string metaPathRoot = GetMataPathRoot();
            Dictionary<Comb, Responder> dictionary = new Dictionary<Comb, Responder>();
            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, metaPathRoot, MetaSearchDepth.Children, true, true))
            {
                Comb responderId = runningContext.Plain.Deserialize<Comb>(metaItem.Name);
                Responder responder = new Responder(this, responderId);
                dictionary.Add(responderId, responder);
            }
            return dictionary;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal string GetMataPathRoot()
        {
            return MetaUtil.Combine(ResponderExtension.META_PATH_ROOT, Plain.Serialize(Id));
        }

        #endregion

        #region 单响应获取

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        private Responder GetSingle(IRunningContext runningContext)
        {
            return runningContext.Service<IResponderCacheService>().GetSingle(runningContext, Id, LoadOrCreateSingle);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private Responder LoadOrCreateSingle(IRunningContext runningContext)
        {
            return new Responder(this, Id);
        }

        #endregion

        #region 工具方法 - 获取管理器

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static ResponderMoldManager GetManager(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            return kernel.ObjectPool.GetSingleton<ResponderMoldManager>(delegate { return new ResponderMoldManager(kernel); });
        }

        #endregion
    }
}