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
using System.Reflection;
using Ea.Data.Expressive;
using Ea.Data.Island;
using Ea.Expressive;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BfieldFormulaInnercomputing: AbstractInnercomputing
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formula"></param>
        /// <param name="dependentFields"></param>
        internal BfieldFormulaInnercomputing(BfieldFormula formula, JoinEntityFieldBits dependentFields)
            : base(MetaUtil.BuildPath(formula.Parent) + "|" + nameof(BfieldFormula), dependentFields, formula.Parent.EntityFields)
        {
#if DEBUG
            Debug.AssertIsNotNull(formula);
#endif
            Formula = formula;
        }

        /// <summary>
        /// 
        /// </summary>
        public BfieldFormula Formula
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return $"{runningContext.Kernel.Resource.GetString(typeof(BfieldFormula))??nameof(BfieldFormula)}/{Formula.Parent.GetDesigningDisplayName(runningContext)}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningPrompt(IRunningContext runningContext)
        {
            return Formula.GetDesignPrompt(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        protected override void Execute(IRunningContext runningContext, Edata data, EntityFieldBits updatedFields)
        {
            if (data.Status == DataStatus.Deleting)
            {
                return;
            }

            AbstractNativeBfield bfield = Formula.Parent;
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, bfield.ExpressionResource);
            expressionContext.VariableSources.Set(bfield.Parent.SourcePrefix, data);
            if (Formula.Precondition == null || Formula.Precondition.Evaluate<bool>(runningContext, expressionContext))
            {
                object value = Formula.Expression.Evaluate(runningContext, expressionContext, typeof(object));
                bfield.SetValue(data, value);
                if (Logger.IsDebugEnabled)
                {
                    Logger.Debug($"Evaluate formula {Formula.Expression} = {value}");
                }
                runningContext.GetDataIsland().Set(data.DataKey, data.Diff());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void ExecuteWithoutIsland(IRunningContext runningContext, Edata data)
        {
            AbstractNativeBfield bfield = Formula.Parent;
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, bfield.ExpressionResource);
            expressionContext.VariableSources.Set(bfield.Parent.SourcePrefix, data);
            if (Formula.Precondition == null || Formula.Precondition.Evaluate<bool>(runningContext, expressionContext))
            {
                object value = Formula.Expression.Evaluate(runningContext, expressionContext, typeof(object));
                bfield.SetValue(data, value);
            }
        }
    }
}
