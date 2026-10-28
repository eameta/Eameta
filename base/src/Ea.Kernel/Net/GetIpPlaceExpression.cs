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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Ea.Net
{
    /// <summary>
    /// 获取IP的地理位置
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Other, ArgCount = 1)]
    public sealed class GetIpPlaceExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetIpPlace";

        /// <summary>
        /// 
        /// </summary>
        public GetIpPlaceExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ip"></param>
        public GetIpPlaceExpression(Expression ip): base(ip)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Token
        {
            get { return TOKEN; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Ip
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new GetIpPlaceExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            string ipString = Ip.EvaluateInternal<string>(runningContext, expressionContext);
            IPAddress ipAddress;
            if (IPAddress.TryParse(ipString, out ipAddress))
            {
                return IpLibraryManager.GetInstance(runningContext.Kernel).GetPlace(ipAddress);
            }
            return null;
        }
    }
}
