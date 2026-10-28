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

using Ea.Data.Properties;
using Ea.Expressive;
using Ea.Text;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof (EntityField))]
    public sealed class EntityFieldCollection : EntityItemCollection<EntityField>
    {
        private const string SHORT_KEY_PREFIX = "f_";

        private readonly Dictionary<string, EntityField> shortKeys = new Dictionary<string, EntityField>();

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
        /// <param name="shortKey"></param>
        /// <returns></returns>
        public EntityField GetByShortKey(string shortKey)
        {
            ArgumentNullException.ThrowIfNull(shortKey);
            try
            {
                return shortKeys[shortKey];
            }
            catch (KeyNotFoundException ex)
            {
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_EntityItemCollection_KeyNotFound, Owner.Name, GetType().Name, shortKey), ex);
            }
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
            if (string.IsNullOrEmpty(item.ShortKey))
            {
                const int Max = 100;
                int counter = 0;
                do
                {
                    if (++counter > Max)
                    {
                        throw new CodeException($"{counter}次生成重复的随机短键。");
                    }
                    item.ShortKey = ShortKeyGenerator.Generate(SHORT_KEY_PREFIX);
                } while (shortKeys.ContainsKey(item.ShortKey));
                shortKeys.Add(item.ShortKey, item);
            }
            item.Index = Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnRemoved(EntityField item)
        {
            shortKeys.Remove(item.ShortKey);

            // 重算索引数
            int index = 0;
            foreach(EntityField field in this)
            {
                field.Index = index++;
            }
        }
    }
}