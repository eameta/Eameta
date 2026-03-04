using System;
using System.IO;
using Ea.Meta;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class StartupSettingsManager
    {
        private const string DIRECTORY = "StartupSettings";
        internal const string META_PATH_ROOT = "StartupSettings";

        private readonly Kernel kernel;
        private readonly string directory;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal StartupSettingsManager(Kernel kernel)
        {
            this.kernel = kernel;

            directory = Path.Combine(kernel.Properties.EraConfigAddinsDirectory, DIRECTORY);
            DirectoryInfo directoryInfo = new DirectoryInfo(directory);
            if (!directoryInfo.Exists)
            {
                directoryInfo.Create();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal string Directory
        {
            get { return directory; }
        }

        /// <summary>
        /// 从文件中读取插件设置
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public IStartupSettings Read(Type type)
        {
            return LoadFile(type) ?? kernel.CreateInstance<IStartupSettings>(type);
        }

        /// <summary>
        /// 从文件中读取插件设置
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Read<T>() where T : IStartupSettings, new()
        {
            Type type = typeof (T);
            return (T) (LoadFile(type) ?? new T());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addinSettingsType"></param>
        /// <returns></returns>
        private IStartupSettings LoadFile(Type addinSettingsType)
        {
            string fileName = Path.Combine(directory, Plain.Serialize(kernel.GetTypeId(addinSettingsType)));
            if (File.Exists(fileName))
            {
                string xml = File.ReadAllText(fileName);
                return XmlUtil.Deserialize<IStartupSettings>(kernel, xml);
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="startupSettings"></param>
        /// <returns></returns>
        public static ICommand CreateSetCommand(IRunningContext runningContext, IStartupSettings startupSettings)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("startupSettings", startupSettings);

            Kernel kernel = runningContext.Kernel;

            MetaItem metaItem = new MetaItem(kernel.Properties.License.CurrentStoreType,
                                                        MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(kernel.GetTypeId(startupSettings.GetType()))));
            metaItem.Content = XmlUtil.Serialize(kernel, startupSettings);
            return MetaUtil.CreateSetCommand(runningContext, metaItem);
        }
    }
}