using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SymbolIconKey: IconKey
    {
        private readonly string stringCache;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="group"></param>
        public SymbolIconKey(string name, string group): base(group)
        {
            Name = name;
            stringCache = String.Concat(Name, SPLITTER, group);
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string WithoutGroup()
        {
            return Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Group);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj is SymbolIconKey key)
            {
                return Equals(Name, key.Name) && Equals(Group, key.Group);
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
