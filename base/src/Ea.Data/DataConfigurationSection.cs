using Ea.Data.Properties;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataConfigurationSection
    {
        /// <summary>
        /// 
        /// </summary>
        public const string CONFIGURATION_SECTION = "Ea.Data";

        /// <summary>
        /// 
        /// </summary>
        public DataConfigurationSection()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="connectionString"></param>
        public DataConfigurationSection(DatabaseType type, DatabaseConnectionString connectionString)
        {
            Type = type;
            ConnectionString = connectionString;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        public DataConfigurationSection(XmlNode xmlNode)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);

            string typeString = XmlUtil.ReadAttr(xmlNode, nameof(Type));
            if (!string.IsNullOrEmpty(typeString))
            {
                Type = (DatabaseType)Enum.Parse(typeof(DatabaseType), typeString);
            }

            XmlNode connectionStringNode = xmlNode.SelectSingleNode(nameof(ConnectionString));
            ConnectionString = new DatabaseConnectionString(connectionStringNode);

            // 从配置载入的是主数据库
            IsMain = true;
        }

        /// <summary>
        /// 是否是主数据库
        /// </summary>
        public bool IsMain
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DatabaseType Type
        {
            get;
            set;
        }

        /// <summary>
        /// 连接字符串
        /// </summary>
        public DatabaseConnectionString ConnectionString
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public static DataConfigurationSection GetCurrent()
        {
            try
            {
                return ConfigurationAccessor.GetSection<DataConfigurationSection>(CONFIGURATION_SECTION)
                    ?? throw new KernelErrorException(Resources.Ex_Ea_Data_ConfigurationSectionHandler_ConfigurationError, KernelErrorType.DbConnNull);
            }
            catch (Exception ex)
            {
                throw new KernelErrorException(Resources.Ex_Ea_Data_ConfigurationSectionHandler_ConfigurationError, KernelErrorType.DbConnNull, ex);
            }
        }
    }
}
