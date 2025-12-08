using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractEnumBfieldEnumProvider : IEnumBfieldEnumProvider
    {
        private readonly Type enumType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumType"></param>
        protected AbstractEnumBfieldEnumProvider(Type enumType)
        {
            this.enumType = enumType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Type GetEnumType()
        {
            return enumType;
        }
    }
}
