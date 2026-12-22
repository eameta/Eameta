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
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Interactive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Json;
using Ea.Net;
using Ea.Operational;
using Ea.Text;
using Ea.Web.Configuration;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractSiciteBfield))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [XmlSerializable]
    [GuidAttribute("fad67403-def1-483d-8f88-14015a307c13")] //0374d6faf1de3d488f8814015a307c13
    public sealed class SiciteBfieldSelect : AbstractBfieldSelect<Comb, SiciteBfield>
    {
        private QueryOperation targetOperation;

        /// <summary>
        /// 
        /// </summary>
        public SiciteBfieldSelect()
        {
            SetNonselectValue(Comb.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderWhenReadOnly()
        {
            base.PreRenderWhenReadOnly();

            DataKey dataKey = GetEdata(DataContext).GetDataKey(Bfield.EntitySicite);
            if (dataKey.IsEmpty)
            {
                NonselectOptionEnable = true;
                NonselectOptionText = new EnumText(UsualText.NotTakenBrackets);
            }
            else
            {
                string token;
                if (Inquiry.TryGetToken(RunningContext, dataKey, out token))
                {
                    // 仅需要呈现一个选项即可
                    Options.Add(new ControlDataItem<Comb>(token, true, dataKey.Id, null));
                }
                else
                {
                    // 目标引用数据已不存在
                    NonselectOptionEnable = true;
                    NonselectOptionText = dataKey.Id.ToString();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runtimeAccess"></param>
        protected override void PreRenderWhenReadWrite(BfieldRuntimeAccess runtimeAccess)
        {
            base.PreRenderWhenReadWrite(runtimeAccess);

            targetOperation = BentityOperation.NullSafeGetDefault<QueryOperation>(RunningContext, Bfield.EntitySicite.TargetEntityName);
            if (targetOperation != null)
            {
                Attributes.Add("data-target-operation", targetOperation.Id.ToString());
            }

            Edata citor = GetEdata(DataContext);
            if (SiciteBfieldIntercomputation.TryGet(RunningContext, Bfield, out SiciteBfieldIntercomputation intercomputation))
            {
                AddAttribute("data-url", UrlBuilder.Create<GetIdTokens>(Kernel)
                    .Add(GetIdTokens.PARAM_BFILED, Bfield.Name)
                    .Add(GetIdTokens.PARAM_OPERATION, targetOperation?.Id.ToString())
                    .Add(GetIdTokens.PARAM_CITOR, citor.DataKey)
                    .Add(WebConfiguration.GetCurrent(Kernel).DataIslandParamName, RunningContext.GetDataIsland().Id)
                    .ToAbsoluteUrl(RunningContext, Request));

                JsonArray depentdentFields = new JsonArray().AddRange<string>(intercomputation.DependentFields.EnsureRoot().Bits.GetFieldNames());
                if (depentdentFields.Count > 0)
                {
                    AddAttribute("data-dependent-fields", depentdentFields.ToJsonString());
                }
            }

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".SiciteBfieldSelect();"));

            BindSelect();
        }

        /// <summary>
        /// 下拉选择控件数据绑定
        /// </summary>
        private void BindSelect()
        {
            NonselectOptionEnable = true;
            NonselectOptionText = GetString(UsualText.NotTakenBrackets);

            Bentity sourceBentity = Service<IBentityService>().Get(Bfield.EntitySicite.TargetEntityName);
            if (sourceBentity.Entity.Tree != null)
            {
                SortEnable = false;
            }

            Edata current = GetEdata(DataContext);
            List<Edata> targets = targetOperation == null
                ? BentityInquiry.List(RunningContext, sourceBentity)
                : Bfield.GetAll(RunningContext, targetOperation, current);

            HashSet<Comb> optionIds = new HashSet<Comb>();
            foreach (Edata data in targets)
            {
                AddOption(data);
                optionIds.Add(data.Id);
            }

            InitialValue = current.GetComb(Bfield.EntitySicite.LocalIdFieldName);
            if (!InitialValue.IsEmpty && !optionIds.Contains(InitialValue))
            {
                // 当前引用值不满足交互计算筛选时，仍保留为额外选项，避免保存表单时被清空
                DataKey dataKey = current.GetDataKey(Bfield.EntitySicite);
                if (new DataIslandInquiry(RunningContext).TryGet(RunningContext, dataKey, true, out Edata target))
                {
                    AddOption(target);
                }
                else
                {
                    Options.Add(new ControlDataItem<Comb>(InitialValue.ToString(), true, InitialValue, null));
                }
            }
        }

        /// <summary>
        /// 添加一个选项（树形数据按层级缩进）
        /// </summary>
        /// <param name="data"></param>
        private void AddOption(Edata data)
        {
            string token = data.GetToken(Kernel);
            if (data.Entity.Tree != null)
            {
                // 层次型数据
                token = Formatter.Repeat(Literal.EMSP, data.GetInt32(data.Entity.Tree.LevelFieldName)) + HttpUtil.HtmlEncode(token);
            }
            Options.Add(new ControlDataItem<Comb>(token, true, data.Id, null));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValue(Edata data, Comb value)
        {
            data[Bfield.EntitySicite.LocalIdFieldName] = value;
        }

        /// <summary>
        /// 
        /// </summary>
        [QueryString(nameof(PARAM_BFILED), typeof(string), true)]
        [QueryString(nameof(PARAM_OPERATION), typeof(Comb), true)]
        [QueryString(nameof(PARAM_CITOR), typeof(DataKey), true)]
        [QueryString(nameof(PARAM_OFFSET), typeof(int), false)]
        [QueryString(nameof(PARAM_ITEM_TEMPLATE), typeof(string), false)]
        [GuidAttribute("39719403-b969-45c5-8e0f-5f82ba7f8663")] //0394713969b9c5458e0f5f82ba7f8663
        internal sealed class GetIdTokens : AbstractApiHandler<IdTokenArrayApiReturn, IdTokenArray>
        {
            private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_BFILED = "bfield";

            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_OPERATION = "op";

            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_CITOR = "citor";

            /// <summary>
            /// 偏移量（已加载条数）
            /// </summary>
            public const string PARAM_OFFSET = "off";

            /// <summary>
            /// 选项模版（压缩后的文本）
            /// </summary>
            public const string PARAM_ITEM_TEMPLATE = "it";

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override IdTokenArray Process()
            {
                DataKey citorKey = QueryString.Get<DataKey>(PARAM_CITOR);
                Bentity citorBentity = GetBentity(citorKey.EntitySn);
                Edata citor = new DataIslandInquiry(RunningContext).Get(RunningContext, citorKey);
                string bfieldName = QueryString.GetString(PARAM_BFILED);
                AbstractSiciteBfield bfield = citorBentity.Fields.Get<AbstractSiciteBfield>(bfieldName);

                // 目标表查询操作：优先取客户端传入的操作，缺失时回退默认查询操作
                Comb operationId = QueryString.Get<Comb>(PARAM_OPERATION, Comb.Empty);
                QueryOperation operation = operationId.IsEmpty
                    ? BentityOperation.NullSafeGetDefault<QueryOperation>(RunningContext, bfield.TargetBentity.EntityName)
                    : Service<IOperationService>().Get<QueryOperation>(operationId);

                // 与初始加载保持一致：无法取得查询操作时回退为不筛选
                List<Edata> targets = operation == null
                    ? BentityInquiry.List(RunningContext, bfield.TargetBentity)
                    : bfield.GetAll(RunningContext, operation, citor);

                // 是否分页：未传 off 时保持全量返回（兼容级联刷新等旧调用）
                bool paging = QueryString.TryGet<int>(PARAM_OFFSET, out int offset);
                if (offset < 0)
                {
                    offset = 0;
                }
                bool isTree = bfield.TargetBentity.Entity.Tree != null;
                if (!paging || isTree)
                {
                    // 树形数据不翻页，避免拆散父子层级
                    offset = 0;
                }

                // 选项模版：客户端以压缩文本传递，避免 URL 过长
                string itemTemplate = null;
                if (QueryString.TryGet<string>(PARAM_ITEM_TEMPLATE, out string template) && !string.IsNullOrEmpty(template))
                {
                    try
                    {
                        itemTemplate = Util.UnzipBase64Url(template, IdTokenPaging.ItemTemplateMaxSize);
                    }
                    catch (Exception ex)
                    {
                        // 模版无法还原时不影响查询，回退为纯标志显示
                        Logger.Error("SiciteBfieldSelect.GetIdTokens item template unzip failed.", ex);
                    }
                }

                if (paging && !isTree)
                {
                    // 保证翻页顺序稳定
                    targets.Sort((left, right) => string.Compare(left.GetToken(Kernel), right.GetToken(Kernel), StringComparison.CurrentCultureIgnoreCase));
                }

                int skip = paging && !isTree ? Math.Min(offset, targets.Count) : 0;
                int probe = paging && !isTree ? IdTokenPaging.PageProbe : targets.Count;
                List<Edata> pageTargets = new List<Edata>(Math.Min(probe, targets.Count - skip));
                for (int i = skip; i < targets.Count && pageTargets.Count < probe; i++)
                {
                    pageTargets.Add(targets[i]);
                }

                // 多取的一条用于判断是否存在下一页
                bool hasNext = paging && !isTree && pageTargets.Count > IdTokenPaging.PageSize;
                if (hasNext)
                {
                    pageTargets.RemoveRange(IdTokenPaging.PageSize, pageTargets.Count - IdTokenPaging.PageSize);
                }

                // 选项模版：按目标行数据估值
                DynamicText itemTemplateText = null;
                ExpressionContext itemTemplateContext = null;
                if (!string.IsNullOrEmpty(itemTemplate) && !isTree && pageTargets.Count > 0)
                {
                    try
                    {
                        itemTemplateText = new DynamicText(itemTemplate);
                        itemTemplateContext = ExpressionContext.Create(RunningContext, bfield.TargetBentity.GetDynamicExpressionResource(RunningContext));
                    }
                    catch (Exception ex)
                    {
                        // 模版本身无法解析时不影响查询，回退为纯标志显示
                        Logger.Error("SiciteBfieldSelect.GetIdTokens item template is invalid.", ex);
                    }
                }

                List<IdToken> idTokens = new List<IdToken>(pageTargets.Count);
                foreach (Edata target in pageTargets)
                {
                    string token = target.GetToken(Kernel);
                    if (target.Entity.Tree != null)
                    {
                        // 层次型数据
                        token = Formatter.Repeat(Literal.EMSP, target.GetInt32(target.Entity.Tree.LevelFieldName)) + HttpUtil.HtmlEncode(token);
                    }

                    IdToken idToken = new IdToken() { Id = target.Id, Token = token };
                    if (itemTemplateText != null)
                    {
                        idToken.TokenHtml = EvaluateItemTemplate(itemTemplateText, itemTemplateContext, bfield.TargetBentity, target);
                    }
                    idTokens.Add(idToken);
                }

                IdTokenArray array = new IdTokenArray() { Items = idTokens.ToArray() };
                array.Total = array.Count = idTokens.Count;
                array.Offset = skip;
                array.PreviousOffset = Math.Max(0, skip - IdTokenPaging.PageSize);
                array.HasNext = hasNext;
                array.NextOffset = skip + idTokens.Count;
                return array;
            }

            /// <summary>
            /// 按选项模版估值目标行数据，返回选项的HTML内容
            /// </summary>
            /// <param name="itemTemplate">选项模版</param>
            /// <param name="expressionContext">表达式上下文</param>
            /// <param name="targetBentity">目标表</param>
            /// <param name="data">目标行数据</param>
            /// <returns>估值结果，失败时返回空以回退为纯标志显示</returns>
            private string EvaluateItemTemplate(DynamicText itemTemplate, ExpressionContext expressionContext, Bentity targetBentity, Edata data)
            {
                try
                {
                    expressionContext.VariableSources.Set(string.Empty, data);
                    expressionContext.VariableSources.Set(targetBentity.SourcePrefix, data);
                    return itemTemplate.Evaluate(RunningContext, expressionContext);
                }
                catch (Exception ex)
                {
                    // 单行估值失败不影响其它选项，回退为纯标志显示
                    Logger.Error($"SiciteBfieldSelect.GetIdTokens item template evaluate failed: {data.Id}.", ex);
                    return null;
                }
            }
        }
    }
}
