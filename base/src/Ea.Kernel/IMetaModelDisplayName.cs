using Ea.Globalization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMetaModelDisplayName : IMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        MetaMultilingualText DisplayName { get; }
    }
}
