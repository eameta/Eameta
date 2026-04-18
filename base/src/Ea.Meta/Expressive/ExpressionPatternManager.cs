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

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ExpressionPatternManager
    {
        private readonly Dictionary<Type, List<IExpressionPattern>> typePatterns = new Dictionary<Type, List<IExpressionPattern>>();
        private readonly IList<IExpressionPattern> patterns = new List<IExpressionPattern>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private ExpressionPatternManager(Kernel kernel)
        {
            foreach(IExpressionPattern pattern in kernel.Extension.CreateInstances<IExpressionPattern>())
            {
                foreach(Type supportType in pattern.SupportTypes)
                {
                    List<IExpressionPattern> list;
                    if (!typePatterns.TryGetValue(supportType, out list))
                    {
                        typePatterns.Add(supportType, list = new List<IExpressionPattern>());
                    }
                    list.Add(pattern);
                }
                patterns.Add(pattern);
            }
            patterns = ((List<IExpressionPattern>) patterns).AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <param name="pattern"></param>
        /// <returns></returns>
        public bool Match(IRunningContext runningContext, ExpressionResource resource, Expression expression, out IExpressionPattern pattern)
        {
            Type expressionType = expression.GetType();

            List<IExpressionPattern> patternList;
            if (!typePatterns.TryGetValue(expressionType, out patternList))
            {
                pattern = null;
                return false;
            }

            foreach(IExpressionPattern item in patternList)
            {
                // 找到符合的第一个匹配项即返回
                if (item.IsMatch(runningContext, resource, expression))
                {
                    pattern = item;
                    return true;
                }
            }

            pattern = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<IExpressionPattern> Patterns
        {
            get { return patterns; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ExpressionPatternManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<ExpressionPatternManager>(delegate { return new ExpressionPatternManager(kernel); });
        }
    }
}
