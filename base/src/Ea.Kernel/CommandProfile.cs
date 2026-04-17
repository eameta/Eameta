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
