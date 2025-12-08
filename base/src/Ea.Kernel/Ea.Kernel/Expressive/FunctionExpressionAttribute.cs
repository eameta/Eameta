using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 函数表达式描述
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class FunctionExpressionAttribute: Attribute
    {
        /// <summary>
        /// 函数表达式描述
        /// </summary>
        /// <param name="token"></param>
        public FunctionExpressionAttribute(string token): this(token, typeof(object))
        {
        }

        /// <summary>
        /// 函数表达式描述
        /// </summary>
        /// <param name="token"></param>
        /// <param name="resultType"></param>
        public FunctionExpressionAttribute(string token, Type resultType)
        {
            Token = token;
            ResultType = resultType;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Token
        {
            get;
        }

        /// <summary>
        /// 返回值类型
        /// </summary>
        public Type ResultType
        {
            get;
        }

        /// <summary>
        /// 参数数量（>0表示参数无限，-1表示参数为0至无限；-2表示参数为1至无限）
        /// </summary>
        public int ArgCount
        {
            get;
            set;
        } = -1;

        /// <summary>
        /// 参数的可选数量，即存在末尾参数可选参数，该参数的数量
        /// </summary>
        public int ArgOptional
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public FunctionCategory Category
        {
            get;
            set;
        } = FunctionCategory.Other;
    }
}
