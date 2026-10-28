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
    /// 新增操作数据面板
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Add))]
    [XmlSerializable]
    [Children]
    [GuidAttribute("274e7603-19f1-497c-a4ec-963024a5e855")] //03764e27f1197c49a4ec963024a5e855
    public sealed class AddOperationEdataPanel : Control, IBentityOperationControl, IEntityReadonlyControl, INamingContainer
    {
        private AddOperation operation;
        AddOperationEdataPanelPrefilling prefilling;
        private ActionSet preprocess;
        private Comb dataId;

        private string prefillingTargetSourcePrefix;

        /// <summary>
        /// 
        /// </summary>
        public AddOperationEdataPanel()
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
        private AddOperation AddOperation
        {
            get { return operation ??= GetOperation<AddOperation>(OperationId); }
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get { return AddOperation?.EntityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal Bentity Bentity
        {
            get { return AddOperation?.Bentity; }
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
        private Comb DataId
        {
            get
            {
                if (dataId.IsEmpty)
                {
                    Form.TryGet(UniqueId, out Comb value);
                    if (value.IsEmpty)
                    {
                        value = Comb.NewComb();
                    }
                    dataId = value;
                }
                return dataId;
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
        /// 新增预装填
        /// </summary>
        public AddOperationEdataPanelPrefilling Prefilling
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
        public bool IsAddingAct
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
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Edata data;
            if (!new DataIslandInquiry(RunningContext).TryGetForNew(RunningContext, new DataKey(Bentity.Entity.Sn, DataId), out data))
            {
                data = Bentity.CreateNew(RunningContext, DataId);

                // 先在数据岛中创建，避免装填导致数据状态不清
                DataIsland.Create(data.DataKey);
                DataIsland.Set(data.DataKey, data.Diff());

                // 预装填
                Prefill(data);

                if (!Preprocess.IsEmpty)
                {
                    // 数据先加入数据上下文中，供表达式上下文调用
                    current.Set(data);
                    ExpressionContext expressionContext = CreateExpressionContext(current);
                    Transact($"执行“{GetDesigningDisplayName(RunningContext)}”的“{GetPropertyString<AddOperationEdataPanel>(nameof(Preprocess))}”。", trc => Preprocess.Execute(trc, expressionContext));
                }

                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
                {
                    dataIslandBatcher.Create(data.DataKey, data.ToKeyValuePairs());
                    dataIslandBatcher.Commit();
                }
                RunningContext.SaveDataIsland();

                data.UpdateBy(DataIsland);
            }

            // 数据不再改变后，加入数据上下文中
            current.Set(data);
            current.Set(AddOperation.GetRuntimeWriteAccess(RunningContext));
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
            current.Add<Edata>(AddOperation.ToSpecs()).Add<BentityRuntimeAccess>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            base.RenderChildren(writer);
            if (IsRunningControl)
            {
                writer.RenderInputHidden(UniqueId, Plain.Serialize(DataContext.Get<Edata>().Id));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            base.CollectControl(prodromal);

            if (IsAddingAct)
            {
                ActSequence actSequence = DataContext.Get<ActSequence>();
                Edata data = DataContext.Get<Edata>();

                DataIsland.Set(data.DataKey, data.Diff());
                actSequence.Add(new AddOperationAct(AddOperation, data.Id), ActSequenceStage.AfterMain);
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
            operation = runningContext.Service<IOperationService>().Get<AddOperation>(OperationId);
            prefilling?.EnsureInitialized(runningContext);
            preprocess?.Initialize(runningContext);
        }
    }
}