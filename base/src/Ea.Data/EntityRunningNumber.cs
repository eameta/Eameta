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
