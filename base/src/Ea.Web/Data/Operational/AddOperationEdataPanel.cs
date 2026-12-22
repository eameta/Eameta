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

using Ea.Acting;
using Ea.Data.Island;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Operational;
using Ea.Web.Authentication;
using Ea.Web.Operational;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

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
        AddOperationEdataPanelPostfilling postfilling;
        private ActionSet preprocess;
        private ActionSet postprocess;
        private Comb dataId;

        private string fillingTargetSourcePrefix;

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
        [AdvancedProperty]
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
        /// 后处理流程（后装填之后执行）
        /// </summary>
        [AdvancedProperty]
        public ActionSet Postprocess
        {
            get { return postprocess ??= new ActionSet(this) { PropertyName = nameof(Postprocess) }; }
            set
            {
                if (value != null)
                {
                    value.SetParentMetaModel(this);
                    value.PropertyName = nameof(Postprocess);
                }
                postprocess = value;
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
        internal string FillingTargetSourcePrefix
        {
            get
            {
                if (fillingTargetSourcePrefix == null)
                {
                    fillingTargetSourcePrefix = DataResource.Items.Get<Edata>(String.Empty).GlobalName;
                }
                return fillingTargetSourcePrefix;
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
        /// 新增后装填（提交收集数据后执行）
        /// </summary>
        public AddOperationEdataPanelPostfilling Postfilling
        {
            get { return postfilling ??= new() { Parent = this }; }
            set
            {
                postfilling = value;
                if (value != null)
                {
                    value.Parent = this;
                }
            }
        }

        /// <summary>
        /// 动作生成：为真时进入动作生成分支，否则进入普通数据收集分支
        /// </summary>
        [XmlIgnoreValue(false)]
        [PropertyDesigner(InstantSaving = true)]
        public bool IsAddingAct
        {
            get;
            set;
        }

        /// <summary>
        /// 动作生成先决条件（为空表示无先决条件）
        /// </summary>
        [PropertyDesigner(IgnoreDynamicPredict = typeof(IgnoreDynamicIsNotAddingAct), DataType2 = typeof(LogicalExpression))]
        public Expression AddingActPrecondition
        {
            get;
            set;
        }

        /// <summary>
        /// 动作序列阶段
        /// </summary>
        [XmlIgnoreValue(ActSequenceStage.AfterMain)]
        [PropertyDesigner(IgnoreDynamicPredict = typeof(IgnoreDynamicIsNotAddingAct))]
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
        /// 后装填
        /// </summary>
        /// <param name="data">装填目标数据</param>
        private void Postfill(Edata data)
        {
            if (Postfilling == null || Postfilling.IsEmpty)
            {
                return;
            }

            Postfilling.EnsureInitialized(RunningContext);

            ExpressionContext expressionContext = CreateExpressionContext(DataContext);
            expressionContext.VariableSources.Set(Postfilling.TargetSourcePrefix, data);

            Postfilling.Fill(RunningContext, expressionContext);
        }

        /// <summary>
        /// 后处理
        /// </summary>
        private void ProcessPostprocess()
        {
            if (Postprocess.IsEmpty)
            {
                return;
            }

            ExpressionContext expressionContext = CreateExpressionContext(DataContext);
            Transact($"执行“{GetDesigningDisplayName(RunningContext)}”的“{GetPropertyString<AddOperationEdataPanel>(nameof(Postprocess))}”。", trc => Postprocess.Execute(trc, expressionContext));
        }

        /// <summary>
        /// 获取动作生成先决条件的估值结果（未配置先决条件时视为满足）
        /// </summary>
        /// <returns></returns>
        private bool EvaluateAddingActPrecondition()
        {
            if (Expression.IsNullOrEmpty(AddingActPrecondition))
            {
                return true;
            }

            ExpressionContext expressionContext = CreateExpressionContext(DataContext);
            return AddingActPrecondition.Evaluate<bool>(RunningContext, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Items.Add<Edata>(string.Empty, string.Empty)
                .AddDisplayName(new PlainMultilingualText("面板新增数据"))
                .AddSpecs(AddOperation.ToSpecs());
            current.Add<BentityRuntimeAccess>();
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
            if (IsAddingAct)
            {
                CollectForAddingAct(prodromal);
            }
            else
            {
                CollectForData(prodromal);
            }
        }

        /// <summary>
        /// 普通数据收集分支
        /// </summary>
        /// <param name="prodromal">预收集</param>
        private void CollectForData(bool prodromal)
        {
            base.CollectControl(prodromal);

            // 预收集不是正式提交，不执行后装填、后处理
            if (prodromal)
            {
                return;
            }

            Edata data = DataContext.Get<Edata>();

            // 后装填
            Postfill(data);

            // 后处理
            ProcessPostprocess();
        }

        /// <summary>
        /// 动作生成分支
        /// </summary>
        /// <param name="prodromal">预收集</param>
        private void CollectForAddingAct(bool prodromal)
        {
            base.CollectControl(prodromal);

            // 预收集不是正式提交，不执行后装填、后处理、动作生成
            if (prodromal)
            {
                return;
            }

            Edata data = DataContext.Get<Edata>();

            // 后装填
            Postfill(data);

            // 后处理
            ProcessPostprocess();

            // 数据写入数据岛，供动作执行时使用
            DataIsland.Set(data.DataKey, data.Diff());

            // 动作生成先决条件不满足时，只跳过生成动作
            if (!EvaluateAddingActPrecondition())
            {
                return;
            }

            ActSequence actSequence = DataContext.Get<ActSequence>();
            actSequence.Add(new AddOperationAct(AddOperation, data.Id), ActSequenceStage);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            Append(new FormPanel().SetDynamicPresence(runningContext.Kernel.GetTypeId<EdataSheetEditDynamicPresence>()));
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
            postfilling?.EnsureInitialized(runningContext);
            preprocess?.Initialize(runningContext);
            postprocess?.Initialize(runningContext);
        }

        #region 属性动态忽略判断器

        /// <summary>
        /// 
        /// </summary>
        private sealed class IgnoreDynamicIsNotAddingAct : IControlPropertyIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="controlAnatomy"></param>
            /// <param name="propertyAnatomy"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
            {
                AddOperationEdataPanel control = (AddOperationEdataPanel)instance;
                return !control.IsAddingAct;
            }
        }

        #endregion
    }
}