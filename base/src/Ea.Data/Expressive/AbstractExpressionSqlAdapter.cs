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
using System.Data.Common;
using System.Reflection.Metadata;
using Ea.Data.Properties;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractExpressionSqlAdapter : IExpressionSqlAdapter
    {
        /// <summary>
        /// 获取基础数据类型
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        DataType IExpressionSqlAdapter.GetDataType(IDaoFactory factory, ICriteria criteria, Expression expression)
        {
            try
            {
                return GetDataType(factory, criteria, expression);
            }
            catch(Exception ex)
            {
                throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Data_Expressive_AbstractExpressionSqlAdapter_GetDataType_Error, expression), ex);
            }
        }

        /// <summary>
        /// 获取基础数据类型
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected abstract DataType GetDataType(IDaoFactory factory, ICriteria criteria, Expression expression);

        /// <summary>
        /// 生成SQL语句
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        SqlString IExpressionSqlAdapter.ToSqlString(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression)
        {
            try
            {
                return ToSqlString(factory, criteria, options, expression);
            }
            catch (Exception ex)
            {
                throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Data_Expressive_AbstractExpressionSqlAdapter_ToSqlString_Error, expression), ex);
            }
        }

        /// <summary>
        /// 生成SQL语句
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected abstract SqlString ToSqlString(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression);

        /// <summary>
        /// 获取强类型的值（即Sql查询参数）
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        ICollection<TypedValue> IExpressionSqlAdapter.GetTypedValues(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression)
        {
            try
            {
                return GetTypedValues(factory, criteria, options, expression);
            }
            catch (Exception ex)
            {
                throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Data_Expressive_AbstractExpressionSqlAdapter_GetTypedValues_Error, expression), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected virtual ICollection<TypedValue> GetTypedValues(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression)
        {
            return DataExpression.EmptyTypedValues;
        }
    }
}