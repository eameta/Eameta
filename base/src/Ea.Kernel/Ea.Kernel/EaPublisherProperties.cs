using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea
{
    /// <summary>
    /// 发行商属性
    /// </summary>
    public sealed class EaPublisherProperties
    {
        /// <summary>
        /// 
        /// </summary>
        public const string DEFAULT_ID = "Eameta";

        /// <summary>
        /// 
        /// </summary>
        public string Id
        {
            get;
            set;
        } = DEFAULT_ID;
    }
}
