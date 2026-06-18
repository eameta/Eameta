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

using Ea.Data.Driver;
using Ea.Data.SqlCommand;
using System;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 实体载入器基类
    /// </summary>
    internal abstract class AbstractEntityLoader : Loader
    {
        private readonly AbstractDriver driver;
        private readonly EntityPersister persister;
        private string primaryTableAlias;

        /// <summary>
        /// 创建 <see cref="AbstractEntityLoader"/> 对象的新实例。
        /// </summary>
        /// <param name="factory">数据访问工厂</param>
        /// <param name="persister">数据持久化器</param>
        protected AbstractEntityLoader(IDaoFactory factory, EntityPersister persister)
        {
#if DEBUG
            Debug.AssertIsNotNull(factory);
            Debug.AssertIsNotNull(persister);
#endif

            driver = factory.Driver;
            this.persister = persister;
        }

        /// <summary>
        /// 
        /// </summary>
        protected AbstractDriver Driver
        {
            get { return driver; }
        }

        /// <summary>
        /// 生成查询用 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="selectClause"></param>
        /// <param name="condition">条件</param>
        /// <param name="joinFragment">关联片断</param>
        /// <param name="groupClause">分组</param>
        /// <param name="orderBy">排序规则</param>
        /// <param name="distinct">是否清除重复项</param>
        /// <param name="sqlOptions"></param>
        /// <param name="withoutFrom"></param>
        /// <param name="viewCriteriaCreated"></param>
        protected void RenderStatement(DaoImpl daoImpl, SqlString selectClause, SqlString condition, JoinFragment joinFragment, SqlString groupClause, SqlString orderBy, bool distinct, SqlOptions sqlOptions, bool withoutFrom, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            SqlString = CreateSqlString(daoImpl, selectClause, null, condition, joinFragment, groupClause, orderBy, null, distinct, sqlOptions, withoutFrom, viewCriteriaCreated);
        }

        /// <summary>
        /// 生成查询用 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="selectClause"></param>
        /// <param name="afterFrom"></param>
        /// <param name="condition">条件</param>
        /// <param name="joinFragment">关联片断</param>
        /// <param name="groupClause">分组</param>
        /// <param name="orderBy">排序规则</param>
        /// <param name="forClause"></param>
        /// <param name="distinct">是否清除重复项</param>
        /// <param name="sqlOptions"></param>
        /// <param name="withoutFrom"></param>
        /// <param name="viewCriteriaCreated"></param>
        protected void RenderStatement(DaoImpl daoImpl, SqlString selectClause, SqlString afterFrom, SqlString condition, JoinFragment joinFragment, SqlString groupClause, SqlString orderBy, SqlString forClause, bool distinct, SqlOptions sqlOptions, bool withoutFrom, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            SqlString = CreateSqlString(daoImpl, selectClause, afterFrom, condition, joinFragment, groupClause, orderBy, forClause, distinct, sqlOptions, withoutFrom, viewCriteriaCreated);
        }

        /// <summary>
        /// 创建当前查询的 <see cref="SqlString"/>
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="selectClause"></param>
        /// <param name="afterFrom"></param>
        /// <param name="condition"></param>
        /// <param name="joinFragment"></param>
        /// <param name="groupClause"></param>
        /// <param name="orderBy"></param>
        /// <param name="forClause"></param>
        /// <param name="distinct"></param>
        /// <param name="sqlOptions"></param>
        /// <param name="withoutFrom"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <returns></returns>
        private SqlString CreateSqlString(DaoImpl daoImpl, SqlString selectClause, SqlString afterFrom, SqlString condition, JoinFragment joinFragment, SqlString groupClause, SqlString orderBy, SqlString forClause, bool distinct, SqlOptions sqlOptions, bool withoutFrom, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            SqlStringOfSelectBuilder select = new SqlStringOfSelectBuilder();

            if (!withoutFrom)
            {
                if (selectClause != null)
                {
                    select.SetSelectClause(selectClause);
                }

                select.Distinct = distinct;
                SetFromClause(daoImpl, select, sqlOptions, viewCriteriaCreated);
                select.SetAfterFromClause(afterFrom);
            }

            if (joinFragment != null)
            {
                select.SetOuterJoins(joinFragment.ToFromFragmentString);
            }
            if (condition != null && !condition.IsEmpty)
            {
                select.SetWhereClause(condition);
            }

            if (groupClause != null && !groupClause.IsEmpty)
            {
                select.SetGroupClause(groupClause);
            }

            select.SetOrderByClause(orderBy);
            select.SetForClause(forClause);

            return select.ToSqlString(selectClause != null, withoutFrom);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlBuilder"></param>
        /// <param name="daoImpl"></param>
        /// <param name="sqlOptions"></param>
        /// <param name="viewCriteriaCreated"></param>
        protected virtual void SetFromClause(DaoImpl daoImpl, SqlStringOfSelectBuilder sqlBuilder, SqlOptions sqlOptions, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            sqlBuilder.SetFromClause(persister.FromTableFragment(daoImpl, sqlOptions.DisableTableAlias ? null : PrimaryTableAlias, viewCriteriaCreated));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="selectClause"></param>
        /// <param name="condition"></param>
        /// <param name="joinFragment"></param>
        /// <param name="groupClause"></param>
        /// <param name="orderBy"></param>
        /// <param name="distinct"></param>
        /// <param name="sqlOptions"></param>
        /// <param name="viewCriteriaCreated"></param>
        protected void RenderCountStatement(DaoImpl daoImpl, SqlString selectClause, SqlString condition, JoinFragment joinFragment, SqlString groupClause, SqlString orderBy, bool distinct, SqlOptions sqlOptions, Action<IDao, ICriteria> viewCriteriaCreated)
        {
            SqlStringOfSelectBuilder select = new SqlStringOfSelectBuilder();

            SqlStringBuilder fromClause = new SqlStringBuilder();
            fromClause.Add(SqlString.OpenParen);
            fromClause.Add(CreateSqlString(daoImpl, selectClause, null, condition, joinFragment, groupClause, orderBy, null, distinct, sqlOptions, false, viewCriteriaCreated));
            fromClause.Add(SqlString.ClosedParen);
            fromClause.Add("AS T1");
            select.SetFromClause(fromClause.ToSqlString());

            select.SetSelectClause("COUNT(1)");

            SqlString = select.ToSqlString();
        }

        /// <summary>
        /// 持久化器 
        /// </summary>
        protected override sealed EntityPersister Persister
        {
            get { return persister; }
        }

        /// <summary>
        /// 表别名
        /// </summary>
        protected virtual string PrimaryTableAlias
        {
            get { return primaryTableAlias ?? (primaryTableAlias = "T0"); }
        }
    }
}