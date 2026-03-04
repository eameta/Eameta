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
    public sealed class CurrentLoginableEsnParameter : AbstractInt32Parameter, IEdataParameter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        /// <returns></returns>
        public IEnumerable<string> GetAllEntityNames(IRunningContext runningContext, EntityConfigurator configurator)
        {
            return new string[] { BentitySpec.Get<LoginableBentitySpec>(runningContext).EntityName };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, EntityConfigurator configurator, string entityName)
        {
            return BentitySpec.Get<LoginableBentitySpec>(runningContext).EntityName == entityName;
        }

        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public override object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return BentitySpec.Get<LoginableBentitySpec>(runningContext).Bentity.Entity.Sn;
        }
    }
}
