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

using Ea.Extensive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataItemResourceTypeManager
    {
        private readonly Dictionary<Type, object> typeMap = new Dictionary<Type, object>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private DataItemResourceTypeManager(Kernel kernel)
        {
            // 注册基本类型
            foreach(DataType dataType in kernel.Extension.CreateInstances<DataType>())
            {
                typeMap.Add(dataType.NetType, dataType);
            }
            // 注册补充类型
            foreach (Type type in kernel.Extension.Get(ExtensionExpression.AttributeConcreteClass(typeof(object), typeof(DataItemResourceAttribute), false)).Types)
            {
                typeMap[type] = type;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<Type> GetTypes()
        {
            return typeMap.Keys;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public string GetDisplayName(IRunningContext runningContext, Type type)
        {
            if (typeMap.TryGetValue(type, out object more))
            {
                if (more is DataType dataType)
                {
                    return $"{runningContext.GetString(dataType.GetType())}({dataType.NetType.Name})";
                }
                else
                {
                    return $"{runningContext.GetString(type)}({type.Name})";
                }
            }
            return runningContext.GetString(type) ?? type.Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static DataItemResourceTypeManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<DataItemResourceTypeManager>(() => new(kernel));
        }
    }
}
