using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.UI
{
    /// <summary>
    /// 
    /// </summary>
    public static class Grid12Util
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="grid12Colspan"></param>
        /// <returns></returns>
        public static int GetColspan(Grid12Colspan grid12Colspan)
        {
            switch (grid12Colspan)
            {
                case Grid12Colspan.Full:
                    return 12;

                case Grid12Colspan.Half:
                    return 6;

                case Grid12Colspan.Four:
                    return 4;

                case Grid12Colspan.Three:
                    return 3;

                case Grid12Colspan.Two:
                    return 2;

                default:
                    return 6;
            }
        }
    }
}
