using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDataContextFlattenControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        int GetIndex();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        void SetIndex(int value);
    }
}
