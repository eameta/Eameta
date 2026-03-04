using System;
using System.Collections.Generic;
using Ea.Data.SqlCommand;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 实体载入工具
    /// </summary>
    internal sealed class EntityLoader : AbstractEntityLoader
    {
        private readonly DataType idDataType;
        private readonly ResultDistribution distribution;

        /// <summary>
        /// 创建 <see cref="EntityLoader"/> 对象的新实例。
        /// </summary>
        /// <param name="factoryImpl">数据访问工厂</param>
        /// <param name="persister">数据实体持久化器</param>
        public EntityLoader(DaoFactoryImpl factoryImpl, EntityPersister persister)
            : this(factoryImpl, persister, persister.IdColumnName, persister.IdField.DataType)
        {
        }

        /// <summary>
        /// 创建 <see cref="EntityLoader"/> 对象的新实例。
        /// </summary>
        /// <param name="factoryImpl">数据访问工厂</param>
        /// <param name="persister">数据实体持久化器</param>
        /// <param name="idColumnName">唯一标识列名称</param>
        /// <param name="idDataType">唯一标识列数据类型</param>
        public EntityLoader(DaoFactoryImpl factoryImpl, EntityPersister persister, string idColumnName, DataType idDataType)
            : base(factoryImpl, persister)
        {
            this.idDataType = idDataType;

            if (!String.IsNullOrEmpty(idColumnName) && idDataType != null)
            {
                distribution = new ResultDistribution();

                foreach (EntityField field in persister.Fields)
                {
                    distribution.Add(new ResultEntityFieldDistribution(Driver, field, PrimaryTableAlias, String.Format("f{0}", field.Index)));
                }

                SqlString whereSqlString = BuildSqlStringOfWhere(PrimaryTableAlias, idColumnName, idDataType).ToSqlString();
                RenderStatement(null, distribution.ToSqlString(factoryImpl, new SqlOptions(false)), whereSqlString, null, null, null, false, SqlOptions.Empty, false, null);
            }
        }

        /// <summary>
        /// 载入指定标识的数据
        /// </summary>
        /// <param name="daoImpl">数据访问对象</param>
        /// <param name="id">数据标识</param>
        /// <returns></returns>
        public Edata Load(DaoImpl daoImpl, Comb id)
        {
            Kernel kernel = daoImpl.RunningContext.Kernel;
            DataKey dataKey = new DataKey(Persister.Entity.Sn, id);
            Caching.EdataCacheVisitor cache = daoImpl.Cache.Edata;

            Edata data;
            if (cache.TryGet(dataKey, out data))
            {
                return data;
            }

            List<Edata> list = InnerList(daoImpl, null, new QueryParameters(new DataType[] {idDataType}, new object[] {id}), distribution);

            if (list.Count == 1)
            {
                data = list[0];
                cache.Set(daoImpl.Transaction, data);
                return data;
            }
            if (list.Count == 0)
            {
                return null;
            }

            throw new QueryException(String.Format("数据不唯一，标识为“{0}.{1}”。", Persister.Entity.Name, id));
        }
    }
}