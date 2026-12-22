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
using Ea.Json;
using Ea.Extensive;
using Ea.Web.Data;
using Ea.Web.Data.Island;
using Ea.Web.Expressive;
using Ea.Web.Expressive.Patterned;
using Ea.Web.Mold;
using Ea.Web.Script;
using Ea.Web.UI;
using Ea.Web.Configuration;
using Ea.Web.Data.Operational;
using Ea.Web.Data.File;
using Ea.Authentication;
using System.Reflection;

namespace Ea.Web
{
    /// <summary>
    /// $Ea.开头的客户端变量
    /// </summary>
    sealed class RootJsConstProvider: AbstractJavascriptNameObjectProvider, IJavascriptAddinConstantProvider
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        public override string[] Names
        {
            get { return CUtil.EmptyStrings; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        public JsonObject Create(IRunningContext runningContext, HttpRequest httpRequest)
        {
            Kernel kernel = runningContext.Kernel;

            LoginableBentitySpec loginableBentitySpec = null;
            if (kernel.Status == KernelStatus.Normal)
            {
                try
                {
                    BentitySpec.TryGetValid(runningContext, out loginableBentitySpec);
                }
                catch (Exception ex)
                {
                    Logger.Error("脚本获取发生错误。", ex);
                }
            }

            JsonObject root = new JsonObject()
                .AddValue("clientIdSplitter", Control.CLIENT_ID_SPLITTER)
                .AddValue("dataIdEmpty", Plain.Serialize(Comb.Empty))
                .AddValue("dataKeyEmpty", Plain.Serialize(DataKey.Empty))
                // 密码预处理的盐值，注意这里应尽量确保程序顺利运行
                .AddValue("pretreatSalt", loginableBentitySpec?.PasswordBfield.Encryption.GetPretreatSalt(runningContext))
                .AddValue("fileGetUrl", UrlBuilder.Create<FileGet>(kernel).ToAbsoluteUrl(runningContext, httpRequest))
                .AddValue("getIntIdTokensUrl", UrlBuilder.Create<GetIntIdTokens>(kernel).ToAbsoluteUrl(runningContext, httpRequest))
                .AddValue("getIdTokensUrl", UrlBuilder.Create<GetIdTokens>(kernel).ToAbsoluteUrl(runningContext, httpRequest))
                .AddValue("islandSyncUrl", UrlBuilder.Create<IslandSync>(kernel).ToAbsoluteUrl(runningContext, httpRequest))
                .AddValue("islandParamName", WebConfiguration.GetCurrent(kernel).DataIslandParamName)
                .AddValue("pageLoadingTimeout", WebConfiguration.GetCurrent(kernel).PageLoadingTimeoutSeconds)
                .AddValue("patternedConditionEditUrl", UrlBuilder.Create<ConditionEditPage>(kernel).ToAbsoluteUrl(runningContext, httpRequest))
                .AddValue("ordersEditUrl", UrlBuilder.Create<OrdersEditPage>(kernel).ToAbsoluteUrl(runningContext, httpRequest))
                .AddValue("spaceGif", WebUtil.SPACE_GIF)
                .AddValue("uniqueIdSplitter", Control.UNIQUE_ID_SPLITTER)
                .AddValue("mdiPrefix", MdiController.MDI_PREFIX);

            JsonObject pages = new JsonObject();
            foreach (Type pageType in kernel.Extension.Get(ExtensionExpression.AttributeSimpleClass(typeof(JavacriptKeyPageAttribute), false)).Types)
            {
                pages.AddValue(Plain.Serialize(kernel.GetTypeId(pageType)), new UrlBuilder(kernel, pageType).ToAbsoluteUrl(runningContext, httpRequest));
            }
            root.Add("pages", pages);

            return root;
        }
    }
}
