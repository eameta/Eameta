using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractExpressionContextProvider : IExpressionContextProvider
    {
        /// <summary>
        /// 变量来源提供器
        /// </summary>
        public virtual IVariableSourceProvider VariableSources
        {
            get { return null; }
        }

        /// <summary>
        /// 参数提供器
        /// </summary>
        public virtual IParameterProvider Parameters
        {
            get { return null; }
        }
    }
}
