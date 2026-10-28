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
using Ea.Data;
using Ea.Data.Interactive;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Json;
using Ea.Net;
using Ea.Operational;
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
        private BentityOperation targetOperation;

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

            foreach (Edata data in BentityInquiry.List(RunningContext, sourceBentity))
            {
                string token = data.GetToken(Kernel);
                if (data.Entity.Tree != null)
                {
                    // 层次型数据
                    token = Formatter.Repeat(Literal.EMSP, data.GetInt32(data.Entity.Tree.LevelFieldName)) + HttpUtil.HtmlEncode(token);
                }
                Options.Add(new ControlDataItem<Comb>(token, true, data.Id, null));
            }

            Edata current = GetEdata(DataContext);
            InitialValue = current.GetComb(Bfield.EntitySicite.LocalIdFieldName);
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
        [GuidAttribute("39719403-b969-45c5-8e0f-5f82ba7f8663")] //0394713969b9c5458e0f5f82ba7f8663
        internal sealed class GetIdTokens : AbstractApiHandler<IdTokenArrayApiReturn, IdTokenArray>
        {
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
            /// 
            /// </summary>
            /// <returns></returns>
            protected override IdTokenArray Process()
            {
                DataKey citorKey = QueryString.Get<DataKey>(PARAM_CITOR);
                Bentity citorBentity = GetBentity(citorKey.EntitySn);
                Comb operationId = QueryString.Get<Comb>(PARAM_OPERATION);
                QueryOperation operation = Service<IOperationService>().Get<QueryOperation>(operationId);
                Edata citor = new DataIslandInquiry(RunningContext).Get(RunningContext, citorKey);
                string bfieldName = QueryString.GetString(PARAM_BFILED);
                AbstractSiciteBfield bfield = citorBentity.Fields.Get<AbstractSiciteBfield>(bfieldName);

                List<Edata> targets = bfield.GetAll(RunningContext, operation, citor);

                List<IdToken> idTokens = new List<IdToken>(targets.Count);
                foreach (Edata target in targets)
                {
                    string token = target.GetToken(Kernel);
                    if (target.Entity.Tree != null)
                    {
                        // 层次型数据
                        token = Formatter.Repeat(Literal.EMSP, target.GetInt32(target.Entity.Tree.LevelFieldName)) + HttpUtil.HtmlEncode(token);
                    }
                    idTokens.Add(new IdToken() { Id = target.Id, Token = token });
                }
                return new IdTokenArray() { Items = idTokens.ToArray() };
            }
        }
    }
}
