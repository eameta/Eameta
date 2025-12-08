using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Algorithmic
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EmptyBox: IBox
    {
        BoxEdgePosition boxEdgePosition;

        int IBox.Colspan
        {
            get { return 1; }
        }

        int IBox.Rowspan
        {
            get { return 1; }
        }

        BoxRowControlling IBox.RowControlling
        {
            get { return BoxRowControlling.Default; }
        }

        bool IBox.FirstColumn
        {
            get { return false; }
        }

        BoxEdgePosition IBox.EdgePosition
        {
            get { return boxEdgePosition; }
            set { boxEdgePosition = value; }
        }
    }
}
