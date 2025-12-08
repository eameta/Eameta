using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    sealed class NecessaryCssMetaModelProvider : AbstractSingletonMetaModelProvider<NecessaryCss, INecessaryCssService>
    {
        /// <summary>
        /// 
        /// </summary>
        public NecessaryCssMetaModelProvider()
            : base(NecessaryCss.META_PATH)
        {
        }
    }
}
