using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CustomProviderManager
    {
        private readonly Dictionary<Type, CustomProvider> typeProviders;
        private readonly Dictionary<string, Dictionary<CustomItemRange, CustomProvider>> pathRangeProviders;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal CustomProviderManager(Kernel kernel)
        {
            typeProviders = new Dictionary<Type, CustomProvider>();
            pathRangeProviders = new Dictionary<string, Dictionary<CustomItemRange, CustomProvider>>();

            foreach(CustomProvider provider in kernel.Extension.CreateInstances<CustomProvider>())
            {
                typeProviders.Add(provider.Type, provider);
                CUtil.EnsureGet<string, Dictionary<CustomItemRange, CustomProvider>>(pathRangeProviders, provider.BasePath)
                    .Add(provider.ItemRange, provider);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<CustomProvider> Providers
        {
            get { return typeProviders.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customType"></param>
        /// <returns></returns>
        public CustomProvider GetProvider(Type customType)
        {
            ArgumentValidation.CheckNull(nameof(customType), customType);

            Type currentCustomType = customType;
            do
            {
                CustomProvider provider;
                if (typeProviders.TryGetValue(currentCustomType, out provider))
                {
                    return provider;
                }
                currentCustomType = currentCustomType.BaseType;
            } while (currentCustomType != null && currentCustomType != typeof(object));

            throw new EaException(string.Format("Cannot find CustomProvider by custom type \"{0}\".", customType));
        }
    }
}
