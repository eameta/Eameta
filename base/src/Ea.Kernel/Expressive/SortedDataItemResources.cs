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

using Ea.Authentication;
using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 排序后的数据资源，环境类的资源排在后面
    /// </summary>
    public sealed class SortedDataItemResources
    {
        private readonly List<(DataItemResource, string)> queriables = new ();
        private readonly List<(DataItemResource, string)> variables = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        public SortedDataItemResources(ExpressionResource expressionResource)
        {
            HashSet<string> globalNameMap = new();

            foreach (DataItemResource queriable in expressionResource.Queriables)
            {
                if (globalNameMap.Contains(queriable.GlobalName))
                {
                    continue;
                }

                globalNameMap.Add(queriable.GlobalName);
                queriables.Add((queriable, queriable.GetAliasOrGlobalName(expressionResource)));
            }
            queriables.Sort((item1, item2) => string.Compare(item1.Item2, item2.Item2));

            foreach (DataItemResource variable in expressionResource.Variables)
            {
                if (globalNameMap.Contains(variable.GlobalName))
                {
                    continue;
                }

                globalNameMap.Add(variable.GlobalName);
                variables.Add((variable, variable.GetAliasOrGlobalName(expressionResource)));
            }
            variables.Sort((item1, item2) =>
            {
                // 所有环境类数据资源项都放在后面
                if (item1.Item1.ContainsSpec<DataItemResourceEnvironmental>())
                {
                    return 1;
                }
                else if (item2.Item1.ContainsSpec<DataItemResourceEnvironmental>())
                {
                    return -1;
                }
                return string.Compare(item1.Item2, item2.Item2);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<(DataItemResource, string)> GetQueriables()
        {
            return queriables.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<(DataItemResource, string)> GetVariables()
        {
            return variables.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public static List<(IParameter, string)> GetParameters(ExpressionResource expressionResource)
        {
            List<(IParameter, string)> parameters = new();

            foreach (IParameter parameter in expressionResource.Parameters)
            {
                parameters.Add((parameter, parameter.Name));
            }

            parameters.Sort((item1, item2) =>
            {
                return string.Compare(item1.Item2, item2.Item2);
            });
            return parameters;
        }
    }
}
