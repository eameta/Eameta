using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExtensionType
    {
        private readonly Comb addinId;
        private readonly Type type;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addinId"></param>
        /// <param name="type"></param>
        public ExtensionType(Comb addinId, Type type)
        {
            this.addinId = addinId;
            this.type = type;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb AddinId
        {
            get { return addinId; }
        }
    }
}
