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
    sealed class FileDiskCustomProvider : CustomProvider<FileDiskCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        public FileDiskCustomProvider(): base(FileDiskCustom.PATH, CustomItemRange.Children)
        {
        }
    }
}
