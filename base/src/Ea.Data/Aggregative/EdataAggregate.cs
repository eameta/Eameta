// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
