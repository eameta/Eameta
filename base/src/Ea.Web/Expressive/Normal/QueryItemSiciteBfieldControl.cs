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
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Json;
using Ea.Web.Mold;
using Ea.Web.Mold.Entitic;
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
    [GuidAttribute("723a8303-00a4-4110-8df1-228ab576551c")] //03833a72a40010418df1228ab576551c
    [Product(typeof(AbstractSiciteBfield))]
    [ControlTag(ControlTag.Query)]
    public sealed class QueryItemSiciteBfieldControl : QueryItemBfieldControl
    {
        readonly HtmlInputString keywordInput;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemSiciteBfieldControl()
        {
            HtmlDiv inputGroup = new HtmlDiv();
            Body.Add(inputGroup);
            inputGroup.AddCss(InputGroupCssName.InputGroup);

            inputGroup.Controls.Add(keywordInput = new HtmlInputString());
            keywordInput.IsShowClientId = true;

            new HtmlUl()
                .AddCss(DropdownCssName.DropdownMenu)
                .AppendTo(inputGroup.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression), Data1 = typeof(TargetFilterConditionExpressionResourceCreator))]
        public Expression TargetFilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            AbstractSiciteBfield bfield = QueryItemBfield.Bfield.As<AbstractSiciteBfield>();

            string popupUrl = String.Empty;
            Responder popupResponder;
            if (SinglePickerOptions.TryGetResponder(RunningContext, bfield, out popupResponder))
            {
                popupUrl = UrlBuilder.Create(RunningContext, popupResponder.Key).ToAbsoluteUrl(RunningContext, Request);
            }

            keywordInput.AddAttribute(HtmlAttribute.DataEntity, bfield.Parent.Entity.Sn.ToString())
                .AddAttribute(HtmlAttribute.DataBfield, bfield.Name)
                .AddAttribute(HtmlAttribute.DataPopup, popupUrl)
                .AddAttribute(HtmlAttribute.DataTargetEntity, bfield.TargetBentity.Entity.Sn.ToString())
                .AddAttribute("data-query-item", QueryItemBfield.Id.ToString());

            if (!Expression.IsNullOrEmpty(TargetFilterCondition))
            {
                keywordInput.AddAttribute("data-target-condition", TargetFilterCondition.ToCompressed().ToString());
            }

            // 目标表查询操作
            Comb? targetOperationId = BentityOperation.NullSafeGetDefault<QueryOperation>(RunningContext, bfield.TargetBentity.EntityName)?.Id;
            if (targetOperationId != null && !targetOperationId.Value.IsEmpty)
            {
                keywordInput.AddAttribute("data-target-operation", targetOperationId.Value.ToString());
            }

            Comb dataId = Comb.Empty;
            if (IsPostBack)
            {
                string inputIdName = Control.JoinUniqueId(keywordInput.UniqueId, "a");
                Request.Form.TryGet(inputIdName, out dataId);
            }
            keywordInput.AddAttribute(HtmlAttribute.DataValue, dataId.ToString());

            JavascriptBuilder js = new JavascriptBuilder().JQuery(keywordInput)
                .Append(".SiciteBfieldInput(").Append(");");

            Script.RegisterAfterJs(js);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            string inputName = Control.JoinUniqueId(keywordInput.UniqueId, "a");
            Comb dataId;
            if (Request.Form.TryGet(inputName, out dataId) && dataId != Comb.Empty)
            {
                AbstractSiciteBfield bfield = QueryItemBfield.Bfield.As<AbstractSiciteBfield>();
                if (bfield.IsTree())
                {
                    return bfield.EntitySicite.BuildTreeInclude(RunningContext, null, QueryItemBfield.JoinPrefix, dataId);
                }
                else
                {
                    return new EqExpression(QueryItemBfield.Variables[0], ValueExpression.Create(dataId));
                }
            }
            else
            {
                string keyword;
                if (keywordInput.TryGetPostBackValue(out keyword) && !string.IsNullOrWhiteSpace(keyword))
                {
                    AbstractSiciteBfield siciteBfield = QueryItemBfield.Bfield.As<AbstractSiciteBfield>();
                    string joinPrefix = $"{QueryItemBfield.JoinPrefix}{siciteBfield.EntitySicite.CreatePositiveJoinSegment()}";
                    Bentity targetBentity = siciteBfield.TargetBentity;

                    // 与 GetIdTokens 口径一致：标志字段 OR 各补充标志字段
                    List<Expression> conditions = new List<Expression>();
                    if (targetBentity.Entity.HasTokenField)
                    {
                        conditions.Add(new LikeExpression(targetBentity.Entity.TokenField.ToExpression(null, joinPrefix), LikeMatchMode.Any, keyword));
                    }
                    if (targetBentity.Entity.HasExtraTokenFields)
                    {
                        foreach (EntityField field in targetBentity.Entity.ExtraTokenFields)
                        {
                            conditions.Add(new LikeExpression(field.ToExpression(null, joinPrefix), LikeMatchMode.Any, keyword));
                        }
                    }
                    return Expression.Or(conditions);
                }
            }

            return null;
        }

        #region 查询表达式上下文资源创建器

        /// <summary>
        /// 
        /// </summary>
        private sealed class TargetFilterConditionExpressionResourceCreator : AbstractControlExpressionResourceCreator<QueryItemSiciteBfieldControl>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <returns></returns>
            protected override ExpressionResource Create(IRunningContext runningContext, QueryItemSiciteBfieldControl control)
            {
                return control.QueryItemBfield.TargetExpressionResource;
            }
        }

        #endregion
    }
}
