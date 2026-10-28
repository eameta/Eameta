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

using Ea.Authorization;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 检查所有系统角色权限（给定的所有系统角色）
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Purview, ArgCount = 1)]
    public class CheckAllSystemRolesExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "CheckAllSystemRoles";

        /// <summary>
        /// 
        /// </summary>
        public CheckAllSystemRolesExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="systemRoles"></param>
        public CheckAllSystemRolesExpression(Expression systemRoles) : base(systemRoles)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression SystemRoles
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Token
        {
            get { return TOKEN; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new CheckAllSystemRolesExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            string systemRoles = SystemRoles.Evaluate<string>(runningContext, expressionContext);
            foreach(string systemRole in Plain.DeserializeStringArray(systemRoles))
            {
                if (!Principal.Current.IsInRole(systemRole))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new CheckAllSystemRolesExpressionDisplayText(this));
        }
    }
}

