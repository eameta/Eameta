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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Properties;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CustomAccessObject : IDisposable
    {
        private const string DEFAULT_ENTITY_NAME = "___customization";
        private const string ENTITY_XML_TEMPLATE = @"<?xml version=""1.0"" encoding=""utf-8"" ?>
<Entity Name=""{0}"" IdFieldName=""Id"" Sn=""1"" TokenFieldName=""Path"" Writable=""1"" type-id=""0374d6290e3cd34e82883fb4ffb41fe2"">
    <Fields>
        <Field Name=""Id"" DataType=""Comb""/>
        <Field Name=""Path"" DataType=""String(500)"" length=""500""/>
        <Field Name=""Short"" DataType=""String(999)"" />
        <Field Name=""Long"" DataType=""String(2147483647)"" />
        <Field Name=""LongLength"" DataType=""Int32"" />
        <Field Name=""Hash"" DataType=""String(32)"" />
        <Field Name=""Version"" DataType=""Int64"" />
    </Fields>
</Entity>
";
        private readonly EntityConfigurator entityConfigurator;
        private readonly IDao dao;
        private bool isDisposed;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        internal CustomAccessObject(IRunningContext runningContext, DataConfigurationSection configurationSection)
        {
            entityConfigurator = CreateConfigurator(runningContext, configurationSection);
            dao = entityConfigurator.DaoFactory.OpenDao(runningContext, null, new DaoOptions(false));
        }

        #region 架构相关

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        /// <returns></returns>
        private static EntityConfigurator CreateConfigurator(IRunningContext runningContext, DataConfigurationSection configurationSection)
        {
            Entity entity = XmlUtil.Deserialize<Entity>(runningContext.Kernel, String.Format(ENTITY_XML_TEMPLATE, DEFAULT_ENTITY_NAME));
            EntityConfigurator entityConfigurator = new EntityConfigurator(runningContext, configurationSection, new Entity[] { entity }, false, false);
            return entityConfigurator;
        }

        /// <summary>
        /// 同步数据架构
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurationSection"></param>
        internal static void SynchronizeSchema(IRunningContext runningContext, DataConfigurationSection configurationSection)
        {
            EntityConfigurator entityConfigurator = CreateConfigurator(runningContext, configurationSection);
            entityConfigurator.SynchronizeSchema(runningContext, null, true);
        }

        #endregion

        /// <summary>
        /// 开始事务
        /// </summary>
        /// <param name="isolationLevel"></param>
        /// <returns></returns>
        public ITransaction BeginTransaction(IsolationLevel isolationLevel)
        {
            return dao.BeginTransaction(dao.EntityConfigurator.DaoFactory.Driver.GetSupportableIsolationLevel(isolationLevel));
        }

        #region 获取单个

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="userKey"></param>
        /// <returns></returns>
        public CustomItem Get(string path, DataKey userKey)
        {
            ArgumentValidation.CheckNull(nameof(path), path);
            Edata data = dao.CreateCriteria(DEFAULT_ENTITY_NAME, true)
                .Add(VariableExpression.Eq(FIELD_PATH, path))
                .UniqueResult();
            if (data == null)
            {
                throw new CustomException(string.Format("Cannot get CustomItem by path: {0}.", path));
            }
            CustomItem item = ToItem(data);
            return item;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="userKey"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(string path, DataKey userKey, out CustomItem item)
        {
            ArgumentValidation.CheckNull(nameof(path), path);
            Edata data = dao.CreateCriteria(DEFAULT_ENTITY_NAME, true)
                .Add(VariableExpression.Eq(FIELD_PATH, path))
                .UniqueResult();
            if (data == null)
            {
                item = null;
                return false;
            }

            item = ToItem(data);
            return true;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private static CustomItem ToItem(Edata data)
        {
            string path = data.GetString(FIELD_PATH);
            int longLength = data.GetInt32(FIELD_LONG_LENGTH);
            string hash = data.GetString(FIELD_HASH);
            long version = data.GetInt64(FIELD_VERSION);
            CustomItem customItem = new CustomItem(path, data.Id, hash, longLength, version);
            if (longLength > 0)
            {
                customItem.Content = data.GetString(FIELD_LONG);
            }
            else
            {
                customItem.Content = data.GetString(FIELD_SHORT);
            }
            return customItem;
        }

        #region 批量获取

        /// <summary>
        /// 批量获取
        /// </summary>
        /// <param name="path"></param>
        /// <param name="itemRange"></param>
        /// <returns></returns>
        public List<CustomItem> List(string path, CustomItemRange itemRange)
        {
            ArgumentValidation.CheckNull(nameof(path), path);

            ICriteria criteria = dao.CreateCriteria(DEFAULT_ENTITY_NAME, true);

            switch (itemRange)
            {
                case CustomItemRange.Self:
                    criteria.Add(VariableExpression.Eq(FIELD_PATH, path));
                    break;

                case CustomItemRange.Children:
                    criteria.Add(new LikeExpression(FIELD_PATH, LikeMatchMode.Start, path + MetaUtil.PATH_SEPARATOR));
                    break;

                default:
                    throw new NotSupportedException();
            }

            List<CustomItem> results = new List<CustomItem>();
            foreach (Edata data in criteria.List())
            {
                results.Add(ToItem(data));
            }

            return results;
        }

        /// <summary>
        /// 批量获取
        /// </summary>
        /// <param name="path"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public List<CustomItem> List(string path, ref PagingInfo pagingInfo)
        {
            ICriteria criteria = dao.CreateCriteria(DEFAULT_ENTITY_NAME, true);
            if (!String.IsNullOrWhiteSpace(path))
            {
                criteria.Add(new LikeExpression(FIELD_PATH, LikeMatchMode.Any, path));
            }
            criteria.AddOrder(Order.Asc(FIELD_PATH));
            List<Edata> dataList = Inquiry.List(criteria, ref pagingInfo);
            List<CustomItem> results = new List<CustomItem>(dataList.Count);
            foreach(Edata data in dataList)
            {
                results.Add(ToItem(data));
            }
            return results;
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        private static void Check(CustomItem item)
        {
            if (String.IsNullOrEmpty(item.Path))
            {
                throw new ArgumentNullException("item.Path");
            }
        }

        /// <summary>
        /// 设置配置数据项（修改或新增）
        /// </summary>
        /// <param name="item"></param>
        public void Set(CustomItem item)
        {
            ArgumentValidation.CheckNull(nameof(item), item);
            Check(item);
            InnerSet(item);
        }

        /// <summary>
        /// 删除指定路径下的符合要求的所有配置数据
        /// </summary>
        /// <param name="localPath"></param>
        public void Delete(string localPath)
        {
            ArgumentValidation.CheckNull(nameof(localPath), localPath);
            InnerDelete(localPath);
        }

        #region 内部使用的新增或写入元数据

        /// <summary>
        /// 内部使用的新增或写入元数据
        /// </summary>
        /// <param name="item"></param>
        private void InnerSet(CustomItem item)
        {
            // 先尝试使用修改，不成功时再使用新增

            // 先尝试使用路径来更新
            ICriteria updateCriteria = dao.CreateCriteria(DEFAULT_ENTITY_NAME, true)
                .Add(VariableExpression.Eq(FIELD_PATH, item.Path));

            string @short;
            string @long;
            int longLength;
            if (item.Length > StringType.UNDER_LOB_MAX)
            {
                // 长文本
                @short = string.Empty;
                @long = item.Content;
                longLength = item.Length;
            }
            else
            {
                // 短文本
                @short = item.Content;
                @long = null;
                longLength = 0;
            }
            int result = dao.Update(new string[] { FIELD_SHORT, FIELD_LONG, FIELD_LONG_LENGTH, FIELD_HASH, FIELD_VERSION },
                                            updateCriteria
                                                .AddSelect(new StringExpression(@short))
                                                .AddSelect(@long == null ? NullExpression.Instance: new StringExpression(@long))
                                                .AddSelect(new Int32Expression(longLength))
                                                .AddSelect(new StringExpression(item.Hash))
                                                .AddSelect(new Int64Expression(DateTimeUtil.PreciseNow().Ticks)));
            if (result == 1)
            {
                // 修改的情况下只需要刷新缓存的Hash值，因为标识和路径都没有发生变化
                return;
            }

            if (result > 1)
            {
                throw new CustomException(String.Format(Resources.Ex_Ea_Configuration_ConfigurationAccessObject_UpdateUnexpected, item.Path, result));
            }

            // 影响记录数为零，则处理为新增
            Edata data = ToEdata(item);
            data[FIELD_VERSION] = DateTimeUtil.PreciseNow().Ticks;
            data.Status = DataStatus.New;
            dao.Save(data);
        }

        #endregion

        /// <summary>
        /// 删除指定路径下的符合要求的所有元数据（包括附属资源）
        /// </summary>
        /// <param name="path"></param>
        private void InnerDelete(string path)
        {
            dao.CreateCriteria(DEFAULT_ENTITY_NAME)
                .Add(VariableExpression.Eq(FIELD_PATH, path))
                .Delete();
        }

        /// <summary>
        /// 转换 <see cref="CustomItem"/> 为 <see cref="Edata"/>
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private Edata ToEdata(CustomItem item)
        {
            Edata data = new Edata(entityConfigurator.Get(DEFAULT_ENTITY_NAME));
            data.SetId(item.Id != Comb.Empty ? item.Id : Comb.NewComb());
            SetValue(item, data);
            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private static void SetValue(CustomItem item, Edata data)
        {
            data[FIELD_PATH] = item.Path;
            if (item.Length > StringType.UNDER_LOB_MAX)
            {
                // 长文本
                data[FIELD_SHORT] = string.Empty;
                data[FIELD_LONG] = item.Content;
                data[FIELD_LONG_LENGTH] = item.Content.Length;
            }
            else
            {
                // 短文本
                data[FIELD_SHORT] = item.Content;
                data[FIELD_LONG] = null;
                data[FIELD_LONG_LENGTH] = 0;
            }
            data[FIELD_HASH] = item.Hash;
        }

        #region 释放非托管资源

        /// <summary>
        /// 
        /// </summary>
        ~CustomAccessObject()
        {
            Dispose(false);
        }

        /// <summary>
        /// 执行与释放或重置非托管资源相关的应用程序定义的任务。
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (!isDisposed)
            {
                if (disposing)
                {
                    if (dao != null)
                    {
                        dao.Dispose();
                    }
                }
                isDisposed = true;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_ID = "Id";
        /// <summary>
        /// 路径
        /// </summary>
        public const string FIELD_PATH = "Path";
        /// <summary>
        /// 短内容（优先用短内容，存不下的时才使用长内容，并设置长度）
        /// </summary>
        public const string FIELD_SHORT = "Short";
        /// <summary>
        /// 长内容
        /// </summary>
        public const string FIELD_LONG = "Long";
        /// <summary>
        /// 长内容长度
        /// </summary>
        public const string FIELD_LONG_LENGTH = "LongLength";
        /// <summary>
        /// 根据内容计算的Hash值
        /// </summary>
        public const string FIELD_HASH = "Hash";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_VERSION = "Version";
    }
}
