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
using Ea.Data.Printing;
using Ea.Operational;

namespace Ea.Web.Mold.Printing.Api
{
    /// <summary>
    /// 打印 API 基类：统一取「打印模板 / 打印操作」、校验打印权限、构造 JSON 返回体。
    /// <para>
    /// 打印 API 是“前端（hiprint 承载页）与后端（数据与模板 JSON）”之间的桥梁：
    /// 页面只拿数据与模板 JSON，模板的解析、设计与渲染全部在浏览器端由 hiprint 完成。
    /// 因此这里不产出任何页面，也不注入任何前端脚本。
    /// </para>
    /// <para>
    /// 权限一律以<strong>打印操作</strong>为准：模板只是版式，打印参数（取数、数据范围、输出）
    /// 都在它所属的打印操作上。
    /// </para>
    /// </summary>
    internal abstract class AbstractPrintApiHandler : AbstractApiHandler<ApiRawStringReturn, string>
    {
        /// <summary>
        /// 模板标识参数名（与前端页面的地址参数一致）
        /// </summary>
        public const string PARAM_TEMPLATE = "t";

        /// <summary>
        /// 打印操作标识参数名（与前端页面的地址参数一致）
        /// </summary>
        public const string PARAM_OPERATION = "op";

        /// <summary>
        /// 取打印模板（不存在时抛出校验异常）
        /// </summary>
        /// <returns></returns>
        protected PrintTemplate GetTemplate()
        {
            Comb templateId = QueryString.Get<Comb>(PARAM_TEMPLATE);
            if (!Service<IPrintTemplateService>().TryGet(templateId, out PrintTemplate template))
            {
                throw new ValidatingException("打印模板不存在或已被删除。");
            }
            return template;
        }

        /// <summary>
        /// 取打印操作（不存在时抛出校验异常）
        /// </summary>
        /// <returns></returns>
        protected PrintOperation GetOperation()
        {
            Comb operationId = QueryString.Get<Comb>(PARAM_OPERATION);
            if (!Service<IOperationService>().TryGet(operationId, out Operation current) || !(current is PrintOperation operation))
            {
                throw new ValidatingException("打印操作不存在或已被删除。");
            }
            return operation;
        }

        /// <summary>
        /// 取设计态副本：设计时读写都落在设计态副本上，由平台的设计态机制合并
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        protected PrintTemplate GetDesigning(PrintTemplate template)
        {
            return template.ToDesigning(RunningContext) as PrintTemplate ?? template;
        }

        /// <summary>
        /// 校验打印权限并返回该模板所属的打印操作。
        /// <para>
        /// 打印的权限跟随打印操作（而打印操作又跟随它引用的查询操作），
        /// 因此这里复用平台的操作权限校验，保证“看不到的数据不会被打印”。
        /// </para>
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        protected PrintOperation EnsurePrintAccess(PrintTemplate template)
        {
            if (template.Operation == null)
            {
                throw new ValidatingException("该打印模板未指定所属的打印操作（请在模板配置里选择）。");
            }

            return EnsurePrintAccess(template.Operation);
        }

        /// <summary>
        /// 校验打印权限（打印操作本身）
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        protected PrintOperation EnsurePrintAccess(PrintOperation operation)
        {
            if (!operation.Check(RunningContext, true))
            {
                throw new ValidatingException("没有打印该操作的权限。");
            }

            return operation;
        }
    }
}
