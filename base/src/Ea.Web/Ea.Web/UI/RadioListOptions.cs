using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class RadioListOptions
    {
        private readonly string name;
        private readonly string initialCheckedValue;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="initialCheckedValue"></param>
        public RadioListOptions(string name, string initialCheckedValue)
        {
            this.name = name;
            this.initialCheckedValue = initialCheckedValue;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string InitialCheckedValue
        {
            get { return initialCheckedValue; }
        }
    }
}
