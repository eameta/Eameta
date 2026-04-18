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
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Guid("bed57403-0957-4290-a813-a806a543244c")] //0374d5be57099042a813a806a543244c
    public sealed class BentityIntercomputation : AbstractBentityIntercomputation
    {
        IList<EntityField> affectedFields;
        BentityIntercomputationFilling filling;

        /// <summary>
        /// 
        /// </summary>
        public override IEnumerable<EntityField> AffectedFields
        {
            get => affectedFields;
        }

        /// <summary>
        /// 装填
        /// </summary>
        public BentityIntercomputationFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                filling = value;
                if (value != null)
                {
                    value.Parent = this;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            Filling.EnsureInitialized(runningContext);
            affectedFields = new List<EntityField>(Filling.TargetDependentFieldBits.EnsureRoot().Bits.GetFields());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return string.IsNullOrEmpty(ModelComment) ? base.InnerGetDesigningDisplayName(runningContext) : ModelComment;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="updatedFields"></param>
        /// <param name="fillingSettings"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, Edata current, EntityFieldBits updatedFields, FillingSettings fillingSettings)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            expressionContext.VariableSources.Set(DIR_HOST, current);

            if (!Expression.IsNullOrEmpty(Precondition))
            {
                if (!Precondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    return;
                }
            }

            Filling.Fill(runningContext, expressionContext, fillingSettings);
        }
    }
}
