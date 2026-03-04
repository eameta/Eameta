using Ea.Data.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// SQL语句生成选项
    /// </summary>
    public sealed class SqlOptions
    {
        private static readonly SqlOptions empty = new SqlOptions( false );

        private readonly bool disableTableAlias;
        private readonly ExpressionSqlUsage expressionSqlUsage;
        private readonly bool isLikePattern;

        /// <summary>
        /// SQL语句生成选项
        /// </summary>
        /// <param name="disableTableAlias"></param>
        public SqlOptions( bool disableTableAlias )
            : this( disableTableAlias, ExpressionSqlUsage.Condition, false )
        {
        }

        /// <summary>
        /// SQL语句生成选项
        /// </summary>
        /// <param name="disableTableAlias"></param>
        /// <param name="expressionSqlUsage"></param>
        public SqlOptions( bool disableTableAlias, ExpressionSqlUsage expressionSqlUsage )
            : this(disableTableAlias, expressionSqlUsage, false)
        {
        }

        /// <summary>
        /// SQL语句生成选项
        /// </summary>
        /// <param name="disableTableAlias"></param>
        /// <param name="expressionSqlUsage"></param>
        /// <param name="isLikePattern"></param>
        private SqlOptions(bool disableTableAlias, ExpressionSqlUsage expressionSqlUsage, bool isLikePattern)
        {
            this.disableTableAlias = disableTableAlias;
            this.expressionSqlUsage = expressionSqlUsage;
            this.isLikePattern = isLikePattern;
        }

        /// <summary>
        /// 禁用表别名
        /// </summary>
        public bool DisableTableAlias
        {
            get { return disableTableAlias; }
        }

        /// <summary>
        /// 是否用于值计算
        /// </summary>
        public bool ForValue
        {
            get { return expressionSqlUsage == ExpressionSqlUsage.Value; }
        }

        /// <summary>
        /// 是否用于条件计算
        /// </summary>
        public bool ForCondition
        {
            get { return expressionSqlUsage == ExpressionSqlUsage.Condition; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsLikePattern
        {
            get { return isLikePattern; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SqlOptions Clone()
        {
            return new SqlOptions( disableTableAlias );
        }

        /// <summary>
        /// 空的SQL语句生成选项
        /// </summary>
        public static SqlOptions Empty
        {
            get { return empty; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SqlOptions AsValue()
        {
            return Change( ExpressionSqlUsage.Value );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SqlOptions AsCondition()
        {
            return Change( ExpressionSqlUsage.Condition );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="usage"></param>
        /// <returns></returns>
        private SqlOptions Change( ExpressionSqlUsage usage )
        {
            if ( usage == expressionSqlUsage )
            {
                return this;
            }
            else
            {
                return new SqlOptions( disableTableAlias, usage );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SqlOptions ToLikePattern()
        {
            return new SqlOptions(disableTableAlias, expressionSqlUsage, true);
        }
    }
}