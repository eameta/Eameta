using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 数据标识
    /// </summary>
    [Serializable]
    public sealed class DataIntToken
    {
        /// <summary>
        /// 数据标识
        /// </summary>
        /// <param name="dataIntKey"></param>
        /// <param name="token"></param>
        public DataIntToken(DataIntKey dataIntKey, string token)
        {
            DataIntKey = dataIntKey;
            Token = token;
        }

        /// <summary>
        /// 数据键
        /// </summary>
        public DataIntKey DataIntKey
        {
            get;
        }

        /// <summary>
        /// 标识
        /// </summary>
        public string Token
        {
            get;
        }
    }
}
