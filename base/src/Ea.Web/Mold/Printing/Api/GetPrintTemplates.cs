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

using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Printing;
using Ea.Json;

namespace Ea.Web.Mold.Printing.Api
{
    /// <summary>
    /// 取打印操作下的模板清单。
    /// <para>
    /// 一个打印操作可以有多个打印模板（版式），因此打印页按<strong>打印操作</strong>打开，
    /// 由本接口拿到该操作的模板清单（含是否为默认模板），供页面在页内切换；
    /// 每个模板的可取数地址也一并给出，页面选定后直接调用。
    /// </para>
    /// </summary>
    [QueryString(PARAM_OPERATION, typeof(Comb), true)]
    [GuidAttribute("dfb4f62e-d389-428e-9647-0098e2623900")] //2ef6b4df89d38e4296470098e2623900
    internal sealed class GetPrintTemplates : AbstractPrintApiHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string Process()
        {
            PrintOperation operation = EnsurePrintAccess(GetOperation());

            JsonArray templates = new JsonArray();
            foreach (PrintTemplate template in Service<IPrintTemplateService>().GetAll(operation.Id))
            {
                JsonObject item = new JsonObject();
                item.AddValue("t", Plain.Serialize(template.Id));
                item.AddValue("name", template.DisplayName.Get(RunningContext));
                item.AddValue("isDefault", template.IsDefault);
                item.AddValue("dataUrl", BuildDataUrl(template));
                // 打印页要按同一份字段清单注册元素类型，模板里的元素（只存 tid）才能还原并绑到数据
                item.AddValue("fieldsUrl", BuildFieldsUrl(template));
                templates.Add(item);
            }

            JsonObject root = new JsonObject();
            root.Add("templates", templates);
            return root.ToJsonString();
        }

        /// <summary>
        /// 该模板对应的打印数据地址（页面选定模板后直接调用）
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        private string BuildDataUrl(PrintTemplate template)
        {
            return UrlBuilder.Create<GetPrintData>(Kernel)
                .Add(PARAM_TEMPLATE, template.Id)
                .ToAbsoluteUrl(RunningContext, Request);
        }

        /// <summary>
        /// 该模板对应的字段元数据地址（打印页据此注册元素类型）
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        private string BuildFieldsUrl(PrintTemplate template)
        {
            return UrlBuilder.Create<GetPrintTemplateFields>(Kernel)
                .Add(PARAM_TEMPLATE, template.Id)
                .ToAbsoluteUrl(RunningContext, Request);
        }
    }
}
