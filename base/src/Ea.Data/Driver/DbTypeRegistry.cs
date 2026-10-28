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

using System;
using System.Collections.Generic;
using System.Data;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 数据库数据类型注册
    /// </summary>
    public sealed class DbTypeRegistry
    {
        private readonly Dictionary<DbType, DbTypeJudge> dbTypeJudges = new Dictionary<DbType, DbTypeJudge>();

        private readonly Dictionary<string, DbType> firstChoiceDbTypes = new Dictionary<string, DbType>();
        private readonly Dictionary<string, DriverDbType> firstChoiceDriverDbTypes = new Dictionary<string, DriverDbType>();

        /// <summary>
        /// 注册首选类型
        /// </summary>
        /// <param name="dbType"></param>
        /// <param name="driverDbType"></param>
        private void RegisterFirstChoice(DbType dbType, DriverDbType driverDbType)
        {
            if (!firstChoiceDbTypes.ContainsKey(driverDbType.Name))
            {
                firstChoiceDbTypes.Add(driverDbType.Name, dbType);
            }

            if (!firstChoiceDriverDbTypes.ContainsKey(driverDbType.Name))
            {
                firstChoiceDriverDbTypes.Add(driverDbType.Name, driverDbType);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbType"></param>
        /// <param name="driverDbType"></param>
        public void Register(DbType dbType, DriverDbType driverDbType)
        {
            if (!dbTypeJudges.ContainsKey(dbType))
            {
                dbTypeJudges.Add(dbType, new DbTypeFixedJudge(driverDbType));
            }

            RegisterFirstChoice(dbType, driverDbType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbType"></param>
        /// <param name="driverDbType"></param>
        /// <param name="maxLength"></param>
        public void RegisterLengthBased(DbType dbType, DriverDbType driverDbType, int maxLength)
        {
            DbTypeJudge judge;
            DbTypeLengthBasedJudge lengthBasedJudge;
            if (dbTypeJudges.TryGetValue(dbType, out judge))
            {
                lengthBasedJudge = (DbTypeLengthBasedJudge) judge;
            }
            else
            {
                lengthBasedJudge = new DbTypeLengthBasedJudge(dbType);
                dbTypeJudges.Add(dbType, lengthBasedJudge);
            }
            lengthBasedJudge.Register(driverDbType, maxLength);

            RegisterFirstChoice(dbType, driverDbType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbType"></param>
        /// <param name="driverDbType"></param>
        /// <param name="maxPercision"></param>
        public void RegisterPrecisionBased(DbType dbType, DriverDbType driverDbType, int maxPercision)
        {
            DbTypeJudge judge;
            DbTypePrecisionBasedJudge precisionBasedJudge;
            if (dbTypeJudges.TryGetValue(dbType, out judge))
            {
                precisionBasedJudge = (DbTypePrecisionBasedJudge) judge;
            }
            else
            {
                precisionBasedJudge = new DbTypePrecisionBasedJudge(dbType);
                dbTypeJudges.Add(dbType, precisionBasedJudge);
            }
            precisionBasedJudge.Register(driverDbType, maxPercision);

            RegisterFirstChoice(dbType, driverDbType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        internal DriverDbType GetDriverDbType(AbstractDriver driver, DataType dataType)
        {
            return dbTypeJudges[dataType.DbType].GetDriverDbType(driver, dataType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="driverDbType"></param>
        /// <returns></returns>
        internal DataType GetDataType(AbstractDriver driver, DriverDbType driverDbType)
        {
            DbType dbType = GetDbType(driverDbType);
            int length = driver.GetDataTypeLength(dbType, driverDbType.Length);
            return DataTypeFactory.Instance.Get(dbType, length, driverDbType.Precision, driverDbType.Scale);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driverDbType"></param>
        /// <returns></returns>
        private DbType GetDbType(DriverDbType driverDbType)
        {
            DbType dbType;
            if (firstChoiceDbTypes.TryGetValue(driverDbType.ToString(), out dbType))
            {
                return dbType;
            }

            if (firstChoiceDbTypes.TryGetValue(driverDbType.Name, out dbType))
            {
                return dbType;
            }

            throw new EaException(String.Format("Cannot find DbType by \"{0}\".", driverDbType));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public bool IsBlob(AbstractDriver driver, DataType dataType)
        {
            ArgumentValidation.CheckNull(nameof(dataType), dataType);
            return GetDriverDbType(driver, dataType).IsBlob;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driverDbTypeName"></param>
        /// <returns></returns>
        public bool IsBlob(string driverDbTypeName)
        {
            DriverDbType driverDbType;
            if (firstChoiceDriverDbTypes.TryGetValue(driverDbTypeName, out driverDbType))
            {
                return driverDbType.IsBlob;
            }
            return false;
        }
    }
}