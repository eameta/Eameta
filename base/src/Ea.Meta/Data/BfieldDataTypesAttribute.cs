using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 单实体字段数据类型特征声明
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class BfieldDataTypesAttribute: Attribute
    {
        private readonly IList<Type> types;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        public BfieldDataTypesAttribute(params Type[] types)
        {
            this.types = new List<Type>(types).AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<Type> Types
        {
            get { return types; }
        }
    }
}
