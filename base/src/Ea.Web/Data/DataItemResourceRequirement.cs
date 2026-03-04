using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Ea.Data;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataItemResourceRequirement
    {
        private readonly bool multi;
        private readonly Type type;
        private readonly string name;
        private readonly string itemKey;
        private readonly string key;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="multi"></param>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <param name="itemKey"></param>
        internal DataItemResourceRequirement(bool multi, Type type, string name, string itemKey)
        {
            Debug.Assert(type != null);

            this.multi = multi;
            this.type = type;
            this.name = name;
            this.itemKey = itemKey;
            key = BuildKey(multi, type, name, itemKey);
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Multi
        {
            get { return multi; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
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
        public string ItemKey
        {
            get { return itemKey; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Key
        {
            get { return key; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="multi"></param>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        internal static string BuildKey(bool multi, Type type, string name, string itemKey)
        {
            string typeAbbr = TypeAbbreviation.GetAbbreviation(type);
            string prefix = string.Concat(multi ? "M" : "S", "_", typeAbbr);
            if (name == null)
            {
                // 普通数据
                return itemKey == null ? prefix : string.Concat(prefix, "__", itemKey);
            }

            // 命名数据
            return itemKey == null ? string.Concat(prefix, "_", name) : string.Concat(prefix, "_", name, "_", itemKey);
        }
    }
}
