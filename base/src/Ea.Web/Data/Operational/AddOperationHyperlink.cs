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

using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Mold;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// Edata新增链接（链接到Edata数据新增页面）
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Add))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [GuidAttribute("8e056d03-f816-4363-ab85-4e227f22d934")] //036d058e16f86343ab854e227f22d934
    public sealed class AddOperationHyperlink : BentityOperationHyperlink
    {
        private DataItemResource prefillingTargetDataItemResource;
        private ExpressionResource prefillingExpressionResource;
        private AddOperationHyperlinkPrefilling prefilling;
        private DataResourceMapping predefinedFillingMapping;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string Href
        {
            get { return base.Href; }
            set { base.Href = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(Data1 = typeof(ResponderFilter))]
        public override ResponderKey ResponderKey
        {
            get { return base.ResponderKey; }
            set { base.ResponderKey = value; }
        }

        /// <summary>
        /// 立即执行装填（在呈现控件时执行装填，效率低，仅用于简单装填）
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool FillingImmediately
        {
            get;
            set;
        }

        /// <summary>
        /// 预装填
        /// </summary>
        public AddOperationHyperlinkPrefilling Prefilling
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
        /// 
        /// </summary>
        public ExpressionResource PrefillingExpressionResource
        {
            get => prefillingExpressionResource;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PrefillingTargetSourcePrefix
        {
            get => prefillingTargetDataItemResource.GlobalName;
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
        [PropertyDesigner(Data1 = nameof(PredefinedFillingId), Data2 = nameof(PrefillingExpressionResource))]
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
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            if (!Visible || ResponderKey.IsEmpty)
            {
                return;
            }

            // 处于单表选择页（数据上下文有 SinglePickerOptions）时，运行时携带自动选中回传参数
            if (!IsDesigningControl && DataContext.Contains<SinglePickerOptions>())
            {
                string autoSelectCallback = DataContext.Get<SinglePickerOptions>().AutoSelectCallback;
                if (!string.IsNullOrEmpty(autoSelectCallback))
                {
                    Parameters.Add(SinglePickerOptions.PARAM_AUTO_SELECT, autoSelectCallback);
                }
            }

            Prefill();
        }

        /// <summary>
        /// 
        /// </summary>
        private void Prefill()
        {
            if (Prefilling.IsEmpty && PredefinedFillingId.IsEmpty)
            {
                return;
            }

            // 确保已初始化
            if (PrefillingExpressionResource == null)
            {
                Initialize(RunningContext);
            }

            Prefilling.EnsureInitialized(RunningContext);

            DataPrefilling dataPrefilling = new();
            dataPrefilling.PredefinedFillingId = PredefinedFillingId;
            if (!PredefinedFillingId.IsEmpty)
            {
                PredefinedFilling predefinedFilling = Service<IPredefinedFillingService>().Get(PredefinedFillingId);
                ExpressionContext expressionContext = new ExpressionContext(CreateExpressionContext(), PredefinedFillingMapping);
                dataPrefilling.PredefinedSources = predefinedFilling.SourceDeclaration.CollectValues(RunningContext, expressionContext);
            }
            if (!Prefilling.IsEmpty)
            {
                dataPrefilling.FillingKey = MetaUtil.BuildKey(Prefilling);
                ExpressionContext expressionContext = CreateExpressionContext();
                dataPrefilling.Sources = Prefilling.CollectSourceValues(RunningContext, expressionContext);
            }

            if (FillingImmediately)
            {
                // 立即执行装填
                Edata data = DataContext.Get<Edata>(DataName);
                dataPrefilling.Fill(RunningContext, Prefilling, data, new FillingSettings(false));
                PlainDictionary keyValues = data.Diff();
                if (keyValues.Count > 0)
                {
                    Parameters.Add(Add.PARAM_FILLING_IMMEDIATELY, keyValues.SerializeZipBase64Url(Kernel));
                }
            }
            else
            {
                Parameters.Add(Add.PARAM_PREFILLING, dataPrefilling);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            prefillingTargetDataItemResource = DataItemResource.Create<Edata>(false, DesignId, nameof(Prefilling), string.Empty)
                .AddSpecs(Bentity.ToSpecs())
                .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(typeof(BentityFilling), nameof(BentityFilling.TargetBentity)));
            prefillingExpressionResource = new ExpressionResource(ExpressionResource);
            prefillingExpressionResource.Providers.Add(new VariableExpressionResourceProvider(prefillingTargetDataItemResource, "装填目标"));

            Prefilling.EnsureInitialized(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            SetContent(new EnumText(UsualText.Add));
            AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
            if (AddResponderExtension.TryGetDefault(runningContext, OperationId, out AddResponderExtension addResponderExtension))
            {
                SetResponderKeyInternal(addResponderExtension.Responder.Key);
            }
        }

        #region 内嵌类 - 响应者过滤

        /// <summary>
        /// 
        /// </summary>
        private sealed class ResponderFilter: IResponderFilter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="mold"></param>
            /// <returns></returns>
            public bool Filter(Kernel kernel, ResponderMold mold)
            {
                return typeof (Add).IsAssignableFrom(mold.Type);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <param name="responder"></param>
            /// <returns></returns>
            public bool Filter(IRunningContext runningContext, Control control, Responder responder)
            {
                Comb addOperationId = control.As<AddOperationHyperlink>().OperationId;
                AddResponderExtension extension = responder.GetExtension(runningContext) as AddResponderExtension;
                return extension != null && extension.OperationId == addOperationId;
            }
        }

        #endregion
    }
}