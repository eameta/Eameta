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
using static Ea.ValueRanging.BentityGetter;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("50f06c03-db9b-47ff-a3cf-f703f56b2029")] //036cf0509bdbff47a3cff703f56b2029
    public sealed class IntIdToken
    {
        /// <summary>
        /// 
        /// </summary>
        public IntIdToken()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="intId"></param>
        /// <param name="token"></param>
        public IntIdToken(int intId, string token)
        {
            IntId = intId;
            Token = token;
        }

        /// <summary>
        /// 
        /// </summary>
        public int IntId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JsonDictionary ToJson()
        {
            JsonDictionary json = new JsonDictionary()
                .Add(nameof(IntId), IntId)
                .Add(nameof(Token), Token ?? string.Empty);
            return json;
        }

    }
}
