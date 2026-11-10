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
using Ea.Data;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要片段状态表的读写抽象。
    /// 生产实现走 BentitySpec（<see cref="BentitySpecDigestSectionStore"/>）；
    /// 抽出接口是为了让切片/状态机逻辑可以不依赖真实数据库被验证。
    /// </summary>
    public interface IDigestSectionStore
    {
        /// <summary>
        /// 状态表实体名
        /// </summary>
        string EntityName { get; }

        /// <summary>
        /// 状态表实体
        /// </summary>
        Entity Entity { get; }

        /// <summary>
        /// 摘要表名字段
        /// </summary>
        string FieldEntityName { get; }

        /// <summary>
        /// 片段起始时间字段
        /// </summary>
        string FieldStartingTime { get; }

        /// <summary>
        /// 状态字段
        /// </summary>
        string FieldStatus { get; }

        /// <summary>
        /// 读出全部状态行（按 [摘要表名, 起始时间] 升序）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IList<Edata> LoadAll(IRunningContext runningContext);

        /// <summary>
        /// 写入状态行：先更新、后批量插入
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="addings"></param>
        /// <param name="modifies"></param>
        void Persist(IRunningContext runningContext, IList<Edata> addings, IList<Edata> modifies);

        /// <summary>
        /// 删除指定状态行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="datas"></param>
        void Delete(IRunningContext runningContext, IEnumerable<Edata> datas);

        /// <summary>
        /// 删除某张摘要表的全部状态行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="digestEntityName"></param>
        void DeleteAll(IRunningContext runningContext, string digestEntityName);
    }
}
