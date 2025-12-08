using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SystemParameterManager
    {
        private readonly Dictionary<string, IParameter> nameDictionary = new Dictionary<string, IParameter>();
        private readonly Dictionary<string, IParameter> friendlyNameDictionary = new Dictionary<string, IParameter>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private SystemParameterManager(Kernel kernel)
        {
            foreach(AbstractSystemParameter parameter in kernel.Extension.CreateInstances<AbstractSystemParameter>())
            {
                try
                {
                    parameter.InternalInitialize(kernel);
                    nameDictionary.Add(parameter.Name, parameter);
                    if (!string.IsNullOrEmpty(parameter.FriendlyName))
                    {
                        friendlyNameDictionary.Add(parameter.FriendlyName, parameter);
                    }
                }
                catch(Exception ex)
                {
                    throw new CodeException(string.Format("Fail to add system parameter: {0} with name {1}.", parameter.GetType().FullName, parameter.Name), ex);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool TryGet(string name, out IParameter parameter)
        {
            ArgumentValidation.CheckNull("name", name);
            return nameDictionary.TryGetValue(name, out parameter) || friendlyNameDictionary.TryGetValue(name, out parameter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Contains(string name)
        {
            ArgumentValidation.CheckNull("name", name);
            return nameDictionary.ContainsKey(name) || friendlyNameDictionary.ContainsKey(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<IParameter> GetAll()
        {
            return nameDictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<IParameter> GetEnumerator()
        {
            return nameDictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static SystemParameterManager GetManager(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<SystemParameterManager>(delegate { return new SystemParameterManager(kernel); });
        }

    }
}
