using Ea.Expressive;
using Ea.Extensive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EnumIconTypeRegister
    {
        private readonly IList<Type> list;
        private readonly Dictionary<string, Type> typeNames = new Dictionary<string, Type>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private EnumIconTypeRegister(Kernel kernel)
        {
            Expression expression = ExtensionExpression.AttributeEnum(typeof(IconAttribute), false);
            list = kernel.Extension.Get(AddinTypes.Web, expression).Types;
            foreach (Type type in list)
            {
                typeNames.Add(Plain.Serialize(type), type);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeName"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool TryGet(string typeName, out Type type)
        {
            return typeNames.TryGetValue(typeName, out type);
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<Type> Types
        {
            get { return list; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static EnumIconTypeRegister GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<EnumIconTypeRegister>(() => new EnumIconTypeRegister(kernel));
        }
    }
}
