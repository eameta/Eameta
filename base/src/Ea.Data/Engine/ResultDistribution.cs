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
using System.Data;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 查询结果分配器
    /// </summary>
    internal sealed class ResultDistribution
    {
        private readonly List<ResultItemDistribution> items = new List<ResultItemDistribution>();
        private bool hasJoin;

        /// <summary>
        /// 是否有关联项
        /// </summary>
        public bool HasJoin
        {
            get => hasJoin;
        }

        /// <summary>
        /// 获取强类型表定义
        /// </summary>
        /// <returns></returns>
        internal SimpleTableDefine CreateTypedTableDefine()
        {
            SimpleTableDefine define = new SimpleTableDefine();
            foreach (ResultItemDistribution wrapper in items)
            {
                define.Add(wrapper.GetTypedField());
            }
            return define;
        }

        /// <summary>
        /// 加入一个表达式
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="alias"></param>
        /// <param name="dataType"></param>
        /// <param name="sqlOptions"></param>
        internal void Add(Expression expression, IDaoFactory factory, ICriteria criteria, string alias, DataType dataType, SqlOptions sqlOptions)
        {
            if (expression is VariableExpression variableExpression)
            {
                Add(new ResultEntityFieldDistribution(variableExpression, factory, criteria, alias));
                if (!string.IsNullOrEmpty(variableExpression.VariableName.JoinPrefix))
                {
                    hasJoin = true;
                }
            }
            else
            {
                Add(new ResultExpressionDistribution(expression, factory, criteria, alias, dataType, sqlOptions));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        internal void Add(ResultItemDistribution item)
        {
            item.Index = items.Count;
            items.Add(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="reader"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public Edata Hydrate(DaoImpl dao, IDataReader reader, string entityName)
        {
            Entity entity = dao.EntityConfigurator.Get(entityName);
            EdataInternal edataInternal = new EdataInternal(entity, DataStatus.Existing);
            Edata data = new Edata(entity, edataInternal);
            edataInternal.SkipUpdatingCheck = true;
            foreach (ResultItemDistribution wrapper in items)
            {
                try
                {
                    wrapper.Fill(dao, data, reader);
                }
                catch (Exception ex)
                {
                    throw new QueryException(Formatter.String("装填字段【{0}】时发生错误。", wrapper.GetBrief()), ex);
                }
            }
            edataInternal.SkipUpdatingCheck = false;
            return data;
        }

        /// <summary>
        /// 装填数据
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="table"></param>
        /// <param name="reader"></param>
        public void Fill(IDao dao, SimpleTable table, IDataReader reader)
        {
            SimpleTableRow row = table.CreateRow();
            foreach (ResultItemDistribution wrapper in items)
            {
                wrapper.Fill(dao, row, reader);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="sqlOptions"></param>
        /// <returns></returns>
        public SqlString ToSqlString(IDaoFactory factory, SqlOptions sqlOptions)
        {
            SelectFragment selectFragment = new SelectFragment();
            foreach (ResultItemDistribution item in items)
            {
                item.AddToFragment(selectFragment, sqlOptions);
            }
            return selectFragment.ToSqlStringFragment(factory, sqlOptions);
        }
    }
}