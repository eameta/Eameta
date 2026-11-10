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
using Ea.Expressive;
using System;
using System.Collections.Generic;

namespace Ea.Text
{
    /// <summary>
    /// 面向 Edata 的重复项绑定器（为 foreach 片段中的 Edata 项构建带实体规格的表达式上下文）
    /// </summary>
    /// <remarks>
    /// 由 <c>kernel.Extension.SimpleClass(typeof(IDynamicTextRepeatItemBinder))</c> 发现。
    /// 项内可用 <c>${项名:字段名}</c> 或 <c>@项名</c> 访问当前行。
    /// </remarks>
    public sealed class EdataDynamicTextRepeatItemBinder : IDynamicTextRepeatItemBinder
    {
        private readonly Dictionary<string, Entity> tables = new Dictionary<string, Entity>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 创建 Edata 重复项的表达式上下文
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parent">外层表达式上下文</param>
        /// <param name="itemName">重复项变量名</param>
        /// <param name="tableName">foreach 标签中指定的表名（可能为空）</param>
        /// <param name="item">当前重复项</param>
        /// <returns>非 Edata 项返回空引用（交由默认绑定处理）</returns>
        public ExpressionContext CreateItemContext(IRunningContext runningContext, ExpressionContext parent, string itemName, string tableName, object item)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(parent), parent);
            ArgumentValidation.CheckEmpty(nameof(itemName), itemName);

            if (!(item is Edata edata))
            {
                return null;
            }

            Entity entity = TryGetEntity(edata);
            if (!string.IsNullOrEmpty(tableName))
            {
                if (entity != null)
                {
                    if (!IsSameTable(entity, tableName))
                    {
                        throw new FormatStringException($"foreach 重复项所属表为 \"{entity.Name}\"，与 table=\"{tableName}\" 不一致。");
                    }
                }
                else
                {
                    Entity table = GetTable(runningContext, tableName);
                    if (!IsSameTable(table, edata.EntityName))
                    {
                        throw new FormatStringException($"foreach 重复项的实体名为 \"{edata.EntityName}\"，与 table=\"{tableName}\" 不一致。");
                    }

                    edata.Initialize(runningContext);
                    entity = edata.Entity;
                }
            }
            else if (entity == null)
            {
                throw new FormatStringException($"foreach 重复项为 Edata（实体 \"{edata.EntityName}\"）但缺少实体信息，请指定 table=表名。");
            }

            ExpressionResource expressionResource = new ExpressionResource(parent.Resource);
            DataItemResource dataItemResource = DataItemResource.Create<Edata>(false, Comb.Empty, itemName, itemName).AddSpecs(entity);
            expressionResource.Variables.Add(dataItemResource);

            ExpressionContext context = new ExpressionContext(parent, expressionResource);
            context.VariableSources.Set(itemName, edata);
            context.Parameters.Set(itemName, edata);
            return context;
        }

        /// <summary>
        /// 尝试获取 Edata 的实体（反序列化的 Edata 可能尚未初始化）
        /// </summary>
        /// <param name="edata"></param>
        /// <returns></returns>
        private static Entity TryGetEntity(Edata edata)
        {
            try
            {
                return edata.Entity;
            }
            catch (EntityException)
            {
                return null;
            }
        }

        /// <summary>
        /// 按表名获取实体（同一绑定器实例内缓存）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        private Entity GetTable(IRunningContext runningContext, string tableName)
        {
            if (tables.TryGetValue(tableName, out Entity entity))
            {
                return entity;
            }

            entity = runningContext.Service<IEntityService>().Get(tableName);
            if (entity == null)
            {
                throw new FormatStringException($"找不到名为 \"{tableName}\" 的表。");
            }

            tables.Add(tableName, entity);
            return entity;
        }

        /// <summary>
        /// 实体的名称或短键是否与指定表名一致
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        private static bool IsSameTable(Entity entity, string tableName)
        {
            return string.Equals(entity.Name, tableName, StringComparison.OrdinalIgnoreCase)
                || (!string.IsNullOrEmpty(entity.ShortKey) && string.Equals(entity.ShortKey, tableName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
