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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BentityScalarCacheService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentityScalarId"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet(Comb bentityScalarId, out object value)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentityScalarId"></param>
        /// <param name="userKey"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, DataKey userKey, out object value)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 释放
        /// </summary>
        /// <param name="bentityScalarId"></param>
        public void ReleaseCache(Comb bentityScalarId)
        {
        }
    }
}
