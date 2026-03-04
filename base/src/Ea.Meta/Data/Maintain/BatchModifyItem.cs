using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a39c8303-40bd-42bf-ba9c-6aeba1fa11b1")] //03839ca3bd40bf42ba9c6aeba1fa11b1
    public sealed class BatchModifyItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string FieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get;
            set;
        }

        /// <summary>
        /// 采用表达式
        /// </summary>
        public bool EnableExpression
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void Apply(IRunningContext runningContext, Edata data)
        {
            Entity entity = data.Entity;
            Type fieldType = entity.Fields[FieldName].DataType.NetType;
            if (EnableExpression)
            {
                ExpressionContext expressionContext = ExpressionContext.Create(runningContext, entity.ExpressionResource);
                expressionContext.VariableSources.Set(string.Empty, data);
                data[FieldName] = Expression.Evaluate(runningContext, expressionContext, fieldType);
            }
            else
            {
                data[FieldName] = runningContext.Kernel.Plain.Deserialize(fieldType, Value);
            }
        }
    }
}
