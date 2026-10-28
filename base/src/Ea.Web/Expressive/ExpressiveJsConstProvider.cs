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
using Ea.Expressive;
using Ea.Expressive.SystemParameters;
using Ea.Json;
using Ea.Web.Expressive.Patterned;
using Ea.Web.Script;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ExpressiveJsConstProvider : AbstractJavascriptNameObjectProvider, IJavascriptAddinConstantProvider
    {
        /// <summary>
        /// 
        /// </summary>
        public override string[] Names
        {
            get { return new string[] { "Expressive" }; }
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
            JsonObject dictionary = new JsonObject();

            // 条件表达式信息获取页面
            dictionary.AddValue("logicalBentityInfoUrl", UrlBuilder.Create<ConditionEditPage.GetBentityExpressionInfo>(kernel).ToAbsoluteUrl(runningContext, httpRequest))
                // 排序表达式信息获取页面
                .AddValue("ordersUrl", UrlBuilder.Create<OrdersEditPage.GetBentityExpressionInfo>(kernel).ToAbsoluteUrl(runningContext, httpRequest))
                // 任意表达式信息获取
                .AddValue("expressionBentityInfoUrl", UrlBuilder.Create<PropertyExpressionEdit.GetBentityExpressionInfo>(kernel).ToAbsoluteUrl(runningContext, httpRequest))
                // 函数信息获取
                .Add("functions", BuildFunctions(runningContext, httpRequest));
            

            return dictionary;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        private static JsonArray BuildFunctions(IRunningContext runningContext, HttpRequest httpRequest)
        {
            Kernel kernel = runningContext.Kernel;
            JsonArray results = new JsonArray();
            // 函数信息获取
            FunctionCategory category = FunctionCategory.Usual;
            JsonObject categoryJson = null;
            foreach (FunctionInfo functionInfo in FunctionExpressionRegistry.Get(runningContext.Kernel).GetSortedInfos())
            {
                if (category != functionInfo.Category || categoryJson == null)
                {
                    category = functionInfo.Category;
                    categoryJson = new JsonObject()
                        .AddValue("displayName", kernel.Resource.GetString(category))
                        .AddValue("name", category.ToString())
                        .Add("funs", new JsonArray());
                    results.Add(categoryJson);
                }
                categoryJson.Get<JsonArray>("funs")
                    .Add(new JsonObject()
                                .AddValue("token", functionInfo.Token)
                                .AddValue("displayName", kernel.Resource.GetString(functionInfo.Type))
                                .AddValue("result", kernel.Resource.GetString(functionInfo.ResultType) ?? functionInfo.ResultType.Name)
                                .AddValue("detail", MarkdownUtil.ToHtml(runningContext, httpRequest, kernel.Resource.GetDetail(functionInfo.Type))));
            }
            return results;
        }
    }
}
