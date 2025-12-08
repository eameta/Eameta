using Ea.Data.Expressive.Normal;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;

namespace Ea.Data
{
    /// <summary>
    /// 整数字段基类
    /// </summary>
    public abstract class AbstractIntegerBfield : AbstractNumericBfield
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(IntegerQueryType.Auto)]
        public IntegerQueryType QueryType
        {
            get;
            set;
        } = IntegerQueryType.Auto;
    }
}