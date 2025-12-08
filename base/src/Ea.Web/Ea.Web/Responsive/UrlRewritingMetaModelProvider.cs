using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class UrlRewritingMetaModelProvider: AbstractSingletonMetaModelProvider<UrlRewriting, IUrlRewritingService>
    {
        /// <summary>
        /// 
        /// </summary>
        public UrlRewritingMetaModelProvider()
            : base(UrlRewriting.META_PATH)
        {
        }
    }
}
