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

using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 表达式片段
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a4117003-d1e2-4ef7-9eb3-92238cb44fc2")] // 037011a4e2d1f74e9eb392238cb44fc2
    public sealed class AutoNumberExpressionSegment: AutoNumberSegment
    {
        /// <summary>
        /// 
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="referenceTime"></param>
        /// <param name="autoNumberContext"></param>
        /// <returns></returns>
        protected override string EvaluateImpl(IRunningContext runningContext, Edata data, DateTime referenceTime, AutoNumberContext autoNumberContext)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, Parent.Bfield.Parent.ExpressionResource);
            expressionContext.VariableSources.Set(string.Empty, data);
            return Expression.Evaluate<string>(runningContext, expressionContext) ?? string.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeImpl(IRunningContext runningContext)
        {
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            Bentity bentity = Parent.Bfield.Parent;

            ExpressionResource expressionResource = bentity.ExpressionResource;
            JoinFieldBits joinFieldBits = EntityVariable.GetFieldBits(entityConfigurator, expressionResource, string.Empty, Expression);
            Parent.DependEntityFieldBits.AddRange(joinFieldBits.EnsureRoot().Bits.GetFields());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Expression?.ToString();
        }
    }
}
