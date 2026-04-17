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
using System.Linq;
using System.Text;

namespace Ea.Collections
{
    /// <summary>
    /// 比较工具
    /// </summary>
    public static class CompareUtil
    {
        /// <summary>
        /// 创建对象比较方法
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="comparison">带运行上下文的对象比较方法</param>
        /// <returns></returns>
        public static Comparison<T> CreateComparison<T>(IRunningContext runningContext, Func<IRunningContext, T, T, int> comparison)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(comparison), comparison);
            return new ComparisonWithRunningContext<T>(runningContext, comparison).Compare;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        private sealed class ComparisonWithRunningContext<T>
        {
            private readonly IRunningContext runningContext;
            private readonly Func<IRunningContext, T, T, int> comparison;

            public ComparisonWithRunningContext(IRunningContext runningContext, Func<IRunningContext, T, T, int> comparison)
            {
                this.runningContext = runningContext;
                this.comparison = comparison;
            }

            public int Compare(T item1, T item2)
            {
                return comparison(runningContext, item1, item2);
            }
        }
    }
}
