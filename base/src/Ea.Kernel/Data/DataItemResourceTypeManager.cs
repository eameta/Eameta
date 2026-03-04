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
