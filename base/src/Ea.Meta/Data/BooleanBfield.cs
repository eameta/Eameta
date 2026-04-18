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
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Globalization;
using Ea.UI;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ViewCreation(typeof(BooleanType))]
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [BfieldDataTypes(typeof(BooleanType))]
    [GuidAttribute("d1d57403-9418-40db-b196-6a564e449908")] //0374d5d11894db40b1966a564e449908
    public sealed class BooleanBfield : AbstractFieldBfield
    {
        private MetaMultilingualText trueText;
        private MetaMultilingualText falseText;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsEmptiable
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        public override TextAlign DefaultTextAlign
        {
            get { return TextAlign.Center; }
        }

        /// <summary>
        /// 常用布尔含义
        /// </summary>
        public BooleanMeaning UsualMeaning
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaMultilingualText TrueText
        {
            get { return trueText ??= new MetaMultilingualText(this, nameof(TrueText)); }
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaMultilingualText FalseText
        {
            get { return falseText ??= new MetaMultilingualText(this, nameof(FalseText)); }
        }

        /// <summary>
        /// 
        /// </summary>
        public ColorType TrueColor
        {
            get;
            set;
        } = ColorType.Success;

        /// <summary>
        /// 
        /// </summary>
        public ColorType FalseColor
        {
            get;
            set;
        } = ColorType.Secondary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetTrueText(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            if (UsualMeaning != 0)
            {
                return BooleanUtil.GetDisplayName(kernel, UsualMeaning, true);
            }
            return TrueText.Get(runningContext) ?? BooleanUtil.GetDisplayName(kernel, BooleanMeaning.YesNo, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetFalseText(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            if (UsualMeaning != 0)
            {
                return BooleanUtil.GetDisplayName(kernel, UsualMeaning, false);
            }
            return FalseText.Get(runningContext) ?? BooleanUtil.GetDisplayName(kernel, BooleanMeaning.YesNo, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            if(UsualMeaning != 0)
            {
                return BooleanUtil.GetDisplayName(runningContext.Kernel, UsualMeaning, (bool)value);
            }

            string trueText = TrueText.Get(runningContext),
                falseText = FalseText.Get(runningContext);

            if (trueText != null || falseText != null)
            {
                return (bool)value ? trueText : falseText;
            }

            return (bool) value
                         ? runningContext.Kernel.Resource.GetString(UsualText.True)
                         : runningContext.Kernel.Resource.GetString(UsualText.False);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public Expression CreateEqCondition(string sourcePrefix, string joinPrefix, bool value)
        {
            return new EqExpression(new VariableExpression(new VariableName(sourcePrefix, joinPrefix, EntityFieldName)), ValueExpression.Create(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressions"></param>
        protected override void AddCandidateExpressions(IRunningContext runningContext, ICollection<DisplayNamedExpressions> expressions)
        {
            base.AddCandidateExpressions(runningContext, expressions);
            Kernel kernel = runningContext.Kernel;
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.True), TrueExpression.Instance));
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.False), FalseExpression.Instance));
        }
    }
}
