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
using Ea.Meta;

namespace Ea.Confluences
{
    /// <summary>
    /// 汇合定义服务。
    /// 实现 <see cref="IPrimaryMetaModelService"/> 是因为汇合定义的元模型提供器
    /// （<see cref="ConfluenceMetaModelProvider"/>）通过它取模型：MetaModelManager 解析
    /// "Data\Confluence\{目标表}" 时会强转成该接口调用 GetModels/TryGet。
    /// </summary>
    public interface IConfluenceService : IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 取指定目标表的汇合定义；没有定义或定义无效时返回空定义（不抛异常）。
        /// 这个约定让调用方不必到处判空。
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Confluence Get(string entityName);

        /// <summary>
        /// 尝试取指定目标表的汇合定义
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="confluence"></param>
        /// <returns></returns>
        bool TryGet(string entityName, out Confluence confluence);

        /// <summary>
        /// 全部汇合定义
        /// </summary>
        /// <returns></returns>
        ICollection<Confluence> GetAll();

        /// <summary>
        /// 重新载入全部定义（定义变更后调用）
        /// </summary>
        /// <param name="runningContext"></param>
        void Reload(IRunningContext runningContext);

        /// <summary>
        /// 保存一个汇合定义并使其生效
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="confluence"></param>
        void Save(IRunningContext runningContext, Confluence confluence);

        /// <summary>
        /// 确保指定目标表存在一条汇合定义（没有则创建一条最小的）。
        /// 设计器打开"汇合定义"标签时需要它，否则子项页面无法按元模型 key 定位父模型。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        void EnsureSaved(IRunningContext runningContext, string entityName);
    }
}
