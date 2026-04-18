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
using System.Data;
using System.Diagnostics;
using Ea.Data.SqlCommand;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 结果项分配基类
    /// </summary>
    internal abstract class ResultItemDistribution
    {
        private int index;
        private readonly string columnAlias;

        /// <summary>
        /// 结果项分配基类
        /// </summary>
        /// <param name="columnAlias"></param>
        protected ResultItemDistribution(string columnAlias)
        {
            Debug.Assert(columnAlias != null);
            this.columnAlias = columnAlias;
        }

        /// <summary>
        /// 字段索引数，即在查询中当前分配项所处的位置。
        /// 如：Select {0}, {1}, ..., {n} FROM ...
        /// </summary>
        public int Index
        {
            get { return index; }
            set { index = value; }
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public abstract DataType DataType { get; }

        /// <summary>
        /// 获取自动列别名
        /// </summary>
        /// <returns></returns>
        protected virtual string GetFieldAlias()
        {
            return columnAlias;
        }

        /// <summary>
        /// 获取强类型表的字段名
        /// </summary>
        /// <returns></returns>
        protected virtual string GetTypedFieldName()
        {
            return GetFieldAlias();
        }

        /// <summary>
        /// 获取强类型字段定义
        /// </summary>
        /// <returns></returns>
        public SimpleTableField GetTypedField()
        {
            return new SimpleTableField(GetTypedFieldName(), DataType.NetType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="selectFragment"></param>
        /// <param name="sqlOptions"></param>
        public abstract void AddToFragment(SelectFragment selectFragment, SqlOptions sqlOptions);

        /// <summary>
        /// 装填数据
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="row"></param>
        /// <param name="reader"></param>
        public void Fill(IDao dao, SimpleTableRow row, IDataReader reader)
        {
            row[Index] = dao.Driver.DataTypes.NullSafeGet(DataType, reader, Index);
        }

        /// <summary>
        /// 装填数据
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="data"></param>
        /// <param name="reader"></param>
        public abstract void Fill(DaoImpl daoImpl, Edata data, IDataReader reader);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal string GetBrief()
        {
            return String.Format("第{0}位别名为{1}", index, columnAlias);
        }
    }
}