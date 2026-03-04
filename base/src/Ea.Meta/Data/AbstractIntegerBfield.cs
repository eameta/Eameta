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

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(IntegerFormat.None)]
        public IntegerFormat UsualFormat
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            if (UsualFormat == IntegerFormat.FileSizeIec)
            {
                if (value is long int64)
                {
                    return int64.ToFileSizeIec();
                }
                else
                {
                    return ((int)value).ToFileSizeIec();
                }
            }
            return base.InnerFormat(runningContext, value, formatString);
        }
    }
}