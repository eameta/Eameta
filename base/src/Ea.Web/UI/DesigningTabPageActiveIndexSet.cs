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

using Ea.Api;
using Ea.Authorization;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 保存设计时活动标签（个人设计信息，不触发元数据保存）
    /// </summary>
    [QueryString(PARAM_PATH, typeof(MetaModelKey), true)]
    [GuidAttribute("88cb1e2f-69d5-496d-a81c-ba8429af7c9e")] //2f1ecb88d5696d49a81cba8429af7c9e
    sealed class DesigningTabPageActiveIndexSet: AbstractApiHandler<ApiStringReturn, string>
    {
        private const string PARAM_PATH = "mmk";

        /// <summary>
        /// 获取保存个人设计信息的接口地址
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control">控件</param>
        /// <returns></returns>
        public static UrlBuilder GetUrlBuilder(IRunningContext runningContext, Control control)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(control), control);
            return UrlBuilder.Create<DesigningTabPageActiveIndexSet>(runningContext.Kernel)
                .Add(PARAM_PATH, MetaUtil.BuildKey(control));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string Process()
        {
            Principal principal = Principal.Current;
            if (principal.Identity.UserKey.IsEmpty || !principal.Identity.IsAuthenticated)
            {
                // 用户标识为空时跳过，因为标识必填
                // 或未登录时跳过，这种情况是诊断进入，考虑减少数据干扰
                return string.Empty;
            }

            MetaModelKey metaModelKey = QueryString.Get<MetaModelKey>(PARAM_PATH);
            string pageIndex = ReadPostInput() ?? string.Empty;

            DesigningTabPageIndividuality individuality = DesigningTabPageIndividuality.GetOrCreate(RunningContext, metaModelKey);
            individuality.ActivePageIndex = pageIndex.Trim();
            individuality.Save(RunningContext);

            return string.Empty;
        }
    }
}
