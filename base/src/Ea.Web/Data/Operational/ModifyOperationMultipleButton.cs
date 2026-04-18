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
using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Filling;
using Ea.Data.Island;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Mold.Entitic;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 多次修改操作按钮
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Modify))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.Button)]
    [GuidAttribute("923e9b03-23b8-45b6-a5b5-2aeffeddbe16")] //039b3e92b823b645a5b52aeffeddbe16
    public class ModifyOperationMultipleButton : BentityOperationMultipleButton<ModifyOperation>
    {
        private DataItemResource fillingTargetDataItemResource;
        private ExpressionResource fillingExpressionResource;
        private DataResourceMapping predefinedFillingMapping;

        private ModifyOperationMultipleButtonFilling filling;

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource FillingExpressionResource
        {
            get => fillingExpressionResource;
        }

        /// <summary>
        /// 
        /// </summary>
        public string FillingTargetSourcePrefix
        {
            get => fillingTargetDataItemResource.GlobalName;
        }

        /// <summary>
        /// 预装填（预定义）
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(PredefinedFilling), Data1 = nameof(EntityName), InstantSaving = true)]
        public Comb PredefinedFillingId
        {
            get;
            set;
        }

        /// <summary>
        /// 数据资源映射，将当前表达式上下文转换为预定义装填的表达式上下文
        /// </summary>
        /// Data1：预定义装填
        /// Data2：预定义装填的表达式资源
        [PropertyDesigner(Data1 = nameof(PredefinedFillingId), Data2 = nameof(FillingExpressionResource))]
        public DataResourceMapping PredefinedFillingMapping
        {
            get
            {
                if (predefinedFillingMapping == null)
                {
                    predefinedFillingMapping = new DataResourceMapping();
                    AfterSetPredefinedFillingMapping(predefinedFillingMapping);
                }
                return predefinedFillingMapping;
            }
            set
            {
                predefinedFillingMapping = value;
                if (value != null)
                {
                    AfterSetPredefinedFillingMapping(value);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private void AfterSetPredefinedFillingMapping(DataResourceMapping value)
        {
            value.PropertyName = nameof(PredefinedFillingMapping);
            value.SetParentMetaModel(this);
        }

        /// <summary>
        /// 新增装填
        /// </summary>
        public ModifyOperationMultipleButtonFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                filling = value;
                if (value != null)
                {
                    value.Parent = this;
                }
            }
        }

        /// <summary>
        /// 结束时回发
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool PostBackEnd
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!DataContext.Contains<BatchChoice>())
            {
                Visible = false;
                return;
            }

            BatchChoice batchChoice = DataContext.Get<BatchChoice>();

            UrlBuilder urlBuilder = UrlBuilder.Create<ModifyOperationMultipleExecute>(Kernel)
                .Add(ModifyOperationMultipleExecute.PARAM_OPERATION, Operation.Id);
            Fill(urlBuilder);

            AddAttribute("ea-url", urlBuilder.ToAbsoluteUrl(RunningContext, Request));
            AddAttribute("ea-param-name-key", ModifyOperationMultipleExecute.PARAM_KEY);
            AddAttribute("ea-input", batchChoice.InputClientId);
            AddAttribute("ea-postback-end", PostBackEnd ? "1" : "0");

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".multipleButton();"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="urlBuilder"></param>
        private void Fill(UrlBuilder urlBuilder)
        {
            if (Filling.IsEmpty && PredefinedFillingId.IsEmpty)
            {
                return;
            }

            // 确保已初始化
            if (FillingExpressionResource == null)
            {
                Initialize(RunningContext);
            }

            Filling.EnsureInitialized(RunningContext);

            DataPrefilling dataPrefilling = new();
            dataPrefilling.PredefinedFillingId = PredefinedFillingId;
            if (!PredefinedFillingId.IsEmpty)
            {
                PredefinedFilling predefinedFilling = Service<IPredefinedFillingService>().Get(PredefinedFillingId);
                ExpressionContext expressionContext = new ExpressionContext(CreateExpressionContext(), PredefinedFillingMapping);
                dataPrefilling.PredefinedSources = predefinedFilling.SourceDeclaration.CollectValues(RunningContext, expressionContext);
            }
            if (!Filling.IsEmpty)
            {
                dataPrefilling.FillingKey = MetaUtil.BuildKey(Filling);
                ExpressionContext expressionContext = CreateExpressionContext();
                dataPrefilling.Sources = Filling.CollectSourceValues(RunningContext, expressionContext);
            }

            urlBuilder.Add(ModifyOperationMultipleExecute.PARAM_FILLING, dataPrefilling);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            fillingTargetDataItemResource = DataItemResource.Create<Edata>(false, DesignId, nameof(Filling), string.Empty)
                .AddSpecs(Bentity.ToSpecs())
                .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(typeof(BentityFilling), nameof(BentityFilling.TargetBentity)));
            fillingExpressionResource = new ExpressionResource(ExpressionResource);
            fillingExpressionResource.Providers.Add(new VariableExpressionResourceProvider(fillingTargetDataItemResource, "装填目标"));

            Filling?.EnsureInitialized(runningContext);
        }
    }
}