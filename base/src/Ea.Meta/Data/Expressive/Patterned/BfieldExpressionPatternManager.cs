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
using Ea.Expressive;
using Ea.Globalization;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BfieldExpressionPatternManager
    {
        private readonly List<IBfieldExpressionPattern> patterns = new List<IBfieldExpressionPattern>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private BfieldExpressionPatternManager(Kernel kernel)
        {
            foreach(IExpressionPattern pattern in ExpressionPatternManager.GetInstance(kernel).Patterns)
            {
                IBfieldExpressionPattern bfieldExpressionPattern = pattern as IBfieldExpressionPattern;
                if (bfieldExpressionPattern != null)
                {
                    patterns.Add(bfieldExpressionPattern);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public List<Duality<IBfieldExpressionPattern, Expression>> Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, Bfield bfield)
        {
            List<Duality<IBfieldExpressionPattern, Expression>> results = new List<Duality<IBfieldExpressionPattern, Expression>>();
            foreach(IBfieldExpressionPattern bfieldExpressionPattern in patterns)
            {
                Expression template;
                if (bfieldExpressionPattern.Match(runningContext, resource, sourcePrefix, joinPrefix, bfield, out template))
                {
                    results.Add(new Duality<IBfieldExpressionPattern, Expression>(bfieldExpressionPattern, template));
                }
            }
            ResourceManager rm = runningContext.Kernel.Resource;
            return Sort(results, rm);
        }

        /// <summary>
        /// 按模板优先级降序、显示名升序稳定排序
        /// </summary>
        /// <param name="results"></param>
        /// <param name="resourceManager"></param>
        /// <returns></returns>
        internal static List<Duality<IBfieldExpressionPattern, Expression>> Sort(List<Duality<IBfieldExpressionPattern, Expression>> results, ResourceManager resourceManager)
        {
            ArgumentValidation.CheckNull(nameof(results), results);
            ArgumentValidation.CheckNull(nameof(resourceManager), resourceManager);

            // OrderByDescending + ThenBy 为稳定排序：同优先级、同显示名的样板保持扩展扫描顺序。
            return results
                .OrderByDescending(item => item.One.TemplatePriority)
                .ThenBy(item => resourceManager.GetString(item.One.GetType()), StringComparer.CurrentCulture)
                .ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static BfieldExpressionPatternManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            return kernel.ObjectPool.GetSingleton<BfieldExpressionPatternManager>(delegate { return new BfieldExpressionPatternManager(kernel); });
        }
    }
}
