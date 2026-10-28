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

using Ea.Data;
using Ea.Expressive;
using Ea.Operational;
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CheckAllSystemRolesExpressionDisplayTextPlainAdapter : AbstractExpressionDisplayTextPlainAdapter<CheckAllSystemRolesExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, CheckAllSystemRolesExpressionDisplayText displayText, StringBuilder writer)
        {
            CheckAllSystemRolesExpression expression = displayText.Expression;

            Type type = expression.GetType();
            writer.Append(runningContext.Kernel.Resource.GetString(type) ?? type.Name);
            writer.Append(Formatter.LEFT_BRACKET);

            string systemRoles = expression.SystemRoles.As<StringExpression>().Value;
            List<string> roleDisplayNames = new List<string>();
            foreach (string systemRoleName in Plain.DeserializeStringArray(systemRoles))
            {
                if (SystemRolesUtil.TryGet(systemRoleName, out SystemRoles systemRole))
                {
                    roleDisplayNames.Add(runningContext.GetString(systemRole));
                }
                else if (runningContext.Service<IBentityService>().TryGet(systemRoleName, out Bentity bentity))
                {
                    roleDisplayNames.Add(bentity.DisplayName.Get(runningContext));
                }
                else
                {
                    roleDisplayNames.Add(systemRoleName);
                }
            }
            writer.Append(CUtil.Join(roleDisplayNames, ","));

            writer.Append(Formatter.RIGHT_BRACKET);
        }
    }
}
