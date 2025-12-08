using System.Xml;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FileStoringConfigurationSection
    {
        /// <summary>
        /// 
        /// </summary>
        private const string SECTION_NAME = "Ea.FileStoring";

        /// <summary>
        /// 
        /// </summary>
        public const string DEFAULT_DIRECTORY = @"../files";

        /// <summary>
        /// 
        /// </summary>
        public FileStoringConfigurationSection()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        public FileStoringConfigurationSection(XmlNode xmlNode)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            Directory = XmlUtil.ReadAttr(xmlNode, nameof(Directory), DEFAULT_DIRECTORY);
        }

        /// <summary>
        /// �洢Ŀ¼
        /// </summary>
        public string Directory
        {
            get;
            set;
        } = DEFAULT_DIRECTORY;

        /// <summary>
        /// 
        /// </summary>
        public static FileStoringConfigurationSection GetCurrent()
        {
            return ConfigurationAccessor.GetSection<FileStoringConfigurationSection>(SECTION_NAME);
        }
    }
}