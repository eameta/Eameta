using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataItemResourceParameterWrapper : IParameter
    {
        private readonly DataItemResource dataItemResource;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataItemResource"></param>
        public DataItemResourceParameterWrapper(DataItemResource dataItemResource)
        {
            ArgumentValidation.CheckNull(nameof(dataItemResource), dataItemResource);
            this.dataItemResource = dataItemResource;
        }

        /// <summary>
        /// 
        /// </summary>
        string IParameter.Name
        {
            get { return dataItemResource.GlobalName; }
        }

        /// <summary>
        /// 
        /// </summary>
        ParameterType IParameter.ParameterType
        {
            get { return ParameterType.Var; }
        }

        /// <summary>
        /// 是否是全局参数
        /// </summary>
        public bool IsGlobal
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        string IParameter.FriendlyName
        {
            get { return null; }
        }

        /// <summary>
        /// 
        /// </summary>
        Type IParameter.Type
        {
            get { return dataItemResource.Type; }
        }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public DataType GetDataType(IRunningContext runningContext)
        {
            if (dataItemResource.TryGetSpec<DataType>(out DataType dataType))
            {
                return dataType;
            }
            else
            {
                return DataTypeFactory.Instance.Get(dataItemResource.Type, 0, 0, 0);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        object IParameter.GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return expressionContext.Parameters.Get(runningContext, dataItemResource.GlobalName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string IParameter.GetDisplayName(IRunningContext runningContext)
        {
            return dataItemResource.DisplayName.Get(runningContext);
        }
    }
}
