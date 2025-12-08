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
    /// 通用查询接口文档
    /// </summary>
    [Product(typeof(Query))]
    [GuidAttribute("97987603-5834-41b0-aeae-d6d3b1bb76ce")] //037698973458b041aeaed6d3b1bb76ce
    public sealed class QueryDoc: AbstractApiDoc
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateInOutputPanel(OneDimCellPanel cellPanel)
        {
            cellPanel.CreateFormContent(new DxlSampleEqlsPanel()).SetColspan(2);
        }
    }
}
