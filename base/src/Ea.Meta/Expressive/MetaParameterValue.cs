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

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Customization;
using Ea.Xml;

namespace Ea.Expressive
{
    /// <summary>
    /// 仅用于编辑存储值
    /// </summary>
    public sealed class MetaParameterValue
    {
        /// <summary>
        /// 
        /// </summary>
        public MetaParameterValue()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameterId"></param>
        public MetaParameterValue(Comb parameterId)
        {
            ParameterId = parameterId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ParameterId
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Value
        {
            get;
            set;
        }
    }
}
