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
using System.Text;
using Ea.Data;
using Ea.Expressive;
using Org.BouncyCastle.Asn1.X509.Qualified;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ParameterRelationalExpressionRightShortcutSelect : AbstractExpressionShortcutSelect
    {
        /// <summary>
        /// 
        /// </summary>
        public Type DataType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        protected override void AddDirects(ICollection<UsualExpression> expressions)
        {
            base.AddDirects(expressions);

            if (DataType != null)
            {
                if (DataType == typeof(bool))
                {
                    expressions.Add(new UsualExpression(BooleanUtil.GetDisplayName(Kernel, BooleanMeaning.TrueFalse, true), TrueExpression.Instance));
                    expressions.Add(new UsualExpression(BooleanUtil.GetDisplayName(Kernel, BooleanMeaning.TrueFalse, false), FalseExpression.Instance));
                }
            }
        }
    }
}
