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
