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

using System.Collections.Generic;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public static class BentityInquiry
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public static List<Edata> List(IRunningContext runningContext, Bentity bentity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(bentity), bentity);

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(bentity.EntityName);
            if (bentity.Type == BentityType.Tree)
            {
                criteria.AddOrder(Order.Asc(bentity.Entity.Tree.TreecodeFieldName));
            }
            return Inquiry.List(criteria, null);
        }
    }
}
