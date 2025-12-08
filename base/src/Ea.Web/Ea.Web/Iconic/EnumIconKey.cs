using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class EnumIconKey: IconKey
    {
        private readonly string stringCache;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public EnumIconKey(object value): base(Plain.Serialize(value.GetType()))
        {
            Value = value;
            stringCache = String.Concat(value.ToString(), SPLITTER, Group);
        }

        /// <summary>
        /// 
        /// </summary>
        public object Value
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string WithoutGroup()
        {
            return Value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj is EnumIconKey key)
            {
                return Equals(Value, key.Value) && Equals(Group, key.Group);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return stringCache;
        }
    }
}
