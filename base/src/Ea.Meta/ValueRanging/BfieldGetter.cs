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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    public static class BfieldGetter
    {
        /// <summary>
        /// 单表
        /// </summary>
        public sealed class OneBentity : IBfieldValueRangeBfieldGetter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="entityName"></param>
            /// <returns></returns>
            public ICollection<Bfield> Get(IRunningContext runningContext, string entityName)
            {
                List<Bfield> bfields = new List<Bfield>();
                if (!String.IsNullOrEmpty(entityName))
                {
                    foreach (Bfield bfield in runningContext.Service<IBentityService>().Get(entityName).Fields)
                    {
                        bfields.Add(bfield);
                    }
                }
                return bfields;
            }
        }
    }
}
