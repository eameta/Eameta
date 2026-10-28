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
using Ea.Data.Computing;
using Ea.Data.Computing.Dependent;
using Ea.Data.Primitive;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractIdCiteBfield : AbstractCiteBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public EntityIdCite EntityIdCite
        {
            get { return (EntityIdCite)EntityCite; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected override bool IsMatchImpl(IRunningContext runningContext, IParameter parameter)
        {
            return parameter.GetDataType(runningContext) is DataKeyType;
        }

        #region 初始值

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="data"></param>
        /// <param name="initials"></param>
        protected override void FillInitialValue(IRunningContext runningContext, ExpressionContext expressionContext, Edata data, IDataIsland initials = null)
        {
            base.FillInitialValue(runningContext, expressionContext, data);

            if (!Expression.IsNullOrEmpty(InitialValue))
            {
                object initialValue = InitialValue.Evaluate<object>(runningContext, expressionContext);
                if (initialValue is DataKey dataKey)
                {
                    data.SetDataKey(EntityIdCite, dataKey);
                }
                else if (initialValue is Comb comb && EntityIdCite is EntitySicite entitySicite)
                {
                    data[entitySicite.LocalIdFieldName] = comb;
                }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        protected override object GetValueImpl(Edata data)
        {
            return data.GetDataKey(EntityIdCite);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool ValidateImpl(IRunningContext runningContext, Edata data, bool silence)
        {
            if (!base.ValidateImpl(runningContext, data, silence))
            {
                return false;
            }

            if (IsEmptiable)
            {
                return true;
            }

            if (!data.GetDataKey(EntityIdCite).IsEmpty)
            {
                return true;
            }

            if (silence)
            {
                return false;
            }
            else
            {
                throw BentityValidatingException.Create(runningContext, "不能为空", data.DataKey, Name);
            }
        }

        /// <summary>
        /// 是否是依存字段或子表的父字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool IsDependentTargetOrChildParent(IRunningContext runningContext)
        {
            if (Parent.ParentBfield == this)
            {
                return true;
            }

            foreach(DependentComputing dependentComputing in runningContext.Service<IBentityComputingService>().GetAll<DependentComputing>())
            {
                if (dependentComputing.TargetIdCiteBfield == this)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
