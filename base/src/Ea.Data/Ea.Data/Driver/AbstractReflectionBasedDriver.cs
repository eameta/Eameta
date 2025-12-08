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