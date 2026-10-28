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
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// <see cref="Edata"/>比较器，排除长数据字段
    /// </summary>
    public sealed class EdataEqualityComparer : IEqualityComparer<Edata>
    {
        private readonly Entity entity;
        private readonly IList<EntityField> fields;

        /// <summary>
        /// <see cref="Edata"/>比较器，排除长数据字段
        /// </summary>
        /// <param name="entity">实体表</param>
        /// <param name="excludeFields">排除字段</param>
        public EdataEqualityComparer(Entity entity, params string[] excludeFields): this(entity, (IEnumerable<string>)excludeFields)
        {
        }

        /// <summary>
        /// <see cref="Edata"/>比较器，排除长数据字段
        /// </summary>
        /// <param name="entity">实体表</param>
        /// <param name="excludeFields">排除字段</param>
        public EdataEqualityComparer(Entity entity, IEnumerable<string> excludeFields)
        {
            ArgumentValidation.CheckNull(nameof(entity), entity);
            ArgumentValidation.CheckNull(nameof(excludeFields), excludeFields);

            this.entity = entity;
            fields = new List<EntityField>(entity.Fields.Count - excludeFields.Count());
            foreach (EntityField field in entity.Fields)
            {
                if (field.IsLob || excludeFields.Any(excludeField => excludeField == field.Name))
                {
                    continue;
                }
                fields.Add(field);
            }
            fields = ((List<EntityField>)fields).AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<EntityField> Fields
        {
            get => fields;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public bool Equals(Edata x, Edata y)
        {
            if (ReferenceEquals(x, y))
            {
                return true;
            }

            if (x == null || y == null)
            {
                return false;
            }

            if (x.Entity != entity)
            {
                throw new CodeException($"期望的数据为{entity.Name}，但实际数据为{x.EntityName}。");
            }

            if (y.Entity != entity)
            {
                throw new CodeException($"期望的数据为{entity.Name}，但实际数据为{y.EntityName}。");
            }

            // 对比具体的数据项
            return x.Equals(y, fields);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public int GetHashCode([DisallowNull] Edata obj)
        {
            if (obj.Entity != entity)
            {
                throw new CodeException($"期望的数据为{entity.Name}，但实际数据为{obj.EntityName}。");
            }
            return obj.GetHashCode(fields);
        }
    }
}
