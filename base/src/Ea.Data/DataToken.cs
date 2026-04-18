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
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 数据标识
    /// </summary>
    [Serializable]
    public sealed class DataToken
    {
        private readonly DataKey dataKey;
        private readonly string token;

        /// <summary>
        /// 数据标识
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="token"></param>
        public DataToken(DataKey dataKey, string token)
        {
            this.dataKey = dataKey;
            this.token = token;
        }

        /// <summary>
        /// 数据键
        /// </summary>
        public DataKey DataKey
        {
            get { return dataKey; }
        }

        /// <summary>
        /// 标识
        /// </summary>
        public string Token
        {
            get { return token; }
        }
    }
}
