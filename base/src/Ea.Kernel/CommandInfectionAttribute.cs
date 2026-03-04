using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 用于描述命令影响的服务类型的特征
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public sealed class CommandInfectionAttribute: Attribute
    {
        private readonly Type serviceType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serviceType"></param>
        public CommandInfectionAttribute(Type serviceType)
        {
            this.serviceType = serviceType;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type ServiceType
        {
            get { return serviceType; }
        }
    }
}
