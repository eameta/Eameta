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

namespace Ea.Web.Resource
{
    /// <summary>
    /// 资源读取接口（用于取代默认的资源读取）
    /// </summary>
    public interface IResourceReader
    {
        /// <summary>
        /// 二进制方式读取资源内容
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        byte[] ReadBytes(IRunningContext runningContext, WebResource webResource);

        /// <summary>
        /// 获取戳记，用于判断内容是否发生变化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="webResource"></param>
        /// <returns></returns>
        string GetStamp(IRunningContext runningContext, WebResource webResource);
    }
}
