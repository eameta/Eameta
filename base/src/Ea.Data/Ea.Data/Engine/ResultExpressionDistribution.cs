using System.Data;
using Ea.Data.Primitive;
using Ea.Data.Expressive;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 任意表达式结果分配
    /// </summary>
    internal sealed class ResultExpressionDistribution : ResultItemDistribution
    {
        private readonly DataType dataType;
        private readonly SqlString sqlString;

        /// <summary>
        /// 任意表达式结果分配
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="columnAlias"></param>
        /// <param name="dataType"></param>
        /// <param name="sqlOptions"></param>
        public ResultExpressionDistribution( Expression expression, IDaoFactory factory, ICriteria criteria, string columnAlias, DataType dataType, SqlOptions sqlOptions )
            : base( columnAlias )
        {
            this.dataType = dataType ?? ExpressionSqlAdapterManager.GetDataType( factory, criteria, expression );
            sqlString = ExpressionSqlAdapterManager.ToSqlString( factory, criteria, sqlOptions, expression );
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public override DataType DataType
        {
            get { return dataType; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="selectFragment"></param>
        /// <param name="sqlOptions"></param>
        public override void AddToFragment( SelectFragment selectFragment, SqlOptions sqlOptions )
        {
            selectFragment.AddExpression( sqlString, GetFieldAlias() );
        }

        /// <summary>
        /// 装填数据
        /// </summary>
        /// <param name="daoImpl"></param>
        /// <param name="data"></param>
        /// <param name="reader"></param>
        public override void Fill( DaoImpl daoImpl, Edata data, IDataReader reader )
        {
            data.Items[GetFieldAlias()] = daoImpl.Driver.DataTypes.NullSafeGet(DataType, reader, Index);
        }
    }
}