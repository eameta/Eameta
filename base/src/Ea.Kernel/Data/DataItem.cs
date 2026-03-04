using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataItem
    {
        private readonly Type type;
        private readonly string itemKey;
        private readonly string containerKey;
        private readonly object value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="itemKey"></param>
        /// <param name="value"></param>
        internal DataItem(Type type, string itemKey, object value)
        {
            Debug.Assert(type != null);
            Debug.Assert(value != null);
            this.type = type;
            this.itemKey = itemKey ?? String.Empty;
            containerKey = DataItemResource.BuildContainerKey(type, itemKey);
            this.value = value;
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
        public string ItemKey
        {
            get { return itemKey; }
        }

        /// <summary>
        /// 容器标识
        /// </summary>
        public string ContainerKey
        {
            get { return containerKey; }
        }

        /// <summary>
        /// 
        /// </summary>
        public object Value
        {
            get { return value; }
        }
    }
}