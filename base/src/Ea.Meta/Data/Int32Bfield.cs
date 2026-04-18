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

using System.Runtime.InteropServices;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ViewCreation(typeof(Int32Type))]
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("97d77403-3441-4e24-a703-acdf56e1d3c9")] //0374d7974134244ea703acdf56e1d3c9
    public sealed class Int32Bfield : AbstractInt32Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        public Int32Bfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public Int32Bfield(string name, string entityFieldName)
        {
            Name = name;
            EntityFieldName = entityFieldName;
        }
    }
}