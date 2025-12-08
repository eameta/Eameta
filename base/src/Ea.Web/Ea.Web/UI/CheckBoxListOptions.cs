using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CheckBoxListOptions
    {
        private readonly string name;
        private readonly HashSet<string> initialCheckedValues;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="initialCheckedValues"></param>
        public CheckBoxListOptions(string name, HashSet<string> initialCheckedValues)
        {
            this.name = name;
            this.initialCheckedValues = initialCheckedValues;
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
        public HashSet<string> InitialCheckedValues
        {
            get { return initialCheckedValues; }
        }
    }
}
