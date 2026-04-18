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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("fed67403-8495-4229-9244-52cf81ae5c85")] //0374d6fe95842942924452cf81ae5c85
    public sealed class IslandDataKeyToken
    {
        /// <summary>
        /// 
        /// </summary>
        public IslandDataKeyToken()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="token"></param>
        public IslandDataKeyToken(DataKey dataKey, string token)
        {
            this.DataKey = dataKey;
            this.Token = token;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey DataKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Token
        {
            get;
            set;
        }
    }
}
