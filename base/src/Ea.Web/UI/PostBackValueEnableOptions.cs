using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PostBackValueEnableOptions
    {
        private readonly bool value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private PostBackValueEnableOptions(bool value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public static readonly PostBackValueEnableOptions True = new PostBackValueEnableOptions(true);

        /// <summary>
        /// 
        /// </summary>
        public static readonly PostBackValueEnableOptions False = new PostBackValueEnableOptions(false);
    }
}
