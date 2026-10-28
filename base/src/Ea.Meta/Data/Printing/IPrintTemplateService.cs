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

using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Data.Printing
{
    /// <summary>
    /// 打印模板服务
    /// </summary>
    public interface IPrintTemplateService : IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        PrintTemplate Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out PrintTemplate template);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<PrintTemplate> GetAll();

        /// <summary>
        /// 取指定表上的全部打印模板
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<PrintTemplate> GetAll(string entityName);

        /// <summary>
        /// 取指定打印操作下的全部打印模板
        /// </summary>
        /// <param name="operationId"></param>
        /// <returns></returns>
        ICollection<PrintTemplate> GetAll(Comb operationId);

        /// <summary>
        /// 取指定打印操作的默认打印模板。
        /// <para>
        /// 未设置默认模板（或默认模板已被删除）时退回该操作下第一个模板；
        /// 该操作下没有任何模板时返回空引用。
        /// </para>
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        PrintTemplate GetDefault(PrintOperation operation);
    }
}
