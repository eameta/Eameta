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

using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 表达式估值计算结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("4c078b03-7dfc-4cfb-b684-666edc0e57c4")] //038b074cfc7dfb4cb684666edc0e57c4
    public sealed class IslandExpressionCalc
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        public string Key
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式（主要方便排错）
        /// </summary>
        public string Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是布尔值，否则文本值
        /// </summary>
        public bool IsBoolean
        {
            get;
            set;
        }

        /// <summary>
        /// 文本值
        /// </summary>
        public string String
        {
            get;
            set;
        }

        /// <summary>
        /// 布尔值
        /// </summary>
        public bool Boolean
        {
            get;
            set;
        }
    }
}
