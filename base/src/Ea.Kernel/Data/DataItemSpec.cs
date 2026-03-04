using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据项规格封装，用于将众多派生类封装为基类，便于统一获取的情况
    /// </summary>
    public sealed class DataItemSpec
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="spec"></param>
        public DataItemSpec(Type type, object spec)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            ArgumentValidation.CheckNull(nameof(spec), spec);
            Type = type;
            Spec = spec;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Spec
        {
            get;
            private set;
        }
    }
}
