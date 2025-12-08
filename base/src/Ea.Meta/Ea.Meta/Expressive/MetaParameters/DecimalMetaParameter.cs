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
    [GuidAttribute("dc177703-c25a-4c88-aead-59466943e045")] //037717dc5ac2884caead59466943e045
    public sealed class DecimalMetaParameter : AbstractMetaParameter<Decimal>
    {
        /// <summary>
        /// 最大值
        /// </summary>
        [XmlIgnoreDynamic(typeof(XmlIgnoreDynamicPredictDecimalMax))]
        public decimal UpperLimit
        {
            get;
            set;
        } = decimal.MaxValue;

        /// <summary>
        /// 最小值
        /// </summary>
        [XmlIgnoreDynamic(typeof(XmlIgnoreDynamicPredictDecimalMin))]
        public decimal LowerLimit
        {
            get; set;
        } = decimal.MinValue;

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return DecimalType.Default;
        }
    }
}
