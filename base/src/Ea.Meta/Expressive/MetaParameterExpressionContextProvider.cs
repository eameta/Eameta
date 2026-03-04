using System;
using System.Collections.Generic;
using System.Text;
using Ea.Customization;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MetaParameterExpressionContextProvider: IExpressionContextProvider
    {
        private readonly MetaParameterProvider parameters = new MetaParameterProvider();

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
        sealed class MetaParameterProvider : IParameterProvider
        {
            bool IParameterProvider.TryGet(IRunningContext runningContext, string name, out object value)
            {
                if (name.StartsWith(AbstractMetaParameter.META_PREFIX))
                {
                    Comb id = Plain.DeserializeComb(name.Substring(AbstractMetaParameter.META_PREFIX.Length));
                    MetaParameterValueCustom metaParameterValue;
                    if (runningContext.Service<ICustomService>().TryGet(runningContext, id.ToString(), out metaParameterValue))
                    {
                        value = metaParameterValue.TypedValue;
                        return true;
                    }

                    if (runningContext.Service<IMetaParameterService>().TryGet(id, out AbstractMetaParameter metaParameter))
                    {
                        value = metaParameter.GetDefaultValue(runningContext);
                        return true;
                    }
                }

                value = null;
                return false;
            }
        }

        #endregion
    }
}
