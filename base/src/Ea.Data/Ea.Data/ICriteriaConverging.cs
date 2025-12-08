using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 常用聚合查询
    /// </summary>
    public interface ICriteriaConverging
    {
        /// <summary>
        /// 合计
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        object Sum( string fieldName );

        /// <summary>
        /// 合计
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        object Sum( Expression expression );

        /// <summary>
        /// 最小值
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        object Min( string fieldName );

        /// <summary>
        /// 最小值
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        object Min( Expression expression );

        /// <summary>
        /// 最大值
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        object Max( string fieldName );

        /// <summary>
        /// 最大值
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        object Max( Expression expression );

        /// <summary>
        /// 平均值
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        object Average( string fieldName );

        /// <summary>
        /// 平均值
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        object Average( Expression expression );
    }
}
