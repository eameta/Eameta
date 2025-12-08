using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [Flags]
    public enum OneDimCellEdgePosition
    {
        /// <summary>
        /// 
        /// </summary>
        None = 0,
        Top = 0x1,
        Right = 0x2,
        Bottom = 0x4,
        Left = 0x8
    }
}
