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