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

using Ea.Data;
using Ea.Expressive;
using Ea.Extensive;
using Ea.PlainSerialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 
    /// </summary>
    sealed class IconKeySerializer : AbstractPlainSerializer<IconKey>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override IconKey Deserialize(Kernel kernel, string text)
        {
            if (text.Length == 0)
            {
                return null;
            }

            int splitterIndex = text.IndexOf(IconKey.SPLITTER);
            if (splitterIndex < 0)
            {
                return null;
            }

            string name = text.Substring(0, splitterIndex);
            string group = text.Substring(splitterIndex + 1);

            Type enumType;
            if (EnumIconTypeRegister.GetInstance(kernel).TryGet(group, out enumType))
            {
                return new EnumIconKey(kernel.Plain.Deserialize(enumType, name));
            }
            else
            {
                return new SymbolIconKey(name, group);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, IconKey value)
        {
            return value.ToString();
        }
    }
}
