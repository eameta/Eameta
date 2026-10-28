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
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("95d77403-cb9b-4bc6-a9ba-1d78f0d8554e")] //0374d7959bcbc64ba9ba1d78f0d8554e
    public class NumericOffsetItem : SecondaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public NumericOffsetComputing Parent { get; internal set; }

        /// <summary>
        /// 
        /// </summary>
        public string TargetBfieldName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public AbstractFieldBfield TargetBfield { get; private set; }

        /// <summary>
        /// 偏移方向（真=正向、假=负向）
        /// </summary>
        public bool OffsetDirection { get; set; } = true;

        /// <summary>
        /// 
        /// </summary>
        public Expression OffsetExpression { get; set; }

        /// <summary>
        /// 来源表侦听项
        /// </summary>
        public IList<JoinField> SourceListenFields { get; private set; }

        /// <summary>
        /// 计算偏移量
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public decimal EvaluateOffsetValue(IRunningContext runningContext, Edata source)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(Parent.SourceSourcePrefix, source);
            object value = OffsetExpression.Evaluate<object>(runningContext, expressionContext);
            return OffsetDirection ? Convert.ToDecimal(value) : -Convert.ToDecimal(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            if (Expression.IsNullOrEmpty(OffsetExpression))
            {
                throw new MetaModelException(this, $"{runningContext.Resource.GetPropertyString<NumericOffsetItem>(nameof(NumericOffsetItem.OffsetExpression))}不能为空");
            } 
            TargetBfield = Parent.TargetBentity.Get(TargetBfieldName).As<AbstractFieldBfield>();
            SourceListenFields = JoinField.FindFields(runningContext, Parent.SourceSourcePrefix, Parent.SourceEntityName, OffsetExpression, false).AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return String.Format("{0} -> {1}",
                                        OffsetExpression?.GetDisplayPlain(runningContext, ExpressionResource),
                                        TargetBfield.GetDesigningDisplayName(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel
        {
            get { return Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(NumericOffsetComputing.Items), Id);
        }
    }
}
