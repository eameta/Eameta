using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Api
{
    /// <summary>
    /// Json结果，包含直接的String插入，String可以是Json或Xml，序列化时不做任何格式化处理
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c96a7803-d1c2-4ae0-bdd6-43825103be47")] //03786ac9c2d1e04abdd643825103be47
    public sealed class ApiRawStringReturn: ApiReturn<string>
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlElement(false, IsRaw = true)]
        public override string Data
        {
            get => base.Data;
            set => base.Data = value;
        }
    }
}
