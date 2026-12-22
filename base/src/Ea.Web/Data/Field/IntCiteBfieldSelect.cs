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
using Ea.Data.Interactive;
using Ea.Json;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(IntCiteBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [XmlSerializable]
    [GuidAttribute("f9d67403-5b09-41bf-bcb3-38ed168dcb03")] //0374d6f9095bbf41bcb338ed168dcb03
    public sealed class IntCiteBfieldSelect : AbstractBfieldSelect<Int32, IntCiteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void Ready()
        {
            base.Ready();
            SortEnable = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runtimeAccess"></param>
        protected override void PreRenderWhenReadWrite(BfieldRuntimeAccess runtimeAccess)
        {
            base.PreRenderWhenReadWrite(runtimeAccess);

            Edata citor = GetEdata(DataContext);

            if (IntCiteBfieldIntercomputation.TryGet(RunningContext, Bfield, out IntCiteBfieldIntercomputation intercomputation))
            {
                AddAttribute("data-get-options", UrlBuilder.Create<GetIntIdTokens>(Kernel)
                    .Add(GetIntIdTokens.PARAM_BFILED, Bfield.Name)
                    .Add(GetIntIdTokens.PARAM_CITOR, citor.DataKey)
                    .Add(WebConfiguration.GetCurrent(Kernel).DataIslandParamName, RunningContext.GetDataIsland().Id)
                    .ToAbsoluteUrl(RunningContext, Request));

                JsonArray depentdentFields = new JsonArray().AddRange<string>(intercomputation.DependentFields.EnsureRoot().Bits.GetFieldNames());
                if (depentdentFields.Count > 0)
                {
                    AddAttribute("data-dependent-fields", depentdentFields.ToJsonString());
                }
            }

            // 使用增强插件
            if (EnhancePluginEnable)
            {
                AddAttribute("ea-enhance", "1");
            }

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".IntCiteBfieldSelect();"));
            BindSelect(citor);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="citor"></param>
        private void BindSelect(Edata citor)
        {
            Bentity targetBentity = GetBentity(Bfield.EntityIntCite.TargetEntityName);
            HashSet<int> optionValues = new HashSet<int>();
            foreach (Edata target in Bfield.GetAll(RunningContext, citor))
            {
                int value = target.GetInt32(Entity.DEFAULT_FIELD_INT_ID);
                string token = targetBentity.Entity.HasTokenField ? target.GetString(targetBentity.Entity.TokenFieldName) : Plain.Serialize(value);
                Options.Add(new ControlDataItem<int>(token, value));
                optionValues.Add(value);
            }

            Edata data = GetEdata(DataContext);
            InitialValue = data.GetInt32(Bfield.EntityIntCite.LocalIdFieldName);

            int emptyValue = Bfield.TargetBentity.Entity.IntIdEmpty;
            if (InitialValue != emptyValue && !optionValues.Contains(InitialValue))
            {
                // 当前引用值不满足交互计算筛选时，仍保留为额外选项，避免保存表单时被清空
                string token;
                if (Inquiry.TryGetToken(RunningContext, new DataIntKey(targetBentity.Entity.Sn, InitialValue), out token))
                {
                    Options.Add(new ControlDataItem<int>(token, InitialValue));
                }
                else
                {
                    Options.Add(new ControlDataItem<int>(Plain.Serialize(InitialValue), InitialValue));
                }
                optionValues.Add(InitialValue);
            }

            if (Bfield.IsEmptiable)
            {
                // 字段允许空值时，如果当前选项中无空值，则增加空值选项
                if (!optionValues.Contains(Bfield.TargetBentity.Entity.IntIdEmpty))
                {
                    Options.Add(new ControlDataItem<int>(GetString(UsualText.EmptyBrackets), Bfield.TargetBentity.Entity.IntIdEmpty));
                }
                // 注册空值，当选项更新时根据该空值保留空值选项
                AddAttribute(HtmlAttribute.DataEmpty, Plain.Serialize(Bfield.TargetBentity.Entity.IntIdEmpty));
            }
            else
            {
                // 当字段不允许空值且初始值不在字典值中（如果初始值在字典值中，则不需要增加额外选项）
                if (!optionValues.Contains(InitialValue))
                {
                    NonselectOptionEnable = true;
                    NonselectValueHandler = () => Bfield.TargetBentity.Entity.IntIdEmpty;
                    NonselectOptionText = GetString(UsualText.PleaseSelectAngleBrackets);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValue(Edata data, int value)
        {
            data[Bfield.EntityIntCite.LocalIdFieldName] = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        protected override void SetNonselectValue(Edata data)
        {
            if (Bfield.IsEmptiable)
            {
                Bfield.Empty(data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [QueryString(nameof(PARAM_BFILED), typeof(string), true)]
        [QueryString(nameof(PARAM_CITOR), typeof(DataKey), true)]
        [GuidAttribute("45138b03-704a-46e4-8e77-74b2a918da20")] //038b13454a70e4468e7774b2a918da20
        internal sealed class GetIntIdTokens : AbstractApiHandler<IntIdTokenArrayApiReturn, IntIdTokenArray>
        {
            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_BFILED = "bfield";

            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_CITOR = "citor";

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override IntIdTokenArray Process()
            {
                DataKey citorKey = QueryString.Get<DataKey>(PARAM_CITOR);
                Edata citor = new DataIslandInquiry(RunningContext).Get(RunningContext, citorKey);
                string bfieldName = QueryString.GetString(PARAM_BFILED);
                IntCiteBfield bfield = GetBentity(citorKey.EntitySn).Fields.Get<IntCiteBfield>(bfieldName);

                List<Edata> targets = bfield.GetAll(RunningContext, citor);
                List<IntIdToken> intIdTokens = new List<IntIdToken>(targets.Count);
                foreach (Edata target in targets)
                {
                    int value = target.GetInt32(Entity.DEFAULT_FIELD_INT_ID);
                    string token = target.GetToken(Kernel);
                    intIdTokens.Add(new IntIdToken() { IntId = value, Token = token });
                }
                return new IntIdTokenArray() { Items = intIdTokens.ToArray() };
            }
        }
    }
}
