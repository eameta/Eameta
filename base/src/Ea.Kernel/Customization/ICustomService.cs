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

namespace Ea.Customization
{
    /// <summary>
    /// 客制化服务
    /// </summary>
    /// <remarks>
    /// <para>客制化服务启动时，更加Provider一次性加载全部客制化内容，提高存取速度。</para>
    /// <para>但有些客户化内容可能会频繁变动，比如：同步数据时记录最近同步时间等，因此采用缓存局部更新方式。</para>
    /// </remarks>
    public interface ICustomService
    {
        /// <summary>
        /// 尝试获取客制化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="relativePath"></param>
        /// <param name="custom"></param>
        /// <returns></returns>
        bool TryGet<T>(IRunningContext runningContext, string relativePath, out T custom) where T : Custom;

        /// <summary>
        /// 创建保存客制化命令
        /// </summary>
        /// <param name="custom"></param>
        /// <returns></returns>
        ICommand CreateSetCommand(Custom custom);

        /// <summary>
        /// 创建删除客制化命令
        /// </summary>
        /// <param name="custom"></param>
        /// <returns></returns>
        ICommand CreateDeleteCommand(Custom custom);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        void RemoveCache(string path);
    }
}
