using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 数据标识
    /// </summary>
    [Serializable]
    public sealed class DataToken
    {
        private readonly DataKey dataKey;
        private readonly string token;

        /// <summary>
        /// 数据标识
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="token"></param>
        public DataToken(DataKey dataKey, string token)
        {
            this.dataKey = dataKey;
            this.token = token;
        }

        /// <summary>
        /// 数据键
        /// </summary>
        public DataKey DataKey
        {
            get { return dataKey; }
        }

        /// <summary>
        /// 标识
        /// </summary>
        public string Token
        {
            get { return token; }
        }
    }
}
