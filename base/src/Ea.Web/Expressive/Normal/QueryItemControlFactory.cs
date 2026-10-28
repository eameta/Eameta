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

using Ea.Data;
using Ea.Data.Expressive.Normal;
using Ea.Extensive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 查询控件工厂
    /// </summary>
    public sealed class QueryItemControlFactory
    {
        private readonly Dictionary<Type, Type> bfieldTypeMap = new Dictionary<Type, Type>();
        private readonly Dictionary<Type, Type> queryItemTypeMap = new Dictionary<Type, Type>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private QueryItemControlFactory(Kernel kernel)
        {
            //
            foreach(Type controlType in kernel.Extension.SimpleClass(AddinTypes.Web, typeof(QueryItemControl)).Types)
            {
                foreach (ProductAttribute attr in Util.GetAttributes<ProductAttribute>(controlType, false))
                {
                    if (typeof(QueryItemBfieldControl).IsAssignableFrom(controlType))
                    {
                        // 字段查询项
                        bfieldTypeMap.Add((Type)attr.Key, controlType);
                    }
                    else
                    {
                        // 特殊查询项
                        queryItemTypeMap.Add((Type)attr.Key, controlType);
                    }
                }
            }
        }

        /// <summary>
        /// 尝试创建查询项对应的控件
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="queryItem"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        public bool TryCreate(Kernel kernel, QueryItem queryItem, out QueryItemControl control)
        {
            if (queryItem is QueryItemBfield queryItemBfield)
            {
                // 字段型
                Type controlType;
                if (TryFind(queryItemBfield.Bfield, out controlType))
                {
                    control = kernel.CreateInstance<QueryItemControl>(controlType);
                    control.QueryItemId = queryItem.Id;
                    return true;
                }
            }
            else
            {
                // 特殊型
                Type controlType;
                if (queryItemTypeMap.TryGetValue(queryItem.GetType(), out controlType))
                {
                    control = kernel.CreateInstance<QueryItemControl>(controlType);
                    control.QueryItemId = queryItem.Id;
                    return true;
                }
            }

            control = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="controlType"></param>
        /// <returns></returns>
        private bool TryFind(Bfield bfield, out Type controlType)
        {
            Type bfieldType = bfield.GetType();
            do
            {
                if (bfieldTypeMap.TryGetValue(bfieldType, out controlType))
                {
                    return true;
                }
                bfieldType = bfieldType.BaseType;
            } while (bfieldType != typeof(Bfield) && bfieldType != typeof(object));

            return false;
        }

        /// <summary>
        /// 获取查询项对应的控件类型
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="queryItem"></param>
        /// <returns></returns>
        public ICollection<Type> FindTypes(Kernel kernel, QueryItem queryItem)
        {
            HashSet<Type> results = new();

            Type type = queryItem.GetType();
            do
            {
                Type controlType;
                if (queryItemTypeMap.TryGetValue(queryItem.GetType(), out controlType))
                {
                    results.Add(controlType);
                }

                if (type == typeof(QueryItem))
                {
                    break;
                }
                type = type.BaseType;
            } while (type == typeof(object));

            if (queryItem is QueryItemBfield queryItemBfield)
            {
                // 字段型
                Type bfieldType = queryItemBfield.Bfield.GetType();
                do
                {
                    if (bfieldType == null)
                    {
                        break;
                    }

                    if (bfieldTypeMap.TryGetValue(bfieldType, out Type controlType))
                    {
                        results.Add(controlType);
                    }
                    bfieldType = bfieldType.BaseType;
                } while (bfieldType != typeof(Bfield) && bfieldType != typeof(object));
            }

            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static QueryItemControlFactory GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<QueryItemControlFactory>(() => new QueryItemControlFactory(kernel));
        }
    }
}
