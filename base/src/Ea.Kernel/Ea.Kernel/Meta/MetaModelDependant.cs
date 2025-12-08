using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class MetaModelDependant<T> where T: IMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public MetaModelDependentLevel Level
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public T Model
        {
            get;
            set;
        }
    }
}
