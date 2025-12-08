using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Aggregative
{
    /// <summary>
    /// 
    /// </summary>
    public static class EdataAggregate
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="method"></param>
        /// <param name="emptyAsZero"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        public static object Calculate(ICollection<Edata> sources, AggregateMethod method, bool emptyAsZero, IList<EntityField> fields)
        {
            ArgumentValidation.CheckNull(nameof(sources), sources);

            switch (method)
            {
                case AggregateMethod.Sum:
                    return EdataAggregateSum.Calculate(sources, fields[0]);

                case AggregateMethod.Count:
                    return Count(sources);

                case AggregateMethod.Average:
                    return EdataAggregateAverage.Calculate(sources, fields[0]);

                case AggregateMethod.Max:
                    return EdataAggregateMax.Calculate(sources, fields[0], emptyAsZero);

                case AggregateMethod.Min:
                    return EdataAggregateMin.Calculate(sources, fields[0], emptyAsZero);

                case AggregateMethod.Hash:
                    return EdataAggregateHash.Calculate(sources, fields);

                default:
                    throw new NotSupportedException(method.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <returns></returns>
        private static int Count(ICollection<Edata> sources)
        {
            int result = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result++;
            }
            return result;
        }
    }
}
