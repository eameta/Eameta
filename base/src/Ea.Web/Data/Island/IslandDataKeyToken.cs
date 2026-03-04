using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("fed67403-8495-4229-9244-52cf81ae5c85")] //0374d6fe95842942924452cf81ae5c85
    public sealed class IslandDataKeyToken
    {
        /// <summary>
        /// 
        /// </summary>
        public IslandDataKeyToken()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="token"></param>
        public IslandDataKeyToken(DataKey dataKey, string token)
        {
            this.DataKey = dataKey;
            this.Token = token;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey DataKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Token
        {
            get;
            set;
        }
    }
}
