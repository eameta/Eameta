using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 命令剖析，分析命令对服务的影响关系等等
    /// </summary>
    public sealed class CommandProfile
    {
        private readonly Type type;
        private readonly IList<Type> infectedServiceTypes;

        /// <summary>
        /// 
        /// </summary>
        internal static readonly CommandProfile Empty = new CommandProfile(typeof (ICommand));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        internal CommandProfile(Type type)
        {
            Debug.Assert(type != null);
            this.type = type;

            infectedServiceTypes = ParseInfectedServiceTypes(type).AsReadOnly();
        }

        /// <summary>
        /// 分析出受命令影响的所有服务的类型
        /// </summary>
        /// <param name="commandType"></param>
        /// <returns></returns>
        private static List<Type> ParseInfectedServiceTypes(Type commandType)
        {
            object[] attrs = commandType.GetCustomAttributes(typeof (CommandInfectionAttribute), true);
            List<Type> serviceTypes = new List<Type>(attrs.Length);
            foreach (CommandInfectionAttribute attr in attrs)
            {
                serviceTypes.Add(attr.ServiceType);
            }
            return CUtil.Unique(serviceTypes);
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<Type> InfectedServiceTypes
        {
            get { return infectedServiceTypes; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static CommandProfileManager GetManager(Kernel kernel)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            return kernel.ObjectPool.GetSingleton<CommandProfileManager>(delegate { return new CommandProfileManager(kernel); });
        }
    }
}
