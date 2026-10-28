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
using System.IO;
using System.Text;
using Ea.Meta;
using Ea.Security;
using Ea.Text;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class UrlRewritingInitialization: IFunctionInitialization
    {
        /// <summary>
        /// 是否需要执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        bool IFunctionInitialization.IsAvailiable(IRunningContext runningContext)
        {
            UrlRewriting fromFile = UrlRewriting.GetFromFile(runningContext.Kernel);
            UrlRewriting fromMeta = MetaUtil.GetSingleton<UrlRewriting>(runningContext);
            return fromFile.Hash != fromMeta.Hash;
        }

        /// <summary>
        /// 执行初始化动作
        /// </summary>
        /// <param name="runningContext"></param>
        void IFunctionInitialization.Execute(IRunningContext runningContext)
        {
            UrlRewriting urlRewriting = MetaUtil.GetSingleton<UrlRewriting>(runningContext);
            Kernel kernel = runningContext.Kernel;
            UrlRewriting.SaveToFile(kernel, urlRewriting);
        }
    }
}
