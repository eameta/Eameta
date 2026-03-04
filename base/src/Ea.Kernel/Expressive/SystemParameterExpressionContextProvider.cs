using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class SystemParameterExpressionContextProvider: IExpressionContextProvider
    {
        private readonly SystemParameterProvider parameters = new SystemParameterProvider();

        IVariableSourceProvider IExpressionContextProvider.VariableSources
        {
            get { return null; }
        }

        IParameterProvider IExpressionContextProvider.Parameters
        {
            get { return parameters; }
        }

        #region 参数提供器

        /// <summary>
        /// 
        /// </summary>
        sealed class SystemParameterProvider : IParameterProvider
        {
            bool IParameterProvider.TryGet(IRunningContext runningContext, string name, out object value)
            {
                IParameter parameter;
                if (SystemParameterManager.GetManager(runningContext.Kernel).TryGet(name, out parameter))
                {
                    value = parameter.GetValue(runningContext, null);
                    return true;
                }

                value = null;
                return false;
            }
        }

        #endregion
    }
}
