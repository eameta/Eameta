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
using Ea.Data.Island;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Data.Operational;
using Ea.Web.Mold.Field;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.CodeDom;
using System.Runtime.InteropServices;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(PARAM_PREFILLING, typeof(DataPrefilling), false)]
    [QueryString(PARAM_FILLING_IMMEDIATELY, typeof(string), false)]
    [QueryString(PARAM_AUTO_SELECT, typeof(string), false)]
    public abstract class AbstractAdd<T> : AbstractDesignablePageControl<T> where T : AbstractAddResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_PREFILLING = "pfil";

        /// <summary>
        /// 选择器弹窗新增数据后的回传函数名（带此参数时保存成功后跳转到回传页）
        /// </summary>
        public const string PARAM_AUTO_SELECT = "asel";

        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_FILLING_IMMEDIATELY = "fili";

        private ActionSet preprocess;
        private Comb dataId;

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
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            string entityName = GetResponderExtension().EntityName;
            if (!Form.TryGet(UniqueId, out dataId))
            {
                dataId = Comb.NewComb();
            }

            Bentity bentity = GetBentity(entityName);
            AddOperation addOperation = GetResponderExtension().AddOperation;

            Edata data;
            if (! new DataIslandInquiry(RunningContext).TryGetForNew(RunningContext, new DataKey(bentity.Entity.Sn, dataId), out data))
            {
                data = bentity.CreateNew(RunningContext, dataId);

                // 先在数据岛中创建，避免装填导致数据状态不清
                DataIsland.Create(data.DataKey);
                DataIsland.Set(data.DataKey, data.Diff());

                // 编辑前装填
                if (addOperation.Prefilling != null && !addOperation.Prefilling.IsEmpty)
                {
                    ExpressionContext ec = ExpressionContext.Create(RunningContext, addOperation.Prefilling.ExpressionResource);
                    ec.VariableSources.Set(addOperation.Prefilling.TargetSourcePrefix, data);
                    addOperation.Prefilling.Fill(RunningContext, ec);
                }

                // 预装填
                Prefill(data);

               if (!Preprocess.IsEmpty)
                {
                    // 数据先加入数据上下文中，供表达式上下文调用
                    current.Set(data);
                    ExpressionContext expressionContext = CreateExpressionContext(current);
                    Transact($"执行“{GetDesigningDisplayName(RunningContext)}”的“{GetPropertyString<Add>(nameof(Preprocess))}”。", trc => Preprocess.Execute(trc, expressionContext));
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

            current.Set(addOperation.GetRuntimeWriteAccess(RunningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        private void Prefill(Edata data)
        {
            DataPrefilling dataPrefilling;
            if (QueryString.TryGet(PARAM_PREFILLING, out dataPrefilling))
            {
                dataPrefilling.Fill(RunningContext, data);
            }

            string fillingImmediatelyString;
            if (QueryString.TryGet(PARAM_FILLING_IMMEDIATELY, out fillingImmediatelyString))
            {
                PlainDictionary fillingImmediately = PlainDictionary.FromBase64UrlUnzipDeserialize(Kernel, fillingImmediatelyString);
                foreach (var item in fillingImmediately)
                {
                    data[item.Key] = item.Value;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            AddOperation addOperation = GetResponderExtension().AddOperation;
            current.Items.Add<Edata>(string.Empty, string.Empty)
                .AddDisplayName(new PlainMultilingualText("页面新增数据"))
                .AddSpecs(addOperation.ToSpecs());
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
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Preprocess.Initialize(runningContext);
        }
    }
}