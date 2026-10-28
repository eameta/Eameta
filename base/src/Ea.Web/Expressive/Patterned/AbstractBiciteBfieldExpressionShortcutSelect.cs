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
using System.ComponentModel;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Expressive.Normal;
using Ea.Expressive;
using Ea.Web.Mold;
using Ea.Web.Responsive;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    internal abstract class AbstractBiciteBfieldExpressionShortcutSelect<TF> : AbstractNativeBfieldExpressionShortcutSelect<TF> where TF : AbstractBiciteBfield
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


            EntityBicite bicite = Bfield.EntityBicite;

            string popupUrl = String.Empty;
            Responder popupResponder;
            if (SinglePickerOptions.TryGetResponder(RunningContext, Bfield, out popupResponder))
            {
                popupUrl = UrlBuilder.Create(RunningContext, popupResponder.Key).ToAbsoluteUrl(RunningContext, Request);
            }

            valueInput.AddAttribute(HtmlAttribute.DataEntity, Bfield.Parent.Entity.Sn.ToString())
                .AddAttribute(HtmlAttribute.DataBfield, Bfield.Name)
                .AddAttribute(HtmlAttribute.DataPopup, popupUrl)
                .AddAttribute(HtmlAttribute.DataField, bicite.LocalIdField.Name)
                .AddAttribute(HtmlAttribute.DataField2, bicite.LocalTargetField.Name);

            DataKey dataKey = DataKey.Empty;
            if (InitialValues != null && InitialValues.Length == 2
                && InitialValues[0] is CombExpression idExpression && InitialValues[1] is Int32Expression snEntityExpression)
            {
                dataKey = new DataKey(snEntityExpression.Value, idExpression.Value);
            }
            valueInput.AddAttribute(HtmlAttribute.DataValue, dataKey.ToString());
            if (!dataKey.IsEmpty)
            {
                valueInput.AddAttribute("data-field2-value-display", GetBentity(dataKey.EntitySn).DisplayName.Get(RunningContext));
                valueInput.InitialValue = Inquiry.GetToken(RunningContext, dataKey);
            }

            JavascriptBuilder js = new JavascriptBuilder().JQuery(valueInput)
                .Append(".BiciteBfieldInput();");

            Script.RegisterAfterJs(js);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetAdvancedOptionValue()
        {
            if (InitialValues != null && InitialValues.Length == 2
                && InitialValues[0] is CombExpression && InitialValues[1] is Int32Expression)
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
            expressions.Add(new UsualExpression(GetString(UsualText.Empty), new CombExpression(Comb.Empty), new Int32Expression(0)));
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
            if (!Bfield.EntityBicite.IsCompatible(bicite))
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, bicite.LocalIdField.Name).CreateVariable();
            Expression targetExpression = new VariableName(sourcePrefix, joinPrefix, bicite.LocalTargetField.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression, targetExpression)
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
            if (!Bfield.EntityBicite.IsCompatible(sicite))
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, sicite.LocalIdField.Name).CreateVariable();
            Expression targetExpression = new Int32Expression(sicite.TargetEntity.Sn);
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression, targetExpression)
            {
                Comment = GetBentity(sicite.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected override void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
            // ID字段匹配
            if (field != field.Parent.IdField || !Bfield.EntityBicite.Items.Contains(field.Parent.Name))
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, field.Name).CreateVariable();
            Expression targetExpression = new Int32Expression(field.Parent.Sn);
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression, targetExpression)
            {
                Comment = GetBentity(field.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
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
            if (!Bfield.EntityBicite.IsCompatible(bicite))
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, bicite.LocalIdField.Name).CreateVariable();
            Expression targetExpression = new VariableName(sourcePrefix, joinPrefix, bicite.LocalTargetField.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression, targetExpression)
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
            if (!Bfield.EntityBicite.IsCompatible(sicite))
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, sicite.LocalIdField.Name).CreateVariable();
            Expression targetExpression = new Int32Expression(sicite.TargetEntity.Sn);
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression, targetExpression)
            {
                Comment = GetBentity(sicite.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected override void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
            // ID字段匹配
            if (field != field.Parent.IdField || !Bfield.EntityBicite.Items.Contains(field.Parent.Name))
            {
                return;
            }

            Expression idExpression = new VariableName(sourcePrefix, joinPrefix, field.Name).CreateVariable();
            Expression targetExpression = new Int32Expression(field.Parent.Sn);
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, idExpression), idExpression, targetExpression)
            {
                Comment = GetBentity(field.Parent.Name).GetDesigningDisplayName(RunningContext)
            });
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool SupportAppendix
        {
            get { return true; }
        }

        /// <summary>
        /// 加入参数表达式
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="parameter"></param>
        protected override void AddParameter(ICollection<UsualExpression> expressions, IParameter parameter)
        {
            if (!IsMatch(parameter))
            {
                return;
            }

            if (parameter is IDataKeyVariableParameter dataKeyVariableParameter)
            {
                ParameterExpression parameterExpression = new ParameterExpression(parameter.Name);
                ParameterExpression idExpression = new ParameterExpression(dataKeyVariableParameter.IdParameterName);
                Expression entitySnExpression = dataKeyVariableParameter.GetEntitySnExpression(RunningContext);
                expressions.Add(new UsualExpression(ParameterExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, parameterExpression), idExpression, entitySnExpression));
            }
            else
            {
                // DataKey类型的局部参数
                ParameterExpression parameterExpression = new ParameterExpression(parameter.Name);
                Expression idExpression = new GetIdFromDataKeyExpression(parameterExpression);
                Expression entitySnExpression = new GetEntitySnFromDataKeyExpression(parameterExpression);
                expressions.Add(new UsualExpression(ParameterExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, parameterExpression), idExpression, entitySnExpression));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected override bool IsMatch(IParameter parameter)
        {
            if (parameter.Type != typeof(DataKey))
            {
                return false;
            }

            if (parameter is IDataKeyVariableParameter dataKeyVariableParameter)
            {
                foreach (EntityBiciteItem item in Bfield.EntityBicite.Items)
                {
                    if (dataKeyVariableParameter.IsMatch(RunningContext, Service<IEntityService>().Configurator, item.TargetEntityName))
                    {
                        return true;
                    }
                }
                return false;
            }
            else
            {
                // DataKey类型的局部参数
                return true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionString"></param>
        /// <returns></returns>
        protected override string GetPostBackValue(string expressionString)
        {
            if (expressionString == "##")
            {
                Comb valueId;
                if (Form.TryGet(JoinUniqueId(valueInput.UniqueId, "id"), out valueId))
                {
                    int valueTarget = Form.Get<int>(JoinUniqueId(valueInput.UniqueId, "target"));
                    return Kernel.Plain.Serialize(new Expression[] { new CombExpression(valueId), new Int32Expression(valueTarget) });
                }
            }
            return base.GetPostBackValue(expressionString);
        }
    }
}