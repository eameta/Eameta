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
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using Ea.Data;
using Ea.Expressive;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract class AbstractSiciteBfieldExpressionShortcutSelect<TF> : AbstractNativeBfieldExpressionShortcutSelect<TF> where TF : AbstractSiciteBfield
    {
        private AbstractHtmlElementControl valueContainer;
        private HtmlInputString valueInput;

        /// <summary>
        /// 
        /// </summary>
        protected override void CreateOthers()
        {
            base.CreateOthers();

            Controls.Add(valueContainer = Create<HtmlDiv>(Create<HtmlDiv>(valueInput = new HtmlInputString()).AddCss(InputGroupCssName.InputGroup)).AddCss(LayoutCssName.ColAuto));
            valueInput.IsShowClientId = true;
            valueContainer.IsShowClientId = true;
        }
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            string popupUrl = String.Empty;
            Responder popupResponder;
            if (SinglePickerOptions.TryGetResponder(RunningContext, Bfield, out popupResponder))
            {
                popupUrl = UrlBuilder.Create(RunningContext, popupResponder.Key).ToAbsoluteUrl(RunningContext, Request);
            }

            valueInput.AddAttribute(HtmlAttribute.DataEntity, Bfield.Parent.Entity.Sn.ToString());
            valueInput.AddAttribute(HtmlAttribute.DataField, Bfield.EntitySicite.LocalIdField.Name);
            valueInput.AddAttribute(HtmlAttribute.DataBfield, Bfield.Name);
            valueInput.AddAttribute(HtmlAttribute.DataTargetEntity, Bfield.TargetBentity.Entity.Sn.ToString());
            valueInput.AddAttribute(HtmlAttribute.DataPopup, popupUrl);

            if (InitialValue is CombExpression comb)
            {
                valueInput.AddAttribute(HtmlAttribute.DataValue, Plain.Serialize(comb.Value));
                if (!comb.Value.IsEmpty)
                {
                    valueInput.InitialValue = Inquiry.GetToken(RunningContext, Bfield.TargetBentity.EntityName, comb.Value);
                }
            }
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(valueInput).Append(".DataIdInput();"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetAdvancedOptionValue()
        {
            if (InitialValue is CombExpression)
            {
                return "##";
            }
            return base.GetAdvancedOptionValue();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="map"></param>
        protected override void AddAdvancedOptionElement(IList<(ControlDataItem<string>, string)> map)
        {
            base.AddAdvancedOptionElement(map);
            map.Add((new ControlDataItem<string>("指定值", "##", "高级"), valueContainer.ClientId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        protected override void AddDirects(ICollection<UsualExpression> expressions)
        {
            expressions.Add(new UsualExpression(GetString(UsualText.Empty), new CombExpression(Comb.Empty)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bicite"></param>
        protected override void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityBicite bicite)
        {
            if (!Bfield.EntitySicite.IsCompatible(bicite))
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, bicite.LocalIdField.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression)
            {
                Comment = GetBentity(bicite.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="sicite"></param>
        protected override void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntitySicite sicite)
        {
            if (!Bfield.EntitySicite.IsCompatible(sicite))
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, sicite.LocalIdField.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression)
            {
                Comment = GetBentity(sicite.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        #region 变量

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected override void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
            if (!field.Parent.HasIdField || field.Parent.IdField != field || Bfield.EntitySicite.TargetEntityName != field.Parent.Name)
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, field.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression)
            {
                Comment = GetBentity(field.Parent.Name).GetDesigningDisplayName(RunningContext)
            }); ;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bicite"></param>
        protected override void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityBicite bicite)
        {
            if (!Bfield.EntitySicite.IsCompatible(bicite))
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, bicite.LocalIdField.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression)
            {
                Comment = GetBentity(bicite.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="sicite"></param>
        protected override void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntitySicite sicite)
        {
            if (!Bfield.EntitySicite.IsCompatible(sicite))
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, sicite.LocalIdField.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression)
            {
                Comment = GetBentity(sicite.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        #endregion

        #region 参数

        /// <summary>
        /// 判断参数是否匹配
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected override bool IsMatch(IParameter parameter)
        {
            if (parameter.Type != typeof(Comb))
            {
                return false;
            }

            // 有实体语义的参数（如当前用户、当前身份）必须与引用目标表匹配
            if (parameter is IEdataParameter edataParameter)
            {
                return edataParameter.IsMatch(RunningContext, Service<IEntityService>().Configurator, Bfield.EntitySicite.TargetEntityName);
            }

            return true;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionString"></param>
        /// <returns></returns>
        protected override string GetPostBackValue(string expressionString)
        {
            if (expressionString == "##")
            {
                Comb value;
                if (Form.TryGet(JoinUniqueId(valueInput.UniqueId, "a"), out value))
                {
                    return new CombExpression(value).ToString();
                }
            }
            return base.GetPostBackValue(expressionString);
        }
    }
}