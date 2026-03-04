using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 
    /// </summary>
    public interface ILoaderCacheHelper
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        List<Edata> GetEdatas();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        void SetEdatas(List<Edata> value);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        object[] GetScalars();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        void SetScalars(object[] value);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        void SetScalars<T>(T[] value);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        object GetScalar();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        void SetScalar(object value);
    }
}
