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

using Ea.Data;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Json;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e13a8303-af02-450d-adf2-fcba12572bb9")] //03833ae102af0d45adf2fcba12572bb9
    [Product(typeof(AbstractBiciteBfield))]
    [ControlTag(ControlTag.Query)]
    public sealed class QueryItemBiciteBfieldControl : QueryItemBfieldControl
    {
        readonly HtmlInputString keywordInput;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemBiciteBfieldControl()
        {
            HtmlDiv inputGroup = new HtmlDiv();
            Body.Add(inputGroup);
            inputGroup.AddCss(InputGroupCssName.InputGroup);
            inputGroup.Controls.Add(keywordInput = new HtmlInputString());
            keywordInput.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            AbstractBiciteBfield bfield = QueryItemBfield.Bfield.As<AbstractBiciteBfield>();
            EntityBicite bicite = bfield.EntityBicite;

            string popupUrl = String.Empty;
            Responder popupResponder;
            if (SinglePickerOptions.TryGetResponder(RunningContext, bfield, out popupResponder))
            {
                popupUrl = UrlBuilder.Create(RunningContext, popupResponder.Key).ToAbsoluteUrl(RunningContext, Request);
            }

            keywordInput.AddAttribute(HtmlAttribute.DataEntity, bfield.Parent.Entity.Sn.ToString())
                .AddAttribute(HtmlAttribute.DataBfield, bfield.Name)
                .AddAttribute(HtmlAttribute.DataPopup, popupUrl)
                .AddAttribute(HtmlAttribute.DataField, bicite.LocalIdField.Name)
                .AddAttribute(HtmlAttribute.DataField2, bicite.LocalTargetField.Name);

            DataKey dataKey = DataKey.Empty;
            if (IsPostBack)
            {
                if (Form.TryGet(JoinUniqueId(keywordInput.UniqueId, "id"), out Comb valueId))
                {
                    int valueTarget = Form.Get<int>(JoinUniqueId(keywordInput.UniqueId, "target"));
                    dataKey = new DataKey(valueTarget, valueId);
                }
            }
            keywordInput.AddAttribute(HtmlAttribute.DataValue, dataKey.ToString());
            if (!dataKey.IsEmpty)
            {
                keywordInput.AddAttribute("data-field2-value-display", GetBentity(dataKey.EntitySn).DisplayName.Get(RunningContext));
            }

            JavascriptBuilder js = new JavascriptBuilder().JQuery(keywordInput)
                .Append(".BiciteBfieldInput();");

            Script.RegisterAfterJs(js);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            if (Form.TryGet(JoinUniqueId(keywordInput.UniqueId, "id"), out Comb valueId) && !valueId.IsEmpty)
            {
                int valueTarget = Form.Get<int>(JoinUniqueId(keywordInput.UniqueId, "target"));
                DataKey dataKey = new DataKey(valueTarget, valueId);
                AbstractBiciteBfield bfield = QueryItemBfield.Bfield.As<AbstractBiciteBfield>();
                EntityBicite bicite = bfield.EntityBicite;
                return bicite.BuildEq(null, QueryItemBfield.JoinPrefix, dataKey);
            }

            return null;
        }
    }
}
