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
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Operational;
using Ea.Web.UI;
using Ea.Web.UI.Designable;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractTextBfieldInput<TField> : AbstractBfieldInput<string, TField> where TField: AbstractTextBfield
    {
        /// <summary>
        /// 启用建议
        /// </summary>
        [PropertyDesigner(InstantSaving = true)]
        [XmlIgnoreValue(false)]
        [AdvancedProperty]
        public virtual bool SuggestEnable
        {
            get;
            set;
        }

        /// <summary>
        /// 建议查询操作
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(BentityOperation))]
        [AdvancedProperty]
        public Comb SuggestOperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 建议查询字段
        /// </summary>
        [XmlIgnoreValue("")]
        [AdvancedProperty]
        public string SuggestBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 建议查询条件
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression), Data1 = typeof(TextBfieldInputQueryExpressionResourceCreator))]
        [AdvancedProperty]
        public Expression SuggestCondition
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
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".TextBfieldInput();"));

            if (SuggestEnable && BfieldRuntimeAccess.IsWritableOrDynamic() )
            {
                BentityOperation suggestOperation;
                if (SuggestOperationId.IsEmpty)
                {
                    suggestOperation = BentityOperation.NullSafeGetDefault<QueryOperation>(RunningContext, EntityName);
                }
                else
                {
                    suggestOperation = (BentityOperation)Service<IOperationService>().Get(SuggestOperationId);
                }

                if (suggestOperation != null)
                {
                    string suggestBfieldName = SuggestBfieldName;
                    if (string.IsNullOrEmpty(suggestBfieldName))
                    {
                        suggestBfieldName = BfieldName;
                    }

                    Attributes.Add("suggest-url", UrlBuilder.Create<GetSuggests>(Kernel)
                        .Add(GetSuggests.PARAM_OPERATION, suggestOperation.Id)
                        .Add(GetSuggests.PARAM_BFIELD, suggestBfieldName)
                        .AddIfNotNull(GetSuggests.PARAM_CONDITION, SuggestCondition)
                        .ToAbsoluteUrl(RunningContext, Request));
                }
            }
        }
    }

    #region 查询表达式上下文资源创建器

    /// <summary>
    /// 
    /// </summary>
    internal sealed class TextBfieldInputQueryExpressionResourceCreator : AbstractControlExpressionResourceCreator<AbstractTextBfieldInput<TextBfield>>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        protected override ExpressionResource Create(IRunningContext runningContext, AbstractTextBfieldInput<TextBfield> control)
        {
            ExpressionResource expressionResource = control.ExpressionResource;
            if (control.SuggestEnable)
            {
                BentityOperation operation;
                if (control.SuggestOperationId.IsEmpty)
                {
                    operation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, control.EntityName);
                }
                else
                {
                    operation = (BentityOperation)runningContext.Service<IOperationService>().Get(control.SuggestOperationId);
                }

                if (operation != null)
                {
                    expressionResource.Providers.Add(new VariableExpressionResourceProvider(control.DesignId, string.Empty, operation.Bentity, string.Empty));
                    expressionResource.Queriables.Set(string.Empty);
                }
            }
            return expressionResource;
        }
    }

    #endregion

}
