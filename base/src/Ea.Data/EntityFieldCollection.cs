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

using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (EntityField))]
    public sealed class EntityFieldCollection : EntityItemCollection<EntityField>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal EntityFieldCollection(Entity owner) : base(owner, false)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal bool CheckAggregation()
        {
            foreach (EntityField field in this)
            {
                if (field.HasAggregation)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnBeforeAdding(EntityField item)
        {
            item.Index = Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnRemoved(EntityField item)
        {
            // 重算索引数
            int index = 0;
            foreach(EntityField field in this)
            {
                field.Index = index++;
            }
        }
    }
}