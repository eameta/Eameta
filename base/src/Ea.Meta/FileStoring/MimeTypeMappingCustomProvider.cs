using Ea.Customization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MimeTypeMappingCustomProvider: CustomProvider<MimeTypeMapping>
    {
        /// <summary>
        /// 
        /// </summary>
        public MimeTypeMappingCustomProvider(): base(MimeTypeMapping.META_PATH, CustomItemRange.Self)
        {
        }
    }
}
