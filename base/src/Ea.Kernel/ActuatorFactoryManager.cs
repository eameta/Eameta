using System;
using System.Collections.Generic;
using System.Text;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ActuatorFactoryManager
    {
        private readonly Dictionary<Type, IActuatorFactory> dictionary = new Dictionary<Type, IActuatorFactory>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private ActuatorFactoryManager(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            foreach (IActuatorFactory factory in kernel.Extension.CreateInstances<IActuatorFactory>())
            {
                try
                {
                    dictionary.Add(factory.Type, factory);
                }
                catch(ArgumentException ex)
                {
                    throw new ActuatorException(Formatter.String(Resources.Ex_Ea_ActuatorFactoryManager_ActuatorFactoryIsExisted, factory.GetType(), factory.Type), ex);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actuatorType"></param>
        /// <returns></returns>
        public IActuatorFactory Get(Type actuatorType)
        {
            ArgumentValidation.CheckNull("actuatorType", actuatorType);
            try
            {
                return dictionary[actuatorType];
            }
            catch(KeyNotFoundException ex)
            {
                throw new ActuatorException(Formatter.String(Resources.Ex_Ea_ActuatorFactoryManager_ActuatorFactoryNotFound, actuatorType), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actuatorType"></param>
        /// <returns></returns>
        internal IActuatorFactory InternalGet(Type actuatorType)
        {
#if DEBUG
            Debug.AssertIsNotNull(actuatorType);
#endif
            try
            {
                return dictionary[actuatorType];
            }
            catch (KeyNotFoundException ex)
            {
                throw new ActuatorException(Formatter.String(Resources.Ex_Ea_ActuatorFactoryManager_ActuatorFactoryNotFound, actuatorType), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static ActuatorFactoryManager GetManager(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            return kernel.ObjectPool.GetSingleton<ActuatorFactoryManager>(delegate { return new ActuatorFactoryManager(kernel); });
        }
    }
}
