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

using Ea.Data.Engine;
using Ea.Data.Primitive;
using Ea.Data.Schema;
using Ea.Data.SqlCommand;
using System;
using System.Collections.Generic;
using System.Data;

namespace Ea.Data.Driver
{
    /// <summary>
    /// OpenGauss数据库驱动
    /// </summary>
    internal sealed class OpenGaussDriver : AbstractPostgreSqlDriver
    {
        /// <summary>
        /// 创建 <see cref="OpenGaussDriver"/> 对象的新实例。
        /// </summary>
        internal OpenGaussDriver(): base("OpenGauss.NET", "OpenGauss.NET.OpenGaussConnection", "OpenGauss.NET.OpenGaussCommand")
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override DatabaseType DatabaseType => DatabaseType.OpenGauss;

        #region 索引

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        protected override bool IsSupportIndexInclude(IDao dao)
        {
            return true;
        }

        #endregion

        #region 版本

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        protected override string QueryDbVersionStringImpl(IDao dao)
        {
            Batcher batcher = ((DaoImpl)dao).Batcher;
            IDbCommand command = batcher.PrepareCommand("SELECT version();");
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                if (reader.Read())
                {
                    return reader.GetString(0);
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }

            throw new QueryException("Cannot query version.");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="versionString"></param>
        /// <returns></returns>
        protected override Version ParseDbVersionString(string versionString)
        {
            string nameVersion = versionString.Substring(0, versionString.IndexOf(')')).Trim();
            string[] parts = nameVersion.Split(' ');
            if (parts.Length >= 2)
            {
                return Version.Parse(parts[1].Trim());
            }
            throw new QueryException($"Fail to parse database version: {versionString}.");
        }

        #endregion
    }
}