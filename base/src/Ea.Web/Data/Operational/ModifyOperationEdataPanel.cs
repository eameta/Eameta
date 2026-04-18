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
using Ea.Acting;
using Ea.Data.Island;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Operational;
using Ea.Web.Operational;
using Ea.Xml;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 修改操作数据面板
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Modify))]
    [XmlSerializable]
    [Children]
    [GuidAttribute("1bb89603-d9c9-4994-9e25-d4b698b75e0f")] //0396b81bc9d994499e25d4b698b75e0f
    public class ModifyOperationEdataPanel : Control, IBentityOperationControl, IDataControl, IEntityReadonlyControl, INamingContainer
    {
        private ModifyOperation operation;
        ModifyOperationEdataPanelPrefilling prefilling;
        private ActionSet preprocess;

        private string prefillingTargetSourcePrefix;

        /// <summary>
        /// 
        /// </summary>
        public ModifyOperationEdataPanel()
            : base(DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb OperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private ModifyOperation ModifyOperation
        {
            get { return operation ??= GetOperation<ModifyOperation>(OperationId); }
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get { return ModifyOperation?.EntityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal Bentity Bentity
        {
            get { return ModifyOperation?.Bentity; }
        }

        /// <summary>
        /// 预处理流程
        /// </summary>
        public ActionSet Preprocess
        {
            get { return preprocess ??= new ActionSet(this) { PropertyName = nameof(Preprocess) }; }
            set
            {
                if (value != null)
                {
                    value.SetParentMetaModel(this);
                    value.PropertyName = nameof(Preprocess);
                }
                preprocess = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal string PrefillingTargetSourcePrefix
        {
            get
            {
                if (prefillingTargetSourcePrefix == null)
                {
                    prefillingTargetSourcePrefix = DataResource.Items.Get<Edata>(String.Empty).GlobalName;
                }
                return prefillingTargetSourcePrefix;
            }
        }

        /// <summary>
        /// 修改预装填
        /// </summary>
        public ModifyOperationEdataPanelPrefilling Prefilling
        {
            get { return prefilling ??= new() { Parent = this }; }
            set
            {
                prefilling = value;
                if (value != null)
                {
                    value.Parent = this;
                }
            }
        }

        /// <summary>
        /// 加入动作
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsModifyingAct
        {
            get;
            set;
        }

        /// <summary>
        /// 动作序列阶段
        /// </summary>
        [XmlIgnoreValue(ActSequenceStage.AfterMain)]
        public ActSequenceStage ActSequenceStage
        {
            get;
            set;
        } = ActSequenceStage.AfterMain;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Edata data = parent.Get<Edata>(DataName);

            // 预装填
            Prefill(data);

            if (!Preprocess.IsEmpty)
            {
                // 数据先加入数据上下文中，供表达式上下文调用
                current.Set(data);
                ExpressionContext expressionContext = CreateExpressionContext(current);
                Transact($"执行“{GetDesigningDisplayName(RunningContext)}”的“{GetPropertyString<ModifyOperationEdataPanel>(nameof(Preprocess))}”。", trc => Preprocess.Execute(trc, expressionContext));
            }

            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
            {
                dataIslandBatcher.Modify(data.DataKey, data.ToKeyValuePairs());
                dataIslandBatcher.Commit();
            }
            RunningContext.SaveDataIsland();

            data.UpdateBy(DataIsland);

            // 数据不再改变后，加入数据上下文中
            current.Set(data);
            current.Set(ModifyOperation.GetRuntimeWriteAccess(RunningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        private void Prefill(Edata data)
        {
            if (Prefilling == null || Prefilling.IsEmpty)
            {
                return;
            }

            Prefilling.EnsureInitialized(RunningContext);

            ExpressionContext expressionContext = CreateExpressionContext();
            expressionContext.VariableSources.Set(Prefilling.TargetSourcePrefix, data);

            Prefilling.Fill(RunningContext, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Edata>(ModifyOperation.ToSpecs()).Add<BentityRuntimeAccess>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            base.CollectControl(prodromal);

            if (IsModifyingAct)
            {
                ActSequence actSequence = DataContext.Get<ActSequence>();
                Edata data = DataContext.Get<Edata>();

                DataIsland.Set(data.DataKey, data.Diff());
                actSequence.Add(new ModifyOperationAct(ModifyOperation, data.Id), ActSequenceStage.AfterMain);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            Append(new Sheet().SetDynamicPresence(runningContext.Kernel.GetTypeId<EdataSheetEditDynamicPresence>()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            operation = runningContext.Service<IOperationService>().Get<ModifyOperation>(OperationId);
            prefilling?.EnsureInitialized(runningContext);
            preprocess?.Initialize(runningContext);
        }
    }
}