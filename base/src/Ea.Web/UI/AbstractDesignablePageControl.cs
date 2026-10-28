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
using Ea.Data;
using Ea.Web.Responsive;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 带布局页面型控件基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class AbstractDesignablePageControl<T> : AbstractDesignablePageControl where T : ResponderExtension
    {
        private T responderExtension;

        /// <summary>
        /// 获取响应者扩展
        /// </summary>
        public T GetResponderExtension()
        {
            return responderExtension ??= (T) Responder.GetExtension(RunningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            responderExtension = (T) Responder.GetExtension(runningContext);
        }
    }

    /// <summary>
    /// 带布局页面型控件基类
    /// </summary>
    public abstract class AbstractDesignablePageControl : AbstractPageControl
    {
        private Responder designingResponder;
        private ResponderExtension designingResponderExtension;
        private bool presenceLoaded;

        /// <summary>
        /// 带布局页面型控件基类
        /// </summary>
        protected AbstractDesignablePageControl() : base(DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 页面型控件基类
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected AbstractDesignablePageControl(DataResourceCreatingType dataResourceCreatingType)
            : base(dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 响应者（设计状态和运行状态分别有不同的处理）
        /// </summary>
        [XmlIgnore]
        public override Responder Responder
        {
            get { return IsDesigningControl ? designingResponder : base.Responder; }
        }

        /// <summary>
        /// 响应者扩展（设计状态和运行状态分别有不同的处理）
        /// </summary>
        [XmlIgnore]
        public override ResponderExtension ResponderExtension => IsDesigningControl ? designingResponderExtension : base.ResponderExtension;

        /// <summary>
        /// 设置设计状态下的响应者
        /// </summary>
        /// <param name="responder"></param>
        internal AbstractDesignablePageControl SetDesigningResponderExtension(ResponderExtension responderExtension)
        {
            designingResponderExtension = responderExtension;
            designingResponder = responderExtension.Responder;
            return this;
        }

        /// <summary>
        /// 当前声明的布局标识
        /// </summary>
        protected override sealed PresenceKey DeclearingPresenceKey
        {
            get { return Responder.Mold.IsSupportPresence ? Responder.PresenceKey : null; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public bool PresenceLoaded
        {
            get { return presenceLoaded; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            // 考虑去掉，布局应该在创建后加载
            EnsureChildControls();
            if (!PresenceLoaded)
            {
                // 没有加载布局时停止执行，避免发生错误（特别是不能调用查询表达式资源，会引发异常）
                // 未加载布局之前初始化数据上下文，也会丢失自定义的数据源
                return;
            }

            base.DataContextInitialize(parent, current);
        }

        #region 创建子控件

        /// <summary>
        /// 创建子控件
        /// </summary>
        protected internal override sealed void CreateChildControls()
        {
            presenceLoaded = LoadPresence();
        }

        /// <summary>
        /// 载入布局
        /// </summary>
        private bool LoadPresence()
        {
            if (IsDesignable || !Responder.Mold.IsSupportPresence)
            {
                return false;
            }

            IList<Exception> exceptions;
            if (Responder.LoadPresence(RunningContext, this, out exceptions))
            {
                if (exceptions != null)
                {
                    foreach (Exception exception in exceptions)
                    {
                        Register(exception);
                    }
                }
                return true;
            }

            OnLoadedEmptyPresence();
            return false;
        }

        /// <summary>
        /// 当加载了空布局之后调用
        /// </summary>
        protected virtual void OnLoadedEmptyPresence()
        {
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModels"></param>
        protected override void FindMetaModels(IRunningContext runningContext, List<IMetaModel> metaModels)
        {
            base.FindMetaModels(runningContext, metaModels);
            if (Responder.Mold.Configurable)
            {
                Responder.GetExtension(runningContext).RegisterMetaModel(runningContext, metaModels);
            }
        }
    }
}