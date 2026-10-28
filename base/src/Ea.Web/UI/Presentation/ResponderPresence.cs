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
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Meta;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(ResponderExtension), typeof(SnippetPresence))]
    [XmlSerializable]
    [GuidAttribute("bcd77403-fba7-4d41-9c2f-818cfff79c45")] //0374d7bca7fb414d9c2f818cfff79c45
    public sealed class ResponderPresence : Presence
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private Module module;

        /// <summary>
        /// 
        /// </summary>
        public ResponderPresenceKey ResponderPresenceKey
        {
            get { return (ResponderPresenceKey) Key; }
        }

        /// <summary>
        /// 所属模块
        /// </summary>
        public override Module Module
        {
            get { return module; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return Responder.Get(runningContext, ResponderPresenceKey.MoldId, ResponderPresenceKey.ResponderId)
                .GetExtension(runningContext).GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Control InternalCreateRoot(IRunningContext runningContext)
        {
            Responder responder = Responder.Get(runningContext, ResponderPresenceKey.MoldId, ResponderPresenceKey.ResponderId);
            return responder.CreatePageControl(runningContext);
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Responder responder = Responder.Get(runningContext, ResponderPresenceKey.MoldId, ResponderPresenceKey.ResponderId);
            ResponderExtension responderExtension = responder.GetExtension(runningContext);
            module = responderExtension.Module;
            if (Content.Root != null)
            {
                Content.Root.As<AbstractDesignablePageControl>().SetDesigningResponderExtension(responderExtension).IsDesigningControl = true;
            }
            Content.InternalInitialize(runningContext);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected override void BeforeDesigningLoad(IRunningContext runningContext, Control root)
        {
            base.BeforeDesigningLoad(runningContext, root);
            Responder responder = Responder.Get(runningContext, ResponderPresenceKey.MoldId, ResponderPresenceKey.ResponderId);
            root.As<AbstractDesignablePageControl>().SetDesigningResponderExtension(responder.GetExtension(runningContext));
            root.InternalInitialize(runningContext);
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

            // 响应者扩展
            if (targetModel is ResponderExtension responderExtension)
            {
                if (responderExtension.Responder.PresenceKey == ResponderPresenceKey)
                {
                    return (MetaModelDependentLevel.Strong, this);
                }
                return (level, model);
            }

            // 自定义控件
            if (targetModel is SnippetPresence snippetPresence)
            {
                Control owner = null;
                Content.Root.Recursive(control =>
                {
                    // 页面布局中引用了自定义控件
                    if (control.ReferencingPresenceKey == snippetPresence.SnippetPresenceKey)
                    {
                        owner = control;
                        return false;
                    }
                    return true;
                });
                if (owner != null)
                {
                    // 依赖由引用该自定义控件的下级控件持有
                    return (MetaModelDependentLevel.Breakable, owner);
                }
            }

            return (level, model);
        }
    }
}