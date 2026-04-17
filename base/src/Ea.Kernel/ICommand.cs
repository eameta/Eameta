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
    /// 
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// 设置命令的运行时
        /// </summary>
        IRunningContext RunningContext
        {
            set;
        }

        /// <summary>
        /// 注册命令到后继命令集，以便在当前命令之后，按加入的先后顺序运行
        /// </summary>
        /// <param name="command"></param>
        void AddSubsequence(ICommand command);

        /// <summary>
        /// 是否存在指定标识的后继命令
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        bool ContainsSubsequence(string identity);

        /// <summary>
        /// 执行命令
        /// </summary>
        void Execute();

        /// <summary>
        /// 唯一标识（可用于实现限制功能，如：唯一、防抖、限流等）
        /// </summary>
        string Identity
        {
            get;
            set;
        }
    }
}
