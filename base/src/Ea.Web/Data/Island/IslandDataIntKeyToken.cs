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
    [GuidAttribute("a9268b03-14af-487d-a8c4-e73891d39210")] //038b26a9af147d48a8c4e73891d39210
    public sealed class IslandDataIntKeyToken
    {
        /// <summary>
        /// 
        /// </summary>
        public IslandDataIntKeyToken()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="token"></param>
        public IslandDataIntKeyToken(DataIntKey dataIntKey, string token)
        {
            DataIntKey = dataIntKey;
            Token = token;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataIntKey DataIntKey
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
