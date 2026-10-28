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
using System.Text;
using System.Xml;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 母版
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("48d77403-e552-4f7c-bbef-2fd7aef14642")] //0374d74852e57c4fbbef2fd7aef14642
    public sealed class MasterPagePresence : Presence, IMetaModelDisplayName
    {
        private Comb moduleId;
        private Module module;
        private MetaMultilingualText displayName;

        /// <summary>
        /// 
        /// </summary>
        public MasterPagePresenceKey MasterPagePresenceKey
        {
            get { return (MasterPagePresenceKey)Key; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public MetaMultilingualText DisplayName
        {
            get { return displayName ??= new MetaMultilingualText(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            if (string.IsNullOrEmpty(ModelComment))
            {
                return $"{kernel.Resource.GetString(typeof(MasterPagePresence))}：{DisplayName.Get(runningContext)}";
            }
            else
            {
                return $"{kernel.Resource.GetString(typeof(MasterPagePresence))}：{DisplayName.Get(runningContext)}（{ModelComment}）";
            }
        }

        /// <summary>
        /// 所属模块
        /// </summary>
        public Comb ModuleId
        {
            get { return moduleId; }
            set { moduleId = value; }
        }

        /// <summary>
        /// 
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
        protected override Control InternalCreateRoot(IRunningContext runningContext)
        {
            return new MasterPageHost(MasterPagePresenceKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            if (!runningContext.Service<IModuleService>().TryGet(ModuleId, out module))
            {
                module = Module.Unknow;
            }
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

            if (MetaUtil.IsSameKey(targetModel, Module))
            {
                return (MaxDependentLevel(level, MetaModelDependentLevel.Breakable), this);
            }
            return (MetaModelDependentLevel.None, this);
        }
    }
}
