using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class ConfigurationAccessor
    {
        static IConfiguration _configuration;
        static IDisposable disposable;
        static readonly ConcurrentDictionary<string, object> sections = new ConcurrentDictionary<string, object>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configuration"></param>
        public static void Initialize(IConfiguration configuration)
        {
            if (disposable != null)
            {
                disposable.Dispose();
            }

            _configuration = configuration;
            disposable = ChangeToken.OnChange(() => _configuration.GetReloadToken(), () => OnConfigurationChanged());
        }

        /// <summary>
        /// 
        /// </summary>
        private static void OnConfigurationChanged()
        {
            sections.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sectionName"></param>
        /// <returns></returns>
        public static T GetSection<T>(string sectionName) where T : new()
        {
            return (T)sections.GetOrAdd(sectionName, key =>
            {
                IConfigurationSection section = _configuration.GetSection(key);
                T t = section.Exists() ? section.Get<T>() : new T();
                if (t is IConfigurationInitialization configurationInitialization)
                {
                    configurationInitialization.EnsureInitialized(section);
                }
                return t;
            });
        }
    }
}
