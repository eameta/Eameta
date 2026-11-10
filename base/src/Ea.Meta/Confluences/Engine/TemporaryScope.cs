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
using System.Reflection;
using Ea.Data;
using Ea.Data.Schema;

namespace Ea.Confluences.Engine
{
    /// <summary>
    /// 临时表作用域：在事务内创建一张临时表，结束时确保释放。
    /// 必须与 runningContext.BeginTransaction(...) 配合，且事务晚于本对象结束：
    /// PostgreSQL 的 ON COMMIT DROP 依赖事务边界，MsSql 的临时表靠这里显式 DROP。
    /// </summary>
    public sealed class TemporaryScope : IDisposable
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IDao dao;
        private readonly SchemaTable table;
        private readonly bool created;

        private TemporaryScope(IDao dao, SchemaTable table, bool created)
        {
            this.dao = dao;
            this.table = table;
            this.created = created;
        }

        /// <summary>
        /// 临时表的表名（可作为 dao.Insert / criteria.SetTemporaryTable 的目标）
        /// </summary>
        public string TableName
        {
            get { return this.table.Name; }
        }

        /// <summary>
        /// 以指定实体为模板创建一张临时表（不复制数据）。
        /// 表名带唯一后缀：DaoImpl 的临时表注册表只增不减，重名会拿到"已注册"的旧表。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static TemporaryScope Create(IRunningContext runningContext, string entityName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (string.IsNullOrEmpty(entityName))
            {
                throw new ConfluenceException("创建临时表时未指定实体名。");
            }

            if (!runningContext.IsInTransaction)
            {
                // PostgreSQL 在自动提交（语句级事务）下会"建完立即删"，后续写入报表不存在
                throw new ConfluenceException(
                    "临时表必须在事务内创建：请先通过 runningContext.BeginTransaction(...) 开启事务。");
            }

            IDao dao = runningContext.Actuator<IDao>();
            Entity entity = runningContext.Service<IEntityService>().Get(entityName);

            // 表名必须全小写：PostgreSQL 建表时标识符被引号包裹（保留大小写），
            // 而查询侧的表名未加引号会被折叠为小写；含大写字符时两者对不上。
            SchemaTable table = new SchemaTable("_t_" + Comb.NewComb(Guid.NewGuid()).ToString());
            table.KeyColumnName = entity.HasIdField ? entity.IdFieldName : null;

            foreach (EntityField field in entity.Fields)
            {
                table.Columns.Add(new SchemaColumn(dao.Driver, field));
            }

            table.IsTemporary = true;

            bool created = dao.RegisterTemporary(table);
            return new TemporaryScope(dao, table, created);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            if (!this.created)
            {
                return;
            }

            try
            {
                // 必须用 GetTableNameSql 拿物理名：MsSql 下临时表带 ## 前缀
                this.dao.ExecuteSql("DROP TABLE " + this.dao.Driver.GetTableNameSql(this.table));
            }
            catch (Exception ex)
            {
                Logger.Info("清理临时表失败：" + this.table.Name, ex);
            }
        }
    }
}
