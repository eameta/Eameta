using Ea.Extensive;
using Ea.FileStoring;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(LocalFileDiskCustom))]
    [GuidAttribute("b49d7703-b40d-4ce3-abe1-f64435b3a649")] //03779db40db4e34cabe1f64435b3a649
    sealed class LocalFileDiskCustomDetail: AbstractFileDiskCustomDetail<LocalFileDiskCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<LocalFileDiskCustom>(nameof(LocalFileDiskCustom.BufferSize)));
            cellPanel.CreateFormContent(HtmlText.Eval<LocalFileDiskCustom>(nameof(LocalFileDiskCustom.BufferSize)));
        }
    }
}
