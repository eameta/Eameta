// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
