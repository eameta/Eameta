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

using Ea.Authorization.Data;
using Ea.Globalization;
using Ea.Meta;
using Ea.Operational;
using Ea.Xml;
using Ea.Data;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 权限点
    /// </summary>
    [XmlSerializable]
    [Guid("9cd77403-139b-4fdb-afcf-ff6d8b8f03b0")] //0374d79c9b13db4fafcfff6d8b8f03b0
    public sealed class PurviewPoint : PrimaryMetaModelWithDisplayNameCombIdentified, ITree
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = $"Authorization\\{nameof(PurviewPoint)}";

        private Module module;
        private PurviewPointCollection children;
        private List<Operation> operations = new List<Operation>();

        /// <summary>
        /// 
        /// </summary>
        public PurviewPoint()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="module"></param>
        internal PurviewPoint(Module module)
        {
            this.module = module;
            IsAutoModel = true;
        }

        /// <summary>
        /// 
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
            get { return module ?? Module.Unknow; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ParentId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public PurviewPoint Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 是否是互斥容器
        /// </summary>
        public bool IsExclusiveContainer
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是互斥权限点
        /// </summary>
        public bool IsExclusive
        {
            get;
            set;
        }

        #region ITree 接口成员

        /// <summary>
        /// 
        /// </summary>
        ITree ITree.Parent
        {
            get => Parent;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        int ITree.GetIndex()
        {
            return Parent == null ? -1 : Parent.Children.GetIndex(Id);
        }

        /// <summary>
        /// 
        /// </summary>
        ITreeCollection ITree.Children
        {
            get => Children;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public PurviewPointCollection Children
        {
            get => children ??= new PurviewPointCollection(this);
        }

        /// <summary>
        /// 启用操作授权（及可以独立对操作授权）
        /// </summary>
        [Obsolete]
        public bool EnableOperations
        {
            get;
            set;
        }

        /// <summary>
        /// 是否可授权
        /// </summary>
        public bool IsAuthorizable
        {
            get { return !Module.IsUnknow; }
        }

        /// <summary>
        /// 顺序数（用于排序）
        /// </summary>
        public int Ordinal
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IList<Operation> GetOperations(IRunningContext runningContext)
        {
            return runningContext.Service<IOperationService>().GetOperationsByGroup(Id);
        }

        #region 模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (Parent == null)
            {
                return Module?.DisplayName.Get(runningContext);
            }
            else
            {
                return $"{Parent.GetDesigningDisplayName(runningContext)}/{DisplayName.Get(runningContext)}";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(Id));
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

        #endregion

        #region 初始化

        /// <summary>
        /// 保存前校验排它关系：排它项必须有排它容器上级，排它容器的下级必须全部是排它项。
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetting(IRunningContext runningContext)
        {
            base.OnSetting(runningContext);

            IPurviewPointService service = runningContext.Service<IPurviewPointService>();
            PurviewPoint parent = Parent;
            if (parent == null && !ParentId.IsEmpty)
            {
                service.TryGet(ParentId, out parent);
            }

            if (IsExclusive && (parent == null || !parent.IsExclusiveContainer))
            {
                throw new ValidatingException("排它项的上级必须是排它容器。");
            }

            if (parent != null && parent.IsExclusiveContainer && !IsExclusive)
            {
                throw new ValidatingException("排它容器的下级必须是排它项。");
            }

            foreach (PurviewPoint child in service.Points)
            {
                if (child.Id == Id || child.ParentId != Id)
                {
                    continue;
                }

                if (IsExclusiveContainer && !child.IsExclusive)
                {
                    throw new ValidatingException(
                        String.Format("排它容器的下级“{0}”必须是排它项。", child.GetDesigningDisplayName(runningContext)));
                }

                if (!IsExclusiveContainer && child.IsExclusive)
                {
                    throw new ValidatingException(
                        String.Format("排它项“{0}”的上级必须是排它容器。", child.GetDesigningDisplayName(runningContext)));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (ModuleId == Comb.Empty)
            {
                module = GetDefaultModule(runningContext);
            }
            else
            {
                if (!runningContext.Service<IModuleService>().TryGet(ModuleId, out module))
                {
                    // 模块被删除
                    Logger.ErrorFormat("Module \"{0}\" is not exists.", ModuleId);
                    // 取默认模块
                    module = GetDefaultModule(runningContext);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private Module GetDefaultModule(IRunningContext runningContext)
        {
            return Module.Unknow;
        }

        #endregion
    }
}
