using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MdiCssMetaModelProvider : AbstractSingletonMetaModelProvider<MdiCss, IMdiCssService>
    {
        /// <summary>
        /// 
        /// </summary>
        public MdiCssMetaModelProvider()
            : base(MdiCss.META_PATH)
        {
        }
    }
}
