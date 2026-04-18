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
using System.Collections;
using System.Collections.Generic;
using Ea.Data.Driver;
using Ea.Data.Expressive;
using Ea.Data.Properties;
using Ea.Expressive;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 查询选择列表
    /// </summary>
    [Serializable]
    internal sealed class SelectList : IEnumerable<ExpressionEntry>
    {
        private static readonly string[] DEFAULT_ALIAS_LIST;

        #region 静态初始化

        /// <summary>
        /// 静态初始化
        /// </summary>
        static SelectList()
        {
            DEFAULT_ALIAS_LIST = new string[500];
            for (int i = 0; i < DEFAULT_ALIAS_LIST.Length; i++)
            {
                DEFAULT_ALIAS_LIST[i] = String.Format("c{0}", i);
            }
        }

        #endregion

        private readonly CriteriaImpl criteria;
        private readonly List<ExpressionEntry> list = new List<ExpressionEntry>();
        private readonly Dictionary<string, ExpressionEntry> dictionary = new Dictionary<string, ExpressionEntry>();

        /// <summary>
        /// 查询选择列表
        /// </summary>
        /// <param name="criteria"></param>
        internal SelectList(CriteriaImpl criteria)
        {
#if DEBUG
            Debug.AssertIsNotNull(criteria);
#endif
            this.criteria = criteria;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_base"></param>
        /// <param name="expression"></param>
        /// <param name="alias"></param>
        /// <param name="dataType"></param>
        internal void Add(ICriteria _base, Expression expression, string alias, DataType dataType)
        {
#if DEBUG
            Debug.AssertIsNotNull(_base);
            Debug.AssertIsNotNull(expression);
#endif

            if (alias == null)
            {
                alias = DEFAULT_ALIAS_LIST[list.Count];
            }

            if (dataType == null)
            {
                dataType = ExpressionSqlAdapterManager.GetDataType((((DaoImpl) criteria.Dao).Factory), criteria, expression);
            }

            InnerAdd(new ExpressionEntry(_base, expression, alias, dataType));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entry"></param>
        private void InnerAdd(ExpressionEntry entry)
        {
            dictionary.Add(entry.Alias, entry);
            list.Add(entry);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ExpressionEntry this[int index]
        {
            get
            {
                EnsureInitialized();
                return list[index];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="alias"></param>
        /// <returns></returns>
        public ExpressionEntry this[string alias]
        {
            get
            {
                EnsureInitialized();
                try
                {
                    return dictionary[alias];
                }
                catch (ArgumentException ex)
                {
                    throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Engine_SelectList_NotFoundByAlias, alias), ex);
                }
            }
        }

        /// <summary>
        /// 选择列表是否为空
        /// </summary>
        public bool IsEmpty
        {
            get { return list.Count == 0; }
        }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            list.Clear();
            dictionary.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="selectList"></param>
        internal void Add(SelectList selectList)
        {
#if DEBUG
            Debug.AssertIsNotNull(selectList);
#endif

            if (selectList.IsEmpty)
            {
                return;
            }

            foreach (ExpressionEntry entry in selectList)
            {
                InnerAdd(entry);
            }
        }

        /// <summary>
        /// 确保已初始化完成（没有设定任何选择项时，应将当前主查询的所有字段按规则加为选项）
        /// </summary>
        internal void EnsureInitialized()
        {
            if (list.Count > 0)
            {
                return;
            }

            bool excludeLob = !criteria.IsIncludeLob;
            foreach (EntityField field in criteria.Dao.EntityConfigurator.Get(criteria.EntityName).Fields)
            {
                if (excludeLob && field.IsLob)
                {
                    continue;
                }
                InnerAdd(new ExpressionEntry(criteria, field.ToExpression(), DEFAULT_ALIAS_LIST[list.Count], field.DataType));
            }
        }

        /// <summary>
        /// 化简估值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        internal void ReduceEvaluate(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            foreach (ExpressionEntry entry in list)
            {
                entry.ReduceEvaluate(runningContext, expressionContext);
            }
        }

        #region IEnumerable<ExpressionEntry> 成员

        IEnumerator<ExpressionEntry> IEnumerable<ExpressionEntry>.GetEnumerator()
        {
            EnsureInitialized();
            return list.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            EnsureInitialized();
            return list.GetEnumerator();
        }

        #endregion
    }
}