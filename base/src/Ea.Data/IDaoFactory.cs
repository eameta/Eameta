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

using System.Data;
using Ea.Data.Driver;

namespace Ea.Data
{
    /// <summary>
    /// 数据访问器创建工厂
    /// </summary>
    public interface IDaoFactory
    {
        /// <summary>
        /// 获取当前数据库驱动
        /// </summary>
        AbstractDriver Driver { get; }

        /// <summary>
        /// 配置管理器
        /// </summary>
        EntityConfigurator EntityConfigurator { get; }

        /// <summary>
        /// 打开一个默认的数据访问器
        /// </summary>
        /// <remarks>打开的数据访问器自己管理数据连接的生命期。</remarks>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IDao OpenDao(IRunningContext runningContext);

        /// <summary>
        /// 打开一个默认的数据访问器
        /// </summary>
        /// <remarks>打开的数据访问器自己管理数据连接的生命期。</remarks>
        /// <param name="runningContext"></param>
        /// <param name="interceptor"></param>
        /// <returns></returns>
        IDao OpenDao(IRunningContext runningContext, IInterceptor interceptor);

        /// <summary>
        /// 打开一个默认的数据访问器
        /// </summary>
        /// <remarks>打开的数据访问器自己管理数据连接的生命期。</remarks>
        /// <param name="runningContext"></param>
        /// <param name="interceptor"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        IDao OpenDao(IRunningContext runningContext, IInterceptor interceptor, DaoOptions options);

        /// <summary>
        /// 打开一个数据库连接
        /// </summary>
        /// <returns></returns>
        IDbConnection OpenConnection();

        /// <summary>
        /// 关闭一个数据库连接
        /// </summary>
        /// <param name="connection">进行清理的 <see cref="IDbConnection"/>对象。</param>
        void CloseConnection(IDbConnection connection);
    }
}