using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 函数信息
    /// </summary>
    public sealed class FunctionInfo
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="attr"></param>
        internal FunctionInfo(Type type, FunctionExpressionAttribute attr)
        {
            Category = attr.Category;
            Type = type;
            Token = attr.Token;
            ResultType = attr.ResultType;
            ArgCount = attr.ArgCount;
            if (ArgCount >= 0)
            {
                ArgOptional = attr.ArgOptional;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public FunctionCategory Category
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Token
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type ResultType
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public int ArgCount
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public int ArgOptional
        {
            get;
        }
    }
}
