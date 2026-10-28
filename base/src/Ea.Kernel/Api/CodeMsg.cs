// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
