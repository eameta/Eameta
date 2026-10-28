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

using Ea.Web.Responsive.RequestParams;
using Microsoft.AspNetCore.Http;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class QueryStringFillingNormalItemFactory : QueryStringFillingItemFactory<QueryStringFillingNormalItem>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryString"></param>
        /// <returns></returns>
        public override bool IsMatch(IRunningContext runningContext, QueryString queryString)
        {
            return BaseTypeUtil.GetBaseType(queryString.NetType) != BaseType.Other;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="requestParameter"></param>
        /// <returns></returns>
        public override bool IsMatch(IRunningContext runningContext, RequestParameter requestParameter)
        {
            return BaseTypeUtil.GetBaseType(requestParameter.DataNetType) != BaseType.Other;
        }
    }
}
