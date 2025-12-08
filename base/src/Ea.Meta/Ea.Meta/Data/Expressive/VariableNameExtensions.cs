using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public static class VariableNameExtensions
    {
        /// <summary>
        /// 获取字段
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public static EntityField GetField(this VariableName variableName, IRunningContext runningContext, ExpressionResource expressionResource)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            return EntityVariable.GetField(entityConfigurator, expressionResource, variableName);
        }
    }
}
