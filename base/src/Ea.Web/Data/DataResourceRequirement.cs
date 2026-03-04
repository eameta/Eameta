using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Web.Data
{
    /// <summary>
    /// 数据资源要求
    /// </summary>
    public sealed class DataResourceRequirement
    {
        private readonly Dictionary<string, DataItemResourceRequirement> items = new Dictionary<string, DataItemResourceRequirement>();

        /// <summary>
        /// 加入数据项约束要求
        /// </summary>
        /// <param name="multi"></param>
        /// <param name="type">数据类型</param>
        /// <param name="name">命名数据的数据名，空引用表示不限制</param>
        /// <param name="itemKey">数据项键值，空引用表示不限制</param>
        public void Add(bool multi, Type type, string name, string itemKey)
        {
            ArgumentValidation.CheckNull("type", type);
            DataItemResourceRequirement item = new DataItemResourceRequirement(multi, type, name, itemKey);
            items.Add(item.Key, item);
        }

        /// <summary>
        /// 当前要求是否与目标数据资源一致
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool IsMatch(DataResource target)
        {
            ArgumentValidation.CheckNull("target", target);
            foreach(DataItemResourceRequirement item in items.Values)
            {
                if (!IsMatch(item, target))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        private static bool IsMatch(DataItemResourceRequirement item, DataResource target)
        {
            // 指定匹配模式
            if (item.ItemKey != null)
            {
                if (item.Multi)
                {
                    if (target.MultiItems.Contains(item.Type, item.ItemKey))
                    {
                        return true;
                    }
                }
                else
                {
                    if (target.Items.Contains(item.Type, item.ItemKey))
                    {
                        return true;
                    }
                }
                return false;
            }

            // 任意匹配模式
            ItemRequirementMatcher itemRequirementMatcher = new ItemRequirementMatcher(item);
            if (item.Multi)
            {
                if (target.MultiItems.Contains(item.Type, itemRequirementMatcher.IsMatch))
                {
                    return true;
                }
            }
            else
            {
                if (target.Items.Contains(item.Type, itemRequirementMatcher.IsMatch))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ItemRequirementMatcher
        {
            private readonly DataItemResourceRequirement itemRequirement;

            public ItemRequirementMatcher(DataItemResourceRequirement itemRequirement)
            {
                this.itemRequirement = itemRequirement;
            }

            public bool IsMatch(DataItemResource itemTarget)
            {
                return itemRequirement.Name == null || itemRequirement.Name == itemTarget.ItemKey;
            }
        }
    }
}
