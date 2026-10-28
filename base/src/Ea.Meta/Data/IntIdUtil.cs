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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public static class IntIdUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="intId"></param>
        /// <returns></returns>
        public static Edata NullSafeGet(IRunningContext runningContext, string entityName, int intId)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return NullSafeGetInternal(runningContext, entityName, intId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="intId"></param>
        /// <returns></returns>
        internal static Edata NullSafeGetInternal(IRunningContext runningContext, string entityName, int intId)
        {
            Bentity bentity = runningContext.Service<IBentityService>().Get(entityName);
            if (bentity.Type != BentityType.IntId)
            {
                throw new CodeException(String.Format("Bentity \"{0}\" isn't {1} type.", entityName, BentityType.IntId));
            }

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(entityName);

            Edata target = criteria.Add(VariableExpression.Eq(bentity.Entity.IntIdFieldName, intId))
                .UniqueResult();

            return target;
        }

        /// <summary>
        /// 获取整数键值表的全部数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public static List<Edata> GetAll(IRunningContext runningContext, string entityName, Expression condition)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return GetAllInternal(runningContext, entityName, condition, false, 0);
        }

        /// <summary>
        /// 获取整数键值表的全部数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="ignoreGroup">忽略分组</param>
        /// <returns></returns>
        public static List<Edata> GetAll(IRunningContext runningContext, string entityName, bool ignoreGroup)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return GetAllInternal(runningContext, entityName, null, ignoreGroup, 0);
        }

        /// <summary>
        /// 获取整数键值表的全部数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="condition"></param>
        /// <param name="ignoreGroup"></param>
        /// <param name="limit">数量上限，0不限</param>
        /// <returns></returns>
        internal static List<Edata> GetAllInternal(IRunningContext runningContext, string entityName, Expression condition, bool ignoreGroup, int limit)
        {
            Bentity bentity = runningContext.Service<IBentityService>().Get(entityName);
            if (bentity.Type != BentityType.IntId)
            {
                throw new CodeException(String.Format("Bentity \"{0}\" isn't {1} type.", entityName, BentityType.IntId));
            }

            ICriteria criteria = runningContext.Actuator<IDao>()
                .CreateCriteria(entityName)
                .Add(condition, true);

            if (limit > 0 && limit < int.MaxValue)
            {
                criteria.SetMaxResults(limit);
            }

            // 加入默认排序
            bentity.Entity.AddDefaultOrders(criteria);

            List<Edata> list = criteria.List();

            if (ignoreGroup || bentity.GroupBfield == null)
            {
                return list;
            }

            // 用分组字段来筛选掉分组项
            IntCiteBfield groupBfield = bentity.GroupBfield as IntCiteBfield;
            if (groupBfield == null)
            {
                // 文本类分组项
                return list;
            }

            HashSet<int> groupIntIds = new();
            list.ForEach(data => groupIntIds.Add(data.GetInt32(groupBfield.EntityIntCite.LocalIdFieldName)));
            // 去掉分组项数据
            list.RemoveAll(data => groupIntIds.Contains(data.GetInt32(bentity.Entity.IntIdFieldName)));
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static IntIdTokenArray GetIntIdTokenArray(IRunningContext runningContext, string entityName)
        {
            List<IntIdToken> list = new List<IntIdToken>();
            foreach (Edata data in GetAll(runningContext, entityName, null))
            {
                list.Add(new IntIdToken(data.IntId, data.GetToken(runningContext.Kernel)));
            }

            IntIdTokenArray array = new IntIdTokenArray();
            array.Total = array.Count = list.Count;
            array.Items = list.ToArray();

            return array;
        }
    }
}
