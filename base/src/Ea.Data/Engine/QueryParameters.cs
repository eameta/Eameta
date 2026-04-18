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
using System.Text;
using Ea.Data.Primitive;
using Ea.Data.Expressive;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 查询参数集合
    /// </summary>
    public sealed class QueryParameters
    {
        private DataType[] positionalParameterTypes;
        private object[] postitionalParameterValues;
        private IDictionary namedParameters;
        private RowSelection rowSelection;
        private bool callable = false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="positionalParameterTypes"></param>
        /// <param name="positionalParameterValues"></param>
        public QueryParameters( DataType[] positionalParameterTypes, object[] positionalParameterValues )
            : this( positionalParameterTypes, positionalParameterValues, null, null )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="positionalParameterTypes"></param>
        /// <param name="positionalParameterValues"></param>
        /// <param name="rowSelection"></param>
        public QueryParameters( DataType[] positionalParameterTypes, object[] positionalParameterValues, RowSelection rowSelection )
            : this( positionalParameterTypes, positionalParameterValues, null, rowSelection )
        {
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="positionalParameterTypes"></param>
        /// <param name="postitionalParameterValues"></param>
        /// <param name="namedParameters"></param>
        /// <param name="rowSelection"></param>
        public QueryParameters( DataType[] positionalParameterTypes, object[] postitionalParameterValues, IDictionary namedParameters, RowSelection rowSelection )
        {
            this.positionalParameterTypes = positionalParameterTypes;
            this.postitionalParameterValues = postitionalParameterValues;
            this.namedParameters = namedParameters;
            this.rowSelection = rowSelection;
        }

        /// <summary>
        /// 
        /// </summary>
        public void ValidateParameters()
        {
            int typesLength = positionalParameterTypes == null ? 0 : positionalParameterTypes.Length;
            int valuesLength = postitionalParameterValues == null ? 0 : postitionalParameterValues.Length;

            if( typesLength != valuesLength )
            {
                throw new QueryException( "位置型参数类型数组长度与值数组长度不一致。" );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasRowSelection
        {
            get { return RowSelection != null; }
        }

        /// <summary>
        /// 
        /// </summary>
        public DataType[] PositionalParameterTypes
        {
            get { return positionalParameterTypes; }
            set { positionalParameterTypes = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public object[] PostitionalParameterValues
        {
            get { return postitionalParameterValues; }
            set { postitionalParameterValues = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IDictionary NamedParameters
        {
            get { return namedParameters; }
            set { namedParameters = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public RowSelection RowSelection
        {
            get { return rowSelection; }
            set { rowSelection = value; }
        }

        /// <summary>
        /// 本次查询是否为存储过程调用
        /// </summary>
        public bool Callable
        {
            get { return callable; }
            set { callable = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            StringBuilder builder = new StringBuilder();
            bool first = true;

            if ( positionalParameterTypes != null )
            {
                for ( int i = 0; i < positionalParameterTypes.Length; i++ )
                {
                    if ( first )
                    {
                        first = false;
                    }
                    else
                    {
                        builder.Append( ", " );
                    }

                    builder.Append( "p" ).Append( i ).Append( " = " ).Append( GetValueInspect( postitionalParameterValues[i] ) );
                }
            }

            if ( namedParameters != null )
            {
                foreach ( DictionaryEntry entry in namedParameters )
                {
                    string name = (string) entry.Key;
                    TypedValue typedValue = (TypedValue) entry.Value;

                    if ( first )
                    {
                        first = false;
                    }
                    else
                    {
                        builder.Append( ", " );
                    }
                    builder.Append( name ).Append( " = " ).Append( GetValueInspect( typedValue.Value ) );
                }
            }

            if ( Callable )
            {
                if ( first )
                {
                    first = false;
                }
                else
                {
                    builder.Append( ", " );
                }
                builder.Append( "(callable)" );
            }

            if ( RowSelection != null )
            {
                if ( !first )
                {
                    builder.Append( ", " );
                }
                builder.Append( RowSelection.Inspect() );
            }

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string GetValueInspect( object value )
        {
            if ( value == null || value is DBNull )
            {
              return "<NULL>";
            }
            else
            {
                StringBuilder builder = new StringBuilder();
                builder.Append( "(" ).Append( value.GetType().Name ).Append( ")" );
                if ( value is Decimal || value is Int32 || value is Double )
                {
                    builder.Append( value );
                }
                else
                {
                    builder.Append( "\"" ).Append( value ).Append( "\"" );
                }
                return builder.ToString();
            }
        }
    }
}