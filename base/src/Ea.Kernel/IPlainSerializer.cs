using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 强类型数据应实现的接口
    /// </summary>
    public interface IPlainSerializer
    {
        /// <summary>
        /// 数据类型
        /// </summary>
        Type Type
        {
            get;
        }

        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        string Serialize( Kernel kernel, object value );

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        object Deserialize( Kernel kernel, string text );
    }
}
