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
using Ea.Data;
using Ea.Xml;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("c4d57403-ebdf-45fc-b5fd-46967d21e4db")] //0374d5c4dfebfc45b5fd46967d21e4db
    public sealed class BentityTriggersSpecification : PrimaryMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = $"Data\\BentityTriggers";

        private BentityTriggerSpecificationCollection addingBefores;
        private BentityTriggerSpecificationCollection addingAfters;
        private BentityTriggerSpecificationCollection modifyingBefores;
        private BentityTriggerSpecificationCollection modifyingAfters;
        private BentityTriggerSpecificationCollection deletingBefores;
        private BentityTriggerSpecificationCollection deletingAfters;

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetCount()
        {
            return AddingBefores.Count + AddingAfters.Count
                     + ModifyingBefores.Count + ModifyingAfters.Count
                     + DeletingBefores.Count + DeletingAfters.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityTriggerSpecificationCollection AddingBefores
        {
            get { return addingBefores ??= new BentityTriggerSpecificationCollection(this, nameof(AddingBefores), DataTriggerStage.Before); }
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityTriggerSpecificationCollection AddingAfters
        {
            get { return addingAfters ??= new BentityTriggerSpecificationCollection(this, nameof(AddingAfters), DataTriggerStage.After); }
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityTriggerSpecificationCollection ModifyingBefores
        {
            get { return modifyingBefores ??= new BentityTriggerSpecificationCollection(this, nameof(ModifyingBefores), DataTriggerStage.Before); }
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityTriggerSpecificationCollection ModifyingAfters
        {
            get { return modifyingAfters ??= new BentityTriggerSpecificationCollection(this, nameof(ModifyingAfters), DataTriggerStage.After); }
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityTriggerSpecificationCollection DeletingBefores
        {
            get { return deletingBefores ??= new BentityTriggerSpecificationCollection(this, nameof(DeletingBefores), DataTriggerStage.Before); }
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityTriggerSpecificationCollection DeletingAfters
        {
            get { return deletingAfters ??= new BentityTriggerSpecificationCollection(this, nameof(DeletingAfters), DataTriggerStage.After); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, EntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            Bentity bentity = runningContext.Service<IBentityService>().Get(EntityName);
            return Formatter.String(runningContext.Kernel, UsualTextTemplate.Dot0_1, GetType(), bentity.DisplayName.Get(runningContext));
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            IEnumerable<IDataTrigger> triggers = runningContext.Service<IDataTriggerService>().GetTriggersByEntity(EntityName);

            foreach (IDataTrigger trigger in triggers)
            {
                RegisterTrigger(trigger);
            }

            AddingBefores.Initialize(runningContext);
            ModifyingBefores.Initialize(runningContext);
            DeletingBefores.Initialize(runningContext);

            AddingAfters.Initialize(runningContext);
            ModifyingAfters.Initialize(runningContext);
            DeletingAfters.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="trigger"></param>
        private void RegisterTrigger(IDataTrigger trigger)
        {
            if (trigger.DataStatus == DataStatus.New)
            {
                if (trigger.Stage == DataTriggerStage.Before)
                {
                    AddingBefores.RegisterTrigger(trigger);
                }
                else
                {
                    AddingAfters.RegisterTrigger(trigger);
                }
            }
            else if (trigger.DataStatus == DataStatus.Existing)
            {
                if (trigger.Stage == DataTriggerStage.Before)
                {
                    ModifyingBefores.RegisterTrigger(trigger);
                }
                else
                {
                    ModifyingAfters.RegisterTrigger(trigger);
                }
            }
            else
            {
                if (trigger.Stage == DataTriggerStage.Before)
                {
                    DeletingBefores.RegisterTrigger(trigger);
                }
                else
                {
                    DeletingAfters.RegisterTrigger(trigger);
                }
            }
        }

        #endregion
    }
}
