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
using Ea.Data;
using Ea.Expressive;

namespace Ea.Data.Triggering
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDataTrigger
    {
        /// <summary>
        /// 标识
        /// </summary>
        Comb Id { get; }

        /// <summary>
        /// 数据表
        /// </summary>
        string EntityName { get; }

        /// <summary>
        /// 数据状态
        /// </summary>
        DataStatus DataStatus { get; }

        /// <summary>
        /// 触发时机
        /// </summary>
        DataTriggerStage Stage { get; }

        /// <summary>
        /// 来源主模型
        /// </summary>
        IPrimaryMetaModel SourceMetaModel
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDesigningDisplayName(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDesigningComment(IRunningContext runningContext);

        /// <summary>
        /// 触发
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        void Trigger(IRunningContext runningContext, Edata data);
    }
}
