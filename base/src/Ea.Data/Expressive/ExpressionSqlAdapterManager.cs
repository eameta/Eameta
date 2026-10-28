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
using System.Diagnostics;
using Ea.Data.Primitive;
using Ea.Data.SqlCommand;
using Ea.Expressive;
using Ea.Extensive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ExpressionSqlAdapterManager
    {
        private readonly Dictionary<Type, IExpressionSqlAdapter> dictionary = new Dictionary<Type, IExpressionSqlAdapter>();

        /// <summary>
        /// 
        /// </summary>
        private ExpressionSqlAdapterManager()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="sqlAdapter"></param>
        private void Register( Type type, IExpressionSqlAdapter sqlAdapter )
        {
            dictionary.Add( type, sqlAdapter );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal IExpressionSqlAdapter Get( Type type )
        {
            Debug.Assert( type != null );
            try
            {
                return dictionary[type];
            }
            catch ( KeyNotFoundException ex )
            {
                throw new EaException( String.Format( "Expression \"{0}\" hasn't SQL adapter, Cannot execute the query.", type ), ex );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="adapter"></param>
        /// <returns></returns>
        internal bool TryGet(Type type, out IExpressionSqlAdapter adapter)
        {
            Debug.Assert(type != null);
            return dictionary.TryGetValue(type, out adapter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static ExpressionSqlAdapterManager GetManager( IRunningContext runningContext )
        {
            ArgumentValidation.CheckNull( nameof(runningContext), runningContext );
            return runningContext.Kernel.ObjectPool.GetSingleton<ExpressionSqlAdapterManager>( delegate { return CreateManager( runningContext ); } );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private static ExpressionSqlAdapterManager CreateManager( IRunningContext runningContext )
        {
            ExpressionSqlAdapterManager manager = new ExpressionSqlAdapterManager();
            Expression expression = ExtensionExpression.AttributeSimpleClass( typeof (ExpressionSqlAdapterAttribute), false );
            foreach ( Type type in runningContext.Kernel.Extension.Get( expression ).Types )
            {
                ExpressionSqlAdapterAttribute attribute = Util.GetSingleAttribute<ExpressionSqlAdapterAttribute>( type, false );
                manager.Register( attribute.ExpressionType, runningContext.Kernel.CreateInstance<IExpressionSqlAdapter>( type ) );
            }
            return manager;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        internal static DataType GetDataType( IDaoFactory factory, ICriteria criteria, Expression expression )
        {
            Debug.Assert( factory != null );
            Debug.Assert( criteria != null );
            Debug.Assert( expression != null );

            IRunningContext runningContext = criteria.Dao.RunningContext;
            IExpressionSqlAdapter sqlAdapter = GetManager( runningContext ).Get( expression.GetType() );
            return sqlAdapter.GetDataType( factory, criteria, expression );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        internal static SqlString ToSqlString( IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression )
        {
            Debug.Assert( factory != null );
            Debug.Assert( criteria != null );
            Debug.Assert( expression != null );

            IRunningContext runningContext = criteria.Dao.RunningContext;
            IExpressionSqlAdapter sqlAdapter;
            if (GetManager(runningContext).TryGet(expression.GetType(), out sqlAdapter))
            {
                return sqlAdapter.ToSqlString(factory, criteria, options, expression);
            }

            // 直接估值
            if (expression.IsEvaluable(criteria.ExpressionContext.Resource))
            {
                
                object value = expression.Evaluate(criteria.Dao.RunningContext, criteria.ExpressionContext, typeof(object));
                DataType dataType = DataTypeFactory.Instance.GetByValue(value);
                SqlParameter sqlParameter = SqlParameter.GenerateParameter(null, dataType);
                return new SqlStringBuilder().Add(sqlParameter).ToSqlString();
            }

            throw new EaException(String.Format("Expression \"{0}\" hasn't SQL adapter, Cannot execute the query.", expression.GetType()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        internal static ICollection<TypedValue> GetTypedValues( IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression )
        {
#if DEBUG
            Debug.AssertIsNotNull( factory );
            Debug.AssertIsNotNull(criteria);
            Debug.AssertIsNotNull(options);
            Debug.AssertIsNotNull(expression);
#endif

            IRunningContext runningContext = criteria.Dao.RunningContext;
            IExpressionSqlAdapter sqlAdapter;
            if (GetManager(runningContext).TryGet(expression.GetType(), out sqlAdapter))
            {
                return sqlAdapter.GetTypedValues(factory, criteria, options, expression);
            }

            // 直接估值
            if (expression.IsEvaluable(criteria.ExpressionContext.Resource))
            {
                object value = expression.Evaluate(criteria.Dao.RunningContext, criteria.ExpressionContext, typeof(object));
                DataType dataType = DataTypeFactory.Instance.GetByValue(value);
                return new TypedValue[] { new TypedValue(dataType, value) };
            }

            throw new EaException(String.Format("Expression \"{0}\" hasn't SQL adapter, Cannot execute the query.", expression.GetType()));
        }
    }
}