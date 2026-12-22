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
using Ea.Data.Computing;

namespace Ea.Data.Checking
{
    /// <summary>
    /// 数据检查要求服务
    /// </summary>
    [Service(typeof(IDataCheckRequirementService),
        typeof(IBentityComputingService))]
    internal sealed class DataCheckRequirementService : AbstractService, IDataCheckRequirementService
    {
        private static readonly ICollection<string> emptyFieldNames = new List<string>().AsReadOnly();

        private Dictionary<string, ICollection<string>> checkVersionFieldNamesMap;
        private HashSet<string> deleteRowsCheckEntityNames;

        /// <summary>
        /// 获取指定实体在修改时需要做旧值检查的字段名集合
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns>无要求时返回空集合</returns>
        public ICollection<string> GetCheckVersionFieldNames(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);

            ICollection<string> fieldNames;
            if (checkVersionFieldNamesMap != null && checkVersionFieldNamesMap.TryGetValue(entityName, out fieldNames))
            {
                return fieldNames;
            }
            return emptyFieldNames;
        }

        /// <summary>
        /// 判断指定实体在删除时是否要求检查影响记录数
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool IsDeleteRowsCheckRequired(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);

            return deleteRowsCheckEntityNames != null && deleteRowsCheckEntityNames.Contains(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            List<DataCheckRequirement> requirements = new List<DataCheckRequirement>();
            foreach (IDataCheckRequirementProvider provider in runningContext.Kernel.Extension.CreateInstances<IDataCheckRequirementProvider>())
            {
                IEnumerable<DataCheckRequirement> items = provider.GetAll(runningContext);
                if (items != null)
                {
                    requirements.AddRange(items);
                }
            }
            InitializeRequirements(requirements);
        }

        /// <summary>
        /// 合并检查要求（同实体的检查字段取并集，删除检查标记取或）
        /// </summary>
        /// <param name="requirements"></param>
        internal void InitializeRequirements(IEnumerable<DataCheckRequirement> requirements)
        {
            Dictionary<string, List<string>> mergedFieldNamesMap = new Dictionary<string, List<string>>();
            HashSet<string> mergedDeleteRowsCheckEntityNames = new HashSet<string>();

            if (requirements != null)
            {
                foreach (DataCheckRequirement requirement in requirements)
                {
                    if (requirement == null || String.IsNullOrEmpty(requirement.EntityName))
                    {
                        continue;
                    }

                    if (requirement.CheckDeleteRows)
                    {
                        mergedDeleteRowsCheckEntityNames.Add(requirement.EntityName);
                    }

                    if (requirement.CheckVersionFieldNames == null || requirement.CheckVersionFieldNames.Count == 0)
                    {
                        continue;
                    }

                    List<string> fieldNames;
                    if (!mergedFieldNamesMap.TryGetValue(requirement.EntityName, out fieldNames))
                    {
                        fieldNames = new List<string>();
                        mergedFieldNamesMap.Add(requirement.EntityName, fieldNames);
                    }
                    foreach (string fieldName in requirement.CheckVersionFieldNames)
                    {
                        if (!String.IsNullOrEmpty(fieldName) && !fieldNames.Contains(fieldName))
                        {
                            fieldNames.Add(fieldName);
                        }
                    }
                }
            }

            Dictionary<string, ICollection<string>> resultMap = new Dictionary<string, ICollection<string>>();
            foreach (KeyValuePair<string, List<string>> pair in mergedFieldNamesMap)
            {
                resultMap.Add(pair.Key, pair.Value.AsReadOnly());
            }
            checkVersionFieldNamesMap = resultMap;
            deleteRowsCheckEntityNames = mergedDeleteRowsCheckEntityNames;
        }
    }
}
