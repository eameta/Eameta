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
    /// 当前用户
    /// </summary>
    public sealed class CurrentIdentityKeyParameter : AbstractDataKeyParameter, IBiciteDataKeyVariableParameter
    {
        private readonly string entitySnParameterName = BuildName(typeof(CurrentIdentityEsnParameter));
        private readonly string idParameterName = BuildName(typeof(CurrentIdentityIdParameter));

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
            return new string[] { BentitySpec.Get<IdentityBentitySpec>(runningContext).EntityName };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, EntityConfigurator configurator, string entityName)
        {
            return BentitySpec.Get<IdentityBentitySpec>(runningContext).EntityName == entityName;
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
            return Principal.Current.Identity.Key;
        }
    }
}
