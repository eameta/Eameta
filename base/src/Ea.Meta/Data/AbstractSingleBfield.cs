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

using Ea.Data.Primitive;
using Ea.Data.Validating;
using Ea.Expressive;
using System;
using System.Collections.Generic;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [BfieldDataTypes(typeof(SingleType))]
    public abstract class AbstractSingleBfield : AbstractNumericBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public override object Zero
        {
            get { return Single.Epsilon; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual string GetFormatString()
        {
            return string.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetSampleText(IRunningContext runningContext)
        {
            return Single.Epsilon.ToString(GetFormatString());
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
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Zero), SingleExpression.Zero));
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Max), SingleExpression.Max));
            expressions.Add(new DisplayNamedExpressions(kernel.Resource.GetString(UsualText.Min), SingleExpression.Min));
        }
    }
}