using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Api
{
    /// <summary>
    /// 编码及信息
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c8429b03-c1bc-4ad5-8f2f-4bf619fad033")] //039b42c8bcc1d54a8f2f4bf619fad033
    public sealed class CodeMsg
    {
        /// <summary>
        /// 编码
        /// </summary>
        public string Code
        {
            get;
            set;
        }

        /// <summary>
        /// 说明
        /// </summary>
        public string Msg
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static CodeMsg Create(string code, string msg)
        {
            return new CodeMsg() { Code = code, Msg = msg };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static CodeMsg CreateOk()
        {
            return new CodeMsg() { Code = Ok };
        }

        /// <summary>
        /// 
        /// </summary>
        public const string Ok = "Ok";
    }
}
