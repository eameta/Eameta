using Ea.Data;
using Ea.Extensive;
using Ea.Web.Api;
using Ea.Web.Responsive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 通用变更接口文档
    /// </summary>
    [Product(typeof(Mutate))]
    [GuidAttribute("a3987603-82ef-440c-91fb-1255f74c039b")] //037698a3ef820c4491fb1255f74c039b
    public sealed class MutateDoc: AbstractApiDoc
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateInOutputPanel(OneDimCellPanel cellPanel)
        {
            cellPanel.CreateFormContent(new DxlSampleEmlsPanel()).SetColspan(2);
        }
    }
}
