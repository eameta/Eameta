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
    [GuidAttribute("c19d7703-37ef-41ea-866e-8e12a278b40a")] //03779dc1ef37ea41866e8e12a278b40a
    sealed class LocalFileDiskCustomModify: AbstractFileDiskCustomModify<LocalFileDiskCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<LocalFileDiskCustom>(nameof(LocalFileDiskCustom.BufferSize)));
            cellPanel.CreateFormContent(new PropertyInt32Input<LocalFileDiskCustom>(nameof(LocalFileDiskCustom.BufferSize)),
                new HtmlDiv().SetContent(GetPropertyRes<LocalFileDiskCustom>(nameof(LocalFileDiskCustom.BufferSize), string.Empty)).AddCss(FormCssName.FormText));
        }
    }
}
