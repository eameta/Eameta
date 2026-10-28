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
using System.Runtime.InteropServices;
using System.Web;
using Ea.Authorization;
using Ea.Concurrent;
using Ea.Web.Properties;
using Ea.Web.Data.Island;
using Ea.Web.UI.Presentation;
using Ea.Collections;
using System.Globalization;
using Ea.Text;
using System.Text;
using Ea.Deployment;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 响应者
    /// </summary>
    [GuidAttribute("39d77403-4e41-4515-a0d2-40a72f7caab9")] //0374d739414e1545a0d240a72f7caab9
    public sealed class Responder
    {
        /// <summary>
        /// 文本资源 - 无布局
        /// </summary>
        public const string RES_PRESENCE_NONE = "PresenceNone";

        private readonly ResponderPresenceKey presenceKey;
        private ResponderExtension extensionCache;

        /// <summary>
        /// 响应者
        /// </summary>
        /// <param name="mold"></param>
        /// <param name="id"></param>
        public Responder(ResponderMold mold, Comb id)
        {
            Mold = mold;
            Id = id;
            Key = new ResponderKey(mold.Id, id);
            Path = mold.Path;

            if (mold.IsMultiple)
            {
                string idString = id.ToString();
                Path = string.Concat(Path, Formatter.EXCALMATORY_MARK_CHAR, idString);
            }

            if (mold.IsSupportPresence)
            {
                presenceKey = new ResponderPresenceKey(mold.Id, id);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ResponderMold Mold
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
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
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool GetCanInvokeSso(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return GetExtensionImpl(runningContext).CanInvokeSso;
        }

        /// <summary>
        /// 响应者标识
        /// </summary>
        public ResponderKey Key
        {
            get;
        }

        /// <summary>
        /// 布局标识
        /// </summary>
        public ResponderPresenceKey PresenceKey
        {
            get
            {
                if (presenceKey == null)
                {
                    throw new PresenceException(Formatter.String(Resources.Ex_Ea_Web_Responsive_Responder_NotSupportPresence, Mold.Type));
                }
                return presenceKey;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <param name="exceptions"></param>
        /// <returns>是否已执行加载</returns>
        public bool LoadPresence(IRunningContext runningContext, Control root, out IList<Exception> exceptions)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(root), root);

            Presence presence;
            if (!PresenceKey.TryGet(runningContext, out presence))
            {
                // 布局尚未生成，不进行加载
                exceptions = null;
                return false;
            }

            exceptions = presence.Load(runningContext, root);
            return true;
        }

        /// <summary>
        /// 获取页面标题，没有定义标题时返回空引用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetPageTitle(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (Mold.Configurable && Mold.IsWebForm)
            {
                return GetExtensionImpl(runningContext).GetPageTitle(runningContext);
            }
            else
            {
                return GetDefaultPageTitle(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private string GetDefaultPageTitle(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(Mold.Type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ResponderExtension GetExtension(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return GetExtensionImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public T GetExtension<T>(IRunningContext runningContext) where T: ResponderExtension
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            try
            {
                return (T)GetExtensionImpl(runningContext);
            }
            catch(InvalidCastException ex)
            {
                throw new ResponderException(string.Format("\"{0}\"'s extension can not cast type to \"{1}\".", Mold.Type, typeof(T)), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private ResponderExtension GetExtensionImpl(IRunningContext runningContext)
        {
            return ConcurrentInitializer<ResponderExtension>.EnsureInitialized(ref extensionCache, delegate { return ResponderExtension.LoadOrCreate(runningContext, this); });
        }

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
            return CheckImpl(runningContext, Principal.Current, silence);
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
            return CheckImpl(runningContext, principal, silence);
        }

        /// <summary>
        /// 验证权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        private bool CheckImpl(IRunningContext runningContext, Principal principal, bool silence)
        {
            if (!Mold.CheckInternal(runningContext, principal, silence))
            {
                return false;
            }
            return GetExtensionImpl(runningContext).CheckInternal(runningContext, principal, silence);
        }

        #endregion

        #region 创建页面

        /// <summary>
        /// 创建页面布局根控件（仅用于设计页面布局）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal AbstractPageControl CreatePageControl(IRunningContext runningContext)
        {
            AbstractPageControl pageControl = Mold.CreatePageControl(runningContext, this);
            InitializePageControl(runningContext, pageControl);
            return pageControl;
        }

        /// <summary>
        /// 初始化页面控件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pageControl"></param>
        internal void InitializePageControl(IRunningContext runningContext, AbstractPageControl pageControl)
        {
            pageControl.DesignId = Id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="nonce"></param>
        /// <returns></returns>
        internal IHttpHandler CreateHandler(IRunningContext runningContext, Comb nonce)
        {
            object instance;
            IHttpHandler handler = Mold.CreateHandler(runningContext, this, out instance);

            AbstractPageControl pageControl = instance as AbstractPageControl;
            if (pageControl != null)
            {
                Page page = (Page)handler;
                page.Nonce = nonce;
                InitializePageControl(runningContext, pageControl);
                FormatPage(runningContext, nonce, page, pageControl);
                // 可设计布局应确保布局已提前加载，而不应该在运行时加载
                if (pageControl is AbstractDesignablePageControl designablePageControl)
                {
                    page.WithDesiningRunningContext(runningContext, () =>
                    {
                        designablePageControl.EnsureChildControls();
                    });
                }
            }

            return handler;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="nonce"></param>
        /// <param name="page"></param>
        /// <param name="pageControl"></param>
        /// <returns></returns>
        private void FormatPage(IRunningContext runningContext, Comb nonce, Page page, AbstractPageControl pageControl)
        {
            Kernel kernel = runningContext.Kernel;
            WebFormResponderExtension extension = GetExtension<WebFormResponderExtension>(runningContext);
            PageStyle pageStyle = extension.GetPageStyle();
            IPageFormat pageFormat = PageFormat.Instance;

            ControlCollection pageContainer = page.Controls;
            StringBuilder htmlBuilder = new StringBuilder()
                .AppendLine(pageFormat.DocType)
                .AppendLine($"<html lang=\"{CultureInfo.CurrentUICulture.Name}\">")
                .AppendLine(@"<head>
<meta charset=""utf-8"" />
<meta name=""viewport"" content=""width=device-width, initial-scale=1, shrink-to-fit=no""/>");
            if (!runningContext.Kernel.Credential.Verified
                && runningContext.Kernel.Status == KernelStatus.Normal
                && !ApplicationSpecification.GetInstance(runningContext).Credential.Verified)
            {
                htmlBuilder.AppendLine($"<!-- 易元中间件平台 {Kernel.Version}（仅限非商业用途） -->");
            }
            pageContainer.Add(new Literal(htmlBuilder.ToString()));
            pageContainer.Add(new HtmlHeadPlaceHolder());
            pageContainer.Add(new Literal("</head><body>"));

            // body容器
            PageRoot pageRoot = new PageRoot();
            pageContainer.Add(pageRoot);
            ControlCollection pageControlContainer = pageRoot.Controls;

            // 处理母版，加载母板布局，并替换当前页面容器为母板占位容器
            if (extension.MasterPageKey != null)
            {
                MasterPagePresence masterPagePresence = (MasterPagePresence)extension.MasterPageKey.Get(runningContext);
                Control masterPage = masterPagePresence.CreateRoot(runningContext);
                pageControlContainer.Add(masterPage);
                masterPagePresence.Load(runningContext, masterPage);

                MasterPagePlaceHolder masterPagePlaceHolder = MasterPagePlaceHolder.Find(masterPage);
                if (masterPagePlaceHolder != null)
                {
                    page.MasterPagePlaceHolder = masterPagePlaceHolder;
                    pageControlContainer = masterPagePlaceHolder.Controls;
                }
            }

            PageMain main = new PageMain();
            pageFormat.ProcessMain(runningContext, pageRoot, main, pageStyle, this);
            pageControlContainer.Add(main);
            pageControlContainer = main.Controls;

            // 页模版内嵌样式
            string pageInbuiltStyle = pageFormat.GetInbuiltStyle(runningContext, pageStyle, this);
            if (!string.IsNullOrEmpty(pageInbuiltStyle))
            {
                StringBuilder styleBuilder = new StringBuilder()
                    .AppendLine($"<style nonce=\"{nonce}\">")
                    .AppendLine(pageInbuiltStyle)
                    .AppendLine("</style>");
                pageControlContainer.Add(new Literal(styleBuilder.ToString()));
            }

            // 页内嵌样式
            if (!string.IsNullOrEmpty(extension.Css))
            {
                StringBuilder styleBuilder = new StringBuilder()
                    .AppendLine("<style nonce=\"{nonce}\">")
                    .AppendLine(extension.Css)
                    .AppendLine("</style>");
                pageControlContainer.Add(new Literal(styleBuilder.ToString()));
            }

            // 处理表单型页面，增加Form控件容器
            FormType formType = extension.GetFormType();
            if (formType != FormType.None)
            {
                HtmlForm form = new HtmlForm();
                form.Type = formType;
                form.IsPage = true;
                pageControlContainer.Add(form);
                pageControlContainer = form.Controls;

                // 数据岛标识
                if (extension.GetEnableDataIsland())
                {
                    pageControlContainer.Add(new DataIslandInput());
                }
            }

            pageControlContainer = WithPageStyleContainer(pageControlContainer, pageStyle);
            pageControlContainer.Add(pageControl);

            // 如果是布局型页面，则加入布局初始化器
            if (Mold.IsSupportPresence)
            {
                Type presencePageCreationType = ResponderMold.GetManager(kernel).PresencePageCreationType;
                if (presencePageCreationType != null)
                {
                    Control control = kernel.CreateInstance<Control>(presencePageCreationType);
                    pageControlContainer.Add(control);
                    ((IResponderPresencePageCreation) control).RegisterPageControl((AbstractDesignablePageControl)pageControl);
                }
            }

            // 加入页面设计入口（当页面可配置或者页面布局可配置时允许加入）
            // 呈现为工具条形式
            if (!Mold.DisableDesignEntry && Mold.Configurable && extension.ShowDesignEntry
                && kernel.Properties.ConfigurationSection.Designable
                && Principal.Current.IsInRole(SystemRoles.Designers))
            {
                Type pageDesignToolbarType = ResponderMold.GetManager(kernel).PageDesignEntryType;
                if (pageDesignToolbarType != null)
                {
                    Control pageDesignToolbar = kernel.CreateInstance<Control>(pageDesignToolbarType);
                    ((IPageDesignEntry) pageDesignToolbar).RegisterPageControl(pageControl);
                    pageControlContainer.Add(pageDesignToolbar);
                }
            }

            // 在PageRoot后面插入
            pageRoot.Parent.Controls.Add(new Literal(new StringBuilder().Append(pageFormat.BodyEnd).Append(pageFormat.HtmlEnd).ToString()));
        }

        /// <summary>
        /// 确保包裹需要的容器控件
        /// </summary>
        /// <param name="pageControlContainer"></param>
        /// <param name="pageStyle"></param>
        /// <returns></returns>
        public static ControlCollection WithPageStyleContainer(ControlCollection pageControlContainer, PageStyle pageStyle)
        {
            if ((pageStyle & PageStyle.Fluid) > 0)
            {
                // 流式布局
                if ((pageStyle & (PageStyle.Height100 | PageStyle.Height100R)) > 0)
                {
                    // 整高
                    HtmlDiv fluidHeight100Container = new HtmlDiv()
                        .AddCss(LayoutCssName.ContainerFluid, DisplayCssName.DFlex, FlexCssName.FlexColumn, SizingCssName.H100)
                        .AppendTo<HtmlDiv>(pageControlContainer);
                    pageControlContainer = fluidHeight100Container.Controls;
                }
                else
                {
                    // 非整高
                    HtmlDiv fluidContainer = new HtmlDiv()
                        .AddCss(LayoutCssName.ContainerFluid)
                        .AppendTo<HtmlDiv>(pageControlContainer);
                    pageControlContainer = fluidContainer.Controls;
                }
            }
            else if ((pageStyle & PageStyle.Container) > 0)
            {
                // 普通容器
                HtmlDiv container = new HtmlDiv()
                    .AddCss(LayoutCssName.Container)
                    .AppendTo<HtmlDiv>(pageControlContainer);
                pageControlContainer = container.Controls;
            }
            return pageControlContainer;
        }

        #endregion

        #region 静态帮助方法

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Responder Get<T>(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof (T));
            return mold.InternalGetResponder(runningContext, mold.Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Responder Get(IRunningContext runningContext, Type type)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(type), type);
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(type);
            return mold.InternalGetResponder(runningContext, mold.Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static Responder Get(IRunningContext runningContext, ResponderKey key)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(key.MoldId);
            return mold.InternalGetResponder(runningContext, key.ResponderId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="moldId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static Responder Get(IRunningContext runningContext, Comb moldId, Comb id)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(moldId);
            return mold.InternalGetResponder(runningContext, id);
        }

        #endregion

        #region 排序

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Comparison<Responder> CreateComparison(IRunningContext runningContext)
        {
            return CompareUtil.CreateComparison<Responder>(runningContext, Compare);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder1"></param>
        /// <param name="responder2"></param>
        /// <returns></returns>
        public static int Compare(IRunningContext runningContext, Responder responder1, Responder responder2)
        {
            ResponderExtension ext1 = responder1.GetExtension(runningContext),
                ext2 = responder2.GetExtension(runningContext);
            int result = string.Compare(ext1.GetDesigningDisplayName(runningContext), ext2.GetDesigningDisplayName(runningContext), true, CultureInfo.CurrentUICulture);
            if (result != 0)
            {
                return result;
            }

            return string.Compare(ext1.MetaPath, ext2.MetaPath, true, CultureInfo.InvariantCulture);
        }

        #endregion
    }
}