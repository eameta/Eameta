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

namespace Ea
{
    /// <summary>
    /// 服务接口
    /// </summary>
    public interface IService
    {
        /// <summary>
        /// 启动时间
        /// </summary>
        DateTime StartAt { get; }

        /// <summary>
        /// 启动错误信息（服务启动过程中错误信息，有启动错误信息时，服务处于警告状态）
        /// </summary>
        string StartingErrMsg { get; }

        /// <summary>
        /// 启动耗时
        /// </summary>
        TimeSpan StartingTimeConsuming { get; }

        /// <summary>
        /// 启动
        /// </summary>
        /// <param name="runningContext"></param>
        void Start( IRunningContext runningContext );

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="runningContext"></param>
        void Stop( IRunningContext runningContext );
    }
}
