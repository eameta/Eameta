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

using Ea.Web.Responsive;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractResponderProvider : IResponderProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="mold"></param>
        /// <returns></returns>
        bool IResponderProvider.IsMatch(IRunningContext runningContext, ResponderMold mold)
        {
            return IsMatch(runningContext, mold);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="mold"></param>
        /// <returns></returns>
        protected virtual bool IsMatch(IRunningContext runningContext, ResponderMold mold)
        {
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        bool IResponderProvider.IsMatch(IRunningContext runningContext, Responder responder, string arg)
        {
            return IsMatch(runningContext, responder, arg);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        protected virtual bool IsMatch(IRunningContext runningContext, Responder responder, string arg)
        {
            return true;
        }
    }
}
