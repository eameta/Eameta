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

namespace Ea.Web.UI.Designable
{
    /// <summary>
    /// 自定义移动接口
    /// </summary>
    public interface ICustomMovement
    {
        /// <summary>
        /// 获取前一个位置的索引
        /// </summary>
        /// <returns></returns>
        int GetPreviousIndex();

        /// <summary>
        /// 获取后一个位置的索引
        /// </summary>
        /// <returns></returns>
        int GetNextIndex();

        /// <summary>
        /// 移动到目标索引处
        /// </summary>
        /// <param name="targetIndex"></param>
        void Move(int targetIndex);
    }
}
