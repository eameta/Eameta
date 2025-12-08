using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Responsive.RequestParams
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractRequestParameterCollection : IEnumerable<RequestParameter>
    {
        

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract IEnumerator<RequestParameter> GetEnumerator();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return ((IEnumerable<RequestParameter>)this).GetEnumerator();
        }

        #endregion
    }
}
