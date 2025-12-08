using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BfieldFormatterRegister
    {
        private Dictionary<Type, Dictionary<Type, IBfieldFormatter>> map = new Dictionary<Type, Dictionary<Type, IBfieldFormatter>>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private BfieldFormatterRegister(Kernel kernel)
        {
            foreach(IBfieldFormatter formatter in kernel.Extension.CreateInstances<IBfieldFormatter>())
            {
                Dictionary<Type, IBfieldFormatter> formatters;
                if (!map.TryGetValue(formatter.MediaType, out formatters))
                {
                    map.Add(formatter.MediaType, formatters = new Dictionary<Type, IBfieldFormatter>());
                }
                formatters.Add(formatter.BfieldType, formatter);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mediaType"></param>
        /// <param name="bfieldType"></param>
        /// <param name="formatter"></param>
        /// <returns></returns>
        public bool TryGet(Type mediaType, Type bfieldType, out IBfieldFormatter formatter)
        {
            ArgumentValidation.CheckNull("mediaType", mediaType);
            ArgumentValidation.CheckNull("bfieldType", bfieldType);

            Dictionary<Type, IBfieldFormatter> formatters;
            if (!map.TryGetValue(mediaType, out formatters))
            {
                formatter = null;
                return false;
            }

            Type currentBfieldType = bfieldType;
            do
            {
                if (formatters.TryGetValue(currentBfieldType, out formatter))
                {
                    return true;
                }
                currentBfieldType = currentBfieldType.BaseType;
            } while (currentBfieldType != null && typeof(Bfield).IsAssignableFrom(currentBfieldType));

            return false;
        }

        /// <summary>
        /// 获取<see cref="BfieldFormatterRegister"/> 实例
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static BfieldFormatterRegister GetCurrent(Kernel kernel)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            return kernel.ObjectPool.GetSingleton<BfieldFormatterRegister>(delegate { return new BfieldFormatterRegister(kernel); });
        }
    }
}
