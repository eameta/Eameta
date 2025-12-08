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
    [GuidAttribute("de177703-5b70-450e-9af1-e9860c170082")] //037717de705b0e459af1e9860c170082
    public sealed class BooleanMetaParameter : AbstractMetaParameter<Boolean>
    {
        /// <summary>
        /// 
        /// </summary>
        public BooleanMeaning Meaning
        {
            get;
            set;
        }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return BooleanType.Default;
        }
    }
}
