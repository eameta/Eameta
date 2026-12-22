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

using Ea.Authorization.Field;
using Ea.Data;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 字段权限评估
    /// </summary>
    public static class BfieldPurviewEvaluator
    {
        /// <summary>
        /// 获取字段在当前用户下的权限集合
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static BfieldPurviewTypes GetPurviewTypes(Bfield bfield, IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(bfield), bfield);
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            switch (bfield.RightMode)
            {
                case BfieldRightMode.Independent:
                    return GetIndependentPurviewTypes(bfield, runningContext);

                case BfieldRightMode.Conditional:
                    return GetConditionalPurviewTypes(bfield, runningContext);

                default:
                    // 未启用字段授权时不做限制
                    return BfieldPurviewTypes.All;
            }
        }

        /// <summary>
        /// 检查字段在指定场景下的权限
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="runningContext"></param>
        /// <param name="usage"></param>
        /// <returns></returns>
        public static bool CheckPurview(Bfield bfield, IRunningContext runningContext, BfieldRightUsage usage)
        {
            return (GetPurviewTypes(bfield, runningContext) & ToPurviewType(usage)) > 0;
        }

        /// <summary>
        /// 获取使用场景对应的权限类型
        /// </summary>
        /// <param name="usage"></param>
        /// <returns></returns>
        public static BfieldPurviewTypes ToPurviewType(BfieldRightUsage usage)
        {
            switch (usage)
            {
                case BfieldRightUsage.Add:
                    return BfieldPurviewTypes.Add;

                case BfieldRightUsage.Modify:
                    return BfieldPurviewTypes.Modify;

                default:
                    return BfieldPurviewTypes.Read;
            }
        }

        /// <summary>
        /// 独立授权：按角色合并后的字段权限
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private static BfieldPurviewTypes GetIndependentPurviewTypes(Bfield bfield, IRunningContext runningContext)
        {
            UserRight userRight = UserRight.Get(runningContext, Principal.Current);
            return userRight.CheckBfield(bfield);
        }

        /// <summary>
        /// 条件授权：分别求值查询、新增、修改三个静态条件（为空表示允许）
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private static BfieldPurviewTypes GetConditionalPurviewTypes(Bfield bfield, IRunningContext runningContext)
        {
            BfieldPurviewTypes types = BfieldPurviewTypes.None;
            ExpressionContext expressionContext = null;

            if (Evaluate(bfield.QueryRightCondition, runningContext, ref expressionContext))
            {
                types |= BfieldPurviewTypes.Read;
            }

            if (Evaluate(bfield.AddRightCondition, runningContext, ref expressionContext))
            {
                types |= BfieldPurviewTypes.Add;
            }

            if (Evaluate(bfield.ModifyRightCondition, runningContext, ref expressionContext))
            {
                types |= BfieldPurviewTypes.Modify;
            }

            return types;
        }

        /// <summary>
        /// 求值静态授权条件
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        private static bool Evaluate(Expression condition, IRunningContext runningContext, ref ExpressionContext expressionContext)
        {
            if (Expression.IsNullOrEmpty(condition))
            {
                return true;
            }

            expressionContext ??= ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext));
            return condition.Evaluate<bool>(runningContext, expressionContext);
        }
    }
}
