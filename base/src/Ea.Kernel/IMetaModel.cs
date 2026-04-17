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

namespace Ea
{
    /// <summary>
    /// 元模型接口
    /// </summary>
    public interface IMetaModel : IDesigningDisplayName, IDesigningPrompt
    {
        /// <summary>
        /// 上级元模型
        /// </summary>
        IMetaModel ParentModel { get; }

        /// <summary>
        /// 所属主元模型
        /// </summary>
        IPrimaryMetaModel PrimaryModel { get; }

        /// <summary>
        /// 模型备注
        /// </summary>
        string ModelComment { get; }

        /// <summary>
        /// 模型是否有错误
        /// </summary>
        bool HasError { get; set; }

        /// <summary>
        /// 模型是否正在设计中
        /// </summary>
        bool IsDesigning { get; }

        /// <summary>
        /// 是否为模型，默认都是真，自动创建的元模型为假
        /// </summary>
        bool IsMetaModel { get; }

        /// <summary>
        /// 获取设计时的显示名称（带类型）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetTypeAndDesigningDisplayName(IRunningContext runningContext);

        /// <summary>
        /// 转变当前模型为设计中模型（设置设计中状态、克隆、存放到设计缓存）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IMetaModel ToDesigning(IRunningContext runningContext);

        /// <summary>
        /// 删除当前模型的设计中模型
        /// </summary>
        /// <param name="runningContext"></param>
        void ClearDesigning(IRunningContext runningContext);

        /// <summary>
        /// 表达式资源
        /// </summary>
        ExpressionResource ExpressionResource
        {
            get;
        }

        /// <summary>
        /// 新增或修改前调用
        /// </summary>
        /// <param name="runningContext"></param>
        void OnSetting(IRunningContext runningContext);

        /// <summary>
        /// 新增或修改后调用
        /// </summary>
        /// <param name="runningContext"></param>
        void OnSetted(IRunningContext runningContext);

        /// <summary>
        /// 删除前调用
        /// </summary>
        /// <param name="runningContext"></param>
        void OnDeleting(IRunningContext runningContext);

        /// <summary>
        /// 删除后调用
        /// </summary>
        /// <param name="runningContext"></param>
        void OnDeleted(IRunningContext runningContext);
    }
}
