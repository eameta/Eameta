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

using Ea.Data;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Acting
{
    /// <summary>
    /// 预定义动作集
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8d178803-987e-4cfc-b3e1-2088a1ff5b60")] //0388178d7e98fc4cb3e12088a1ff5b60
    public sealed class PredefinedActionSet: PrimaryMetaModelWithDisplayNameCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = $"Acting{MetaUtil.PATH_SEPARATOR}Predefined";

        private DataResourceDeclaration sourceDeclaration;
        private ActionSet actionSet;

        /// <summary>
        /// 所属模块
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
            get;
            private set;
        }

        /// <summary>
        /// 数据资源声明，这里有要确保装填目标加入到声明中
        /// </summary>
        public DataResourceDeclaration SourceDeclaration
        {
            get { return sourceDeclaration ??= InitializeSourceDeclaration(new DataResourceDeclaration()); }
            set { sourceDeclaration = InitializeSourceDeclaration(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="drd"></param>
        /// <returns></returns>
        private DataResourceDeclaration InitializeSourceDeclaration(DataResourceDeclaration drd)
        {
            if (drd == null)
            {
                return drd;
            }

            drd.PropertyName = nameof(SourceDeclaration);
            if (drd.OwnerId.IsEmpty)
            {
                drd.OwnerId = Id;
            }
            drd.SetParentMetaModel(this);
            drd.MultiEnable = false;
            return drd;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsAsync
        {
            get => ActionSet.IsAsync;
            set => ActionSet.IsAsync = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public ActionSet ActionSet
        {
            get { return actionSet ?? SetActionSet(new ActionSet()); }
            set
            {
                SetActionSet(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(ActionSet);
            }
            return actionSet = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Id.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (!ModuleId.IsEmpty && runningContext.Service<IModuleService>().TryGet(ModuleId, out Module module))
            {
                Module = module;
            }
            else
            {
                Module = Module.Unknow;
            }

            SourceDeclaration.Initialize(runningContext);
            SourceDeclaration.AddToResource(runningContext, ExpressionResource);
            ExpressionResource.ToReadOnly();

            ActionSet.Initialize(runningContext);
        }
    }
}
