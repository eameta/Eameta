using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public interface IXmlEnumerable: IEnumerable
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void Add(object item);
    }
}
