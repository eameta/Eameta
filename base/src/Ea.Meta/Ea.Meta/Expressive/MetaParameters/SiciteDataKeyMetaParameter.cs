using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Expressive.MetaParameters
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("976f7703-0ea1-4a94-a8ad-1487715db85b")] //03776f97a10e944aa8ad1487715db85b
    public sealed class SiciteDataKeyMetaParameter: AbstractMetaParameter<DataKey>, ISiciteDataKeyVariableParameter
    {
        private IList<string> entityNames;
        private Int32Expression entitySnExpression;

        /// <summary>
        /// 实体表
        /// </summary>
        public string EntityName { get; set; }

        /// <summary>
        /// 筛选条件
        /// </summary>
        public Expression FilterCondition { get; set; }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IdParameterName { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        /// <returns></returns>
        public IEnumerable<string> GetAllEntityNames(IRunningContext runningContext, EntityConfigurator configurator)
        {
            return entityNames;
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
            return EntityName == entityName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Expression GetEntitySnExpression(IRunningContext runningContext)
        {
            return entitySnExpression;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            IdParameterName = Name + "_Id";
            entityNames = new List<string>() { EntityName }.AsReadOnly();
            entitySnExpression = new Int32Expression(runningContext.Service<IEntityService>().Get(EntityName).Sn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public override string GetValueDisplayText(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            object value = GetValue(runningContext, expressionContext);
            if (value == null)
            {
                return null;
            }
            
            DataKey typedValue = (DataKey)value;
            if (typedValue.IsEmpty)
            {
                return string.Empty;
            }

            return Inquiry.GetToken(runningContext, typedValue);
        }
    }
}
