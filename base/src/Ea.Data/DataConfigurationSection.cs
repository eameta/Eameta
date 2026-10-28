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
using System.Text.Json.Nodes;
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
        /// <param name="jsonRoot"></param>
        public DataConfigurationSection(JsonNode jsonRoot)
        {
            ArgumentValidation.CheckNull(nameof(jsonRoot), jsonRoot);

            string typeString = jsonRoot[nameof(Type)].GetValue<string>();
            if (!string.IsNullOrEmpty(typeString))
            {
                Type = (DatabaseType)Enum.Parse(typeof(DatabaseType), typeString);
            }

            JsonObject connectionStringNode = jsonRoot[nameof(ConnectionString)].AsObject();
            ConnectionString = new DatabaseConnectionString(connectionStringNode);

            JsonObject jsonObjectRoot = jsonRoot.AsObject();
            SkipSchemaSynchronization = jsonObjectRoot.ContainsKey(nameof(SkipSchemaSynchronization))
                && jsonObjectRoot[nameof(SkipSchemaSynchronization)].GetValue<bool>();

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
        /// 跳过数据架构同步。为真时启动期的数据架构同步（业务实体表与定制表）不再执行，
        /// 便于在数据库相关元数据有错误时进入平台修复元数据。默认为假。
        /// </summary>
        public bool SkipSchemaSynchronization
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
