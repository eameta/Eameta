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

            // 同一表达式类型下可能有多个模式同时匹配（例如“引用字段 == 参数”既匹配字段模式、也匹配参数模式），
            // 由模式自身声明优先级，按优先级从高到低排序，匹配时仍取第一个。
            // OrderByDescending 为稳定排序，优先级相同的模式保持扩展扫描顺序。
            patterns = patterns.OrderByDescending(pattern => pattern.Priority).ToList().AsReadOnly();
            foreach (Type supportType in typePatterns.Keys.ToList())
            {
                typePatterns[supportType] = typePatterns[supportType].OrderByDescending(pattern => pattern.Priority).ToList();
            }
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
        /// 获取指定表达式类型下按优先级排序的模式集合（供测试及诊断使用）
        /// </summary>
        /// <param name="expressionType"></param>
        /// <returns></returns>
        internal IList<IExpressionPattern> GetPatterns(Type expressionType)
        {
            ArgumentValidation.CheckNull(nameof(expressionType), expressionType);
            List<IExpressionPattern> patternList;
            if (!typePatterns.TryGetValue(expressionType, out patternList))
            {
                return Array.Empty<IExpressionPattern>();
            }
            return patternList.AsReadOnly();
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
