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
using System.IO;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Meta;

namespace Ea.Deployment
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaPersistence : SqlitePersistence
    {
        private const string ENTITY_DATA_TEMPLATE =
            @"<?xml version=""1.0"" encoding=""utf-8"" ?>
<Entity Name=""{0}"" IdFieldName=""Id"" Sn=""{1}"" Writable=""1"" type-id=""0374d6290e3cd34e82883fb4ffb41fe2"">
    <Fields>
        <Field Name=""Id"" DataType=""Comb""/>
        <Field Name=""Entity"" DataType=""Int32"" />
        <Field Name=""DataId"" DataType=""Comb""/>
        <Field Name=""Content"" DataType=""String(2147483647)"" />
    </Fields>
</Entity>
";
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="baseDirectory"></param>
        public MetaPersistence(IRunningContext runningContext, string baseDirectory)
            : base(runningContext, GetEntities(runningContext.Kernel), false, true, Path.Combine(baseDirectory, $"{DeploymentPackage.FILE_NAME}.db3"))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static ICollection<Entity> GetEntities(Kernel kernel)
        {
            Entity @base = XmlUtil.Deserialize<Entity>(kernel, String.Format(AbstractMetaAccessObject.ENTITY_XML_TEMPLATE, MetaStoreType.Basic, 1));
            Entity special = XmlUtil.Deserialize<Entity>(kernel, String.Format(AbstractMetaAccessObject.ENTITY_XML_TEMPLATE, MetaStoreType.Special, 2));
            Entity implement = XmlUtil.Deserialize<Entity>(kernel, String.Format(AbstractMetaAccessObject.ENTITY_XML_TEMPLATE, MetaStoreType.Implement, 3));

            Entity @const = XmlUtil.Deserialize<Entity>(kernel, String.Format(ENTITY_DATA_TEMPLATE, ENTITY_CONST, 20));
            Entity initial = XmlUtil.Deserialize<Entity>(kernel, String.Format(ENTITY_DATA_TEMPLATE, ENTITY_INITIAL, 30));

            return new Entity[] { @base, special, implement, @const, initial };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="storeType"></param>
        /// <param name="metaItems"></param>
        public void Add(IRunningContext runningContext, MetaStoreType storeType, ICollection<MetaItem> metaItems)
        {
            using (IDao dao = OpenDao(runningContext))
            using (ITransaction transaction = dao.BeginTransaction())
            {
                Entity entity = dao.EntityConfigurator.Get(storeType.ToString());
                foreach (MetaItem metaItem in metaItems)
                {
                    Edata data = new Edata(entity);
                    data[AbstractMetaAccessObject.FIELD_ID] = metaItem.Id;
                    data[AbstractMetaAccessObject.FIELD_PATH] = metaItem.Path;
                    data[AbstractMetaAccessObject.FIELD_LCID] = metaItem.Lcid;
                    data[AbstractMetaAccessObject.FIELD_CONTENT] = metaItem.Content;
                    data[AbstractMetaAccessObject.FIELD_LENGTH] = metaItem.Length;
                    data[AbstractMetaAccessObject.FIELD_HASH] = metaItem.Hash;
                    data[AbstractMetaAccessObject.FIELD_VERSION] = metaItem.Version;
                    dao.Save(data);
                }
                transaction.Commit();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="storeType"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public List<MetaItem> List(IRunningContext runningContext, MetaStoreType storeType, ref PagingInfo pagingInfo)
        {
            List<MetaItem> metaItems = new List<MetaItem>();
            using (IDao dao = OpenDao(runningContext))
            {
                foreach (Edata data in Inquiry.List(dao.CreateCriteria(storeType.ToString(), true), ref pagingInfo))
                {
                    MetaItem metaItem = new MetaItem(storeType,
                                                                data.GetString(AbstractMetaAccessObject.FIELD_PATH),
                                                                data.Id,
                                                                data.GetInt32(AbstractMetaAccessObject.FIELD_LCID),
                                                                null,
                                                                data.GetString(AbstractMetaAccessObject.FIELD_HASH),
                                                                data.GetInt32(AbstractMetaAccessObject.FIELD_LENGTH),
                                                                data.GetInt64(AbstractMetaAccessObject.FIELD_VERSION));
                    metaItem.Content = data.GetString(AbstractMetaAccessObject.FIELD_CONTENT);
                    metaItems.Add(metaItem);
                }
            }
            return metaItems;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="storeType"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public List<MetaItem> GetChildren(IRunningContext runningContext, MetaStoreType storeType, string path)
        {
            List<MetaItem> metaItems = new List<MetaItem>();
            using (IDao dao = OpenDao(runningContext))
            {
                ICriteria criteria = dao.CreateCriteria(storeType.ToString(), true)
                    .Add(new LikeExpression(new VariableExpression(AbstractMetaAccessObject.FIELD_PATH), LikeMatchMode.Start, path + MetaUtil.PATH_SEPARATOR))
                    .Add(VariableExpression.Eq(AbstractMetaAccessObject.FIELD_LCID, 0));

                foreach (Edata data in criteria.List())
                {
                    MetaItem metaItem = new MetaItem(storeType,
                                                    data.GetString(AbstractMetaAccessObject.FIELD_PATH),
                                                    data.Id,
                                                    data.GetInt32(AbstractMetaAccessObject.FIELD_LCID),
                                                    null,
                                                    data.GetString(AbstractMetaAccessObject.FIELD_HASH),
                                                    data.GetInt32(AbstractMetaAccessObject.FIELD_LENGTH),
                                                    data.GetInt64(AbstractMetaAccessObject.FIELD_VERSION));
                    metaItem.Content = data.GetString(AbstractMetaAccessObject.FIELD_CONTENT);
                    metaItems.Add(metaItem);
                }
            }
            return metaItems;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataList"></param>
        public void AddConst(IRunningContext runningContext, List<Edata> dataList)
        {
            AddDataList(runningContext, ENTITY_CONST, dataList);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataList"></param>
        public void AddInitial(IRunningContext runningContext, List<Edata> dataList)
        {
            AddDataList(runningContext, ENTITY_INITIAL, dataList);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="dataList"></param>
        private void AddDataList(IRunningContext runningContext, string entityName, List<Edata> dataList)
        {
            using (IDao dao = OpenDao(runningContext))
            using (ITransaction transaction = dao.BeginTransaction())
            {
                Entity entity = dao.EntityConfigurator.Get(entityName);
                foreach (Edata raw in dataList)
                {
                    Edata data = new Edata(entity);
                    data.SetId(Comb.NewComb());
                    data[FIELD_DATA_ENTITY] = raw.EntitySn;
                    data[FIELD_DATA_DATA_ID] = raw.Id;
                    data[FIELD_DATA_CONTENT] = raw.ToKeyValueJson(runningContext.Kernel).ToJsonString();
                    dao.Save(data);
                }
                transaction.Commit();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public List<int> GetConstEntitySns(IRunningContext runningContext)
        {
            return GetDataEntitySns(runningContext, ENTITY_CONST);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public List<int> GetInitialEntitySns(IRunningContext runningContext)
        {
            return GetDataEntitySns(runningContext, ENTITY_INITIAL);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        private List<int> GetDataEntitySns(IRunningContext runningContext, string entityName)
        {
            using (IDao dao = OpenDao(runningContext))
            {
                return dao.CreateCriteria(entityName)
                    .AddGroupBy(new VariableExpression(FIELD_DATA_ENTITY))
                    .ExecuteScalars<int>(new VariableExpression(FIELD_DATA_ENTITY), false);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entitySn"></param>
        /// <returns></returns>
        public List<string> GetConstContents(IRunningContext runningContext, int entitySn)
        {
            return GetDataContents(runningContext, ENTITY_CONST, entitySn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entitySn"></param>
        /// <returns></returns>
        public List<string> GetInitialContents(IRunningContext runningContext, int entitySn)
        {
            return GetDataContents(runningContext, ENTITY_INITIAL, entitySn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="entitySn"></param>
        /// <returns></returns>
        private List<string> GetDataContents(IRunningContext runningContext, string entityName, int entitySn)
        {
            List<string> contents = new List<string>();
            using (IDao dao = OpenDao(runningContext))
            {
                foreach(Edata data in dao.CreateCriteria(entityName, true)
                    .Add(VariableExpression.Eq(FIELD_DATA_ENTITY, entitySn))
                    .List())
                {
                    contents.Add(data.GetString(FIELD_DATA_CONTENT));
                }
            }
            return contents;
        }


        /// <summary>
        /// 
        /// </summary>
        private const string ENTITY_CONST = "Const";
        /// <summary>
        /// 
        /// </summary>
        private const string ENTITY_INITIAL = "Initial";

        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_DATA_ENTITY = "Entity";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_DATA_DATA_ID = "DataId";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_DATA_CONTENT = "Content";

    }
}
