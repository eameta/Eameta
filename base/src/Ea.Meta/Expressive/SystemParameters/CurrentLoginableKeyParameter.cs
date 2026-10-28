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
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Primitive;

namespace Ea.Expressive.SystemParameters
{
    /// <summary>
    /// 当前登录账号
    /// </summary>
    public sealed class CurrentLoginableKeyParameter : AbstractDataKeyParameter, IBiciteDataKeyVariableParameter
    {
        private readonly string entitySnParameterName = BuildName(typeof(CurrentLoginableEsnParameter));
        private readonly string idParameterName = BuildName(typeof(CurrentLoginableIdParameter));

        /// <summary>
        /// 
        /// </summary>
        public string EntitySnParameterName => entitySnParameterName;

        /// <summary>
        /// 
        /// </summary>
        public string IdParameterName => idParameterName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurator"></param>
        /// <returns></returns>
        public IEnumerable<string> GetAllEntityNames(IRunningContext runningContext, EntityConfigurator configurator)
        {
            return new string[] { BentitySpec.Get<LoginableBentitySpec>(runningContext).EntityName };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, EntityConfigurator configurator, string entityName)
        {
            return BentitySpec.Get<LoginableBentitySpec>(runningContext).EntityName == entityName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Expression GetEntitySnExpression(IRunningContext runningContext)
        {
            return new ParameterExpression(EntitySnParameterName);
        }

        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public override object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return Principal.Current.Identity.LoginableKey;
        }
    }
}
