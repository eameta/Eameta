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

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 单数据页面定位器
    /// </summary>
    public interface IEdataLocalizer
    {
        /// <summary>
        /// 检查数据范围权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        bool Check(IRunningContext runningContext, Edata data, bool silence);

        /// <summary>
        /// 加入参数到指定参数表中
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="parameters">待加入参数的参数表</param>
        /// <returns></returns>
        void AddParametersTo(IRunningContext runningContext, DataKey dataKey, NameObjectCollection parameters);
    }
}
