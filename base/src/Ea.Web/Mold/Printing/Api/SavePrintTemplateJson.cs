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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Printing;
using Ea.Data.Printing.HiPrint;
using Ea.Json;
using Ea.Web.Authorization;

namespace Ea.Web.Mold.Printing.Api
{
    /// <summary>
    /// 保存打印模板的设计结果（模板载荷 JSON）。
    /// <para>
    /// 模板的设计完全由前端打印引擎完成（设计器产出 JSON → 前端 POST 回来），
    /// 因此保存不经平台的表单回发，而是用本接口：参数为模板标识与载荷 JSON。
    /// 平台只负责把 JSON 落库，不解析、不渲染模板。
    /// </para>
    /// <para>
    /// 保存仍走平台的元模型保存命令，因此模板的字段/表绑定、设计态合并与变更事务都由平台保证；
    /// 改动落在<strong>设计态副本</strong>上（与读取侧一致），不影响已发布的打印，
    /// 并且（与设计入口一致）只允许设计者调用。
    /// </para>
    /// </summary>
    [SystemRoleAdd(SystemRoles.Designers)]
    [QueryString(PARAM_TEMPLATE, typeof(Comb), true)]
    [QueryString(PARAM_JSON, typeof(string), true)]
    [GuidAttribute("0bdcd231-2ca1-4171-b596-8baba683eec6")] //d2cdcb02ca117141b5968baba683eec6
    internal sealed class SavePrintTemplateJson : AbstractPrintApiHandler
    {
        /// <summary>
        /// 模板载荷 JSON（设计器产出的模板内容）
        /// </summary>
        public const string PARAM_JSON = "json";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string Process()
        {
            string json = GetJson();
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new ValidatingException("没有收到设计结果。");
            }

            HiPrintTemplate target = GetDesigning(GetTemplate()) as HiPrintTemplate;
            if (target == null)
            {
                throw new ValidatingException("打印模板的类型与设计载荷不匹配。");
            }

            target.TemplateJson = json;
            target.EngineVersion = HiPrintTemplate.CURRENT_ENGINE_VERSION;

            RunningContext.Transact(MetaUtil.CommentModify(RunningContext, target), MetaUtil.CreateSetCommand(target));

            JsonObject root = new JsonObject();
            root.AddValue("saved", true);
            return root.ToJsonString();
        }

        /// <summary>
        /// 读取载荷 JSON：优先表单（前端以表单编码回传），其次查询参数
        /// </summary>
        /// <returns></returns>
        private string GetJson()
        {
            // 注意：GetString 对不存在的参数会抛异常，这里统一用 TryGet
            string json;
            if (Request.Form.TryGet<string>(PARAM_JSON, out json) && !string.IsNullOrWhiteSpace(json))
            {
                return json;
            }
            if (QueryString.TryGet<string>(PARAM_JSON, out json) && !string.IsNullOrWhiteSpace(json))
            {
                return json;
            }
            return null;
        }
    }
}
