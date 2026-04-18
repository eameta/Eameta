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
using Ea.Expressive;

namespace Ea.Data.Filling.Field
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TSource"></typeparam>
    /// <typeparam name="TTarget"></typeparam>
    public abstract class AbstractBfieldFilling<TSource, TTarget>: IBfieldFilling
        where TSource: Bfield
        where TTarget: Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        protected AbstractBfieldFilling()
        {
            Id = Util.GetTypeFixedId(GetType());
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type SourceType
        {
            get { return typeof (TSource); }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type TargetType
        {
            get { return typeof (TTarget); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string GetDisplayName(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.Resource.GetString(GetType()) ?? GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="targetBfield"></param>
        /// <returns></returns>
        bool IBfieldFilling.IsMatch(IRunningContext runningContext, Bfield sourceBfield, Bfield targetBfield)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(targetBfield);
#endif
            return IsMatch(runningContext, (TSource) sourceBfield, (TTarget) targetBfield);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="targetBfield"></param>
        /// <returns></returns>
        protected virtual bool IsMatch(IRunningContext runningContext, TSource sourceBfield, TTarget targetBfield)
        {
            return true;
        }

        /// <summary>
        /// 执行装填
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="fillingItem"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="sourceName"></param>
        /// <param name="targetBfield"></param>
        /// <param name="targetName"></param>
        void IBfieldFilling.Fill(IRunningContext runningContext, ExpressionContext expressionContext, BfieldToBfieldFillingItem fillingItem, Bfield sourceBfield, Edata source, Bfield targetBfield, Edata target)
        {
            Fill(runningContext, expressionContext, fillingItem, (TSource)sourceBfield, null, source, (TTarget)targetBfield, null, target);
        }

        /// <summary>
        /// 数据转换装填
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="fillingItem"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="sourceName"></param>
        /// <param name="sourceData"></param>
        /// <param name="targetBfield"></param>
        /// <param name="targetName"></param>
        /// <param name="targetData"></param>
        protected abstract void Fill(IRunningContext runningContext, ExpressionContext expressionContext, BfieldToBfieldFillingItem fillingItem, TSource sourceBfield, string sourceName, Edata sourceData, TTarget targetBfield, string targetName, Edata targetData);
    }
}
