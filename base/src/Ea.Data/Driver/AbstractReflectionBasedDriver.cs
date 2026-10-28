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

using Ea.Emit;
using System;
using System.Data;
using System.Reflection;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 使用反射查找数据驱动程序的数据库类型基类
    /// </summary>
    public abstract class AbstractReflectionBasedDriver : AbstractDriver
    {
        private readonly Type connectionType;
        private readonly Type commandType;

        /// <summary>
        /// 创建 <see cref="AbstractReflectionBasedDriver"/> 对象的新实例。
        /// </summary>
        /// <param name="driverAssemblyName">包含驱动程序的程序集名称</param>
        /// <param name="connectionTypeName">数据库连接对象名称</param>
        /// <param name="commandTypeName">数据库命令对象名称</param>
        protected AbstractReflectionBasedDriver(string driverAssemblyName, string connectionTypeName, string commandTypeName)
        {
            Assembly assembly = Assembly.Load(driverAssemblyName);
            connectionType = assembly.GetType(connectionTypeName);
            commandType = assembly.GetType(commandTypeName);
        }

        /// <summary>
        /// 建立一个 <see cref="IDbConnection"/> 对象。
        /// </summary>
        /// <returns></returns>
        public override IDbConnection CreateConnection()
        {
            return (IDbConnection)Activator.CreateInstance(connectionType);
        }

        /// <summary>
        /// 建立一个<see cref="IDbCommand"/>对象。
        /// </summary>
        /// <returns></returns>
        public override IDbCommand CreateCommand()
        {
            return (IDbCommand)Activator.CreateInstance(commandType);
        }
    }
}