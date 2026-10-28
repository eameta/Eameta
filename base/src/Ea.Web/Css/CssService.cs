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

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(ICssService), typeof(IMetaCssItemService), typeof(IEnumCssItemService), typeof(INecessaryCssService), typeof(IMdiCssService))]
    sealed class CssService : AbstractService, ICssService
    {
        private EnumCssNameManager enumCssNames;

        private GlobalCss globalCss;

        /// <summary>
        /// 
        /// </summary>
        public EnumCssNameManager EnumCssNames
        {
            get { return enumCssNames; }
        }

        /// <summary>
        /// 
        /// </summary>
        public GlobalCss GlobalCss
        {
            get { return globalCss; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            enumCssNames = new EnumCssNameManager(runningContext);
            globalCss = new GlobalCss(runningContext,
                CssResourceManager.GetInstance(runningContext),
                MetaUtil.GetSingleton<NecessaryCss>(runningContext),
                enumCssNames,
                MetaUtil.GetSingleton<MdiCss>(runningContext));
        }
    }
}
