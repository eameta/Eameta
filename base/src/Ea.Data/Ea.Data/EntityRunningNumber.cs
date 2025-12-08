using Ea.Concurrent;
using Ea.Data.Primitive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class EntityRunningNumber
    {
        readonly ConcurrentInt64Counter longCounter;
        readonly ConcurrentInt32Counter intCounter;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="field"></param>
        internal EntityRunningNumber(IRunningContext runningContext, EntityField field)
        {
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(field.Parent.Name);
            object current = criteria.Converging.Max(field.ToExpression());
            if (field.DataType is Int64Type)
            {
                longCounter = new ConcurrentInt64Counter(current == null ? 0L : (long)current);
            }
            else
            {
                intCounter = new ConcurrentInt32Counter(current == null ? 0 : (int)current);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public object GetCurrent()
        {
            if (intCounter != null)
            {
                return intCounter.Value;
            }
            else
            {
                return longCounter.Value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public object GetNext()
        {
            if (intCounter != null)
            {
                return intCounter.Increment();
            }
            else
            {
                return longCounter.Increment();
            }
        }
    }
}
