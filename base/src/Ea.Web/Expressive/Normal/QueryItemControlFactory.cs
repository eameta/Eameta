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
                ProductAttribute attr = Util.GetSingleAttribute<ProductAttribute>(controlType, false);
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
