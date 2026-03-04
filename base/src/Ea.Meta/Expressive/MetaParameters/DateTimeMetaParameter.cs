using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Expressive.MetaParameters
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("df177703-5c89-4c66-821d-abe49d186373")] //037717df895c664c821dabe49d186373
    public sealed class DateTimeMetaParameter : AbstractMetaParameter<DateTime>
    {
        /// <summary>
        /// 最大值
        /// </summary>
        [XmlIgnoreDynamic(typeof(XmlIgnoreDynamicPredictDateTimeMax))]

        public DateTime UpperLimit
        {
            get;
            set;
        } = DateTimeUtil.MaxValue;

        /// <summary>
        /// 最小值
        /// </summary>
        [XmlIgnoreDynamic(typeof(XmlIgnoreDynamicPredictDateTimeMin))]
        public DateTime LowerLimit
        {
            get; set;
        } = DateTimeUtil.MinValue;

        /// <summary>
        /// 
        /// </summary>
        public override DateTime DefaultValue { get; set; } = DateTimeUtil.MinValue;

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return DateTimeType.Default;
        }
    }
}
