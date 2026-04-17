using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Expressive;
using Ea.Json;
using Ea.Security;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 数据岛计算估值指令
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8e028b03-dfcf-4201-9122-5efcb177f0e0")] //038b028ecfdf014291225efcb177f0e0
    public sealed class IslandCalcInstruction
    {
        IslandCalcMap map;

        /// <summary>
        /// 数据映射
        /// </summary>
        public IslandCalcMap Map
        {
            get => map ??= new IslandCalcMap();
        }

        /// <summary>
        /// 简单映射的数据标识
        /// </summary>
        public DataKey DataKey
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Key
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string EnsureKey(Kernel kernel)
        {
            if (Key != null)
            {
                return Key;
            }

            StringBuilder mapBuilder = new StringBuilder();
            foreach (IslandCalcMapItem mapItem in Map)
            {
                mapBuilder.AppendLine(XmlUtil.Serialize(kernel, mapItem));
            }
            string mapHash = HashUtil.Compute(HashType.Md5, BinaryFormatType.Base64, mapBuilder.ToString());

            return Key = $"{Expression}|{mapHash}";
        }
    }
}
