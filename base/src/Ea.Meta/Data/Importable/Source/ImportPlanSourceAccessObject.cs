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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Data;

namespace Ea.Data.Importable.Source
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ImportPlanSourceAccessObject : IDisposable
    {
        private readonly ImportPlanSourcePersistence persistence;
        private readonly Importion importion;
        private readonly IDao dao;
        private int numberCounter;
        private readonly ImportPlan importPlan;

        private bool isDisposed;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="importion"></param>
        public ImportPlanSourceAccessObject(IRunningContext runningContext, Importion importion)
        {
            this.importion = importion;
            importPlan = importion.Plan;
            persistence = new ImportPlanSourcePersistence(runningContext, importPlan, importion.GetIntermediateDataFilePath(), false);
            dao = persistence.OpenDao(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        internal ITransaction BeginTransaction(IsolationLevel level)
        {
            return dao.BeginTransaction(IsolationLevel.Unspecified);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataSchema"></param>
        /// <param name="reader"></param>
        public void AddData(Kernel kernel, DataTable dataSchema, IDataReader reader)
        {
            AddData(kernel, dataSchema, reader, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="dataSchema"></param>
        /// <param name="reader"></param>
        /// <param name="sheetIndex">来源工作簿序号（从0开始）</param>
        public void AddData(Kernel kernel, DataTable dataSchema, IDataReader reader, int sheetIndex)
        {
            AddData(kernel, dataSchema, delegate (int index) { return reader[index]; }, sheetIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="dataSchema"></param>
        /// <param name="readHandler"></param>
        public void AddData(Kernel kernel, DataTable dataSchema, Func<int, object> readHandler)
        {
            AddData(kernel, dataSchema, readHandler, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="dataSchema"></param>
        /// <param name="readHandler"></param>
        /// <param name="sheetIndex">来源工作簿序号（从0开始）</param>
        public void AddData(Kernel kernel, DataTable dataSchema, Func<int, object> readHandler, int sheetIndex)
        {
            Edata data = new Edata(dao.EntityConfigurator.Get(ImportPlanSource.ENTITY));
            data[ImportPlanSource.FIELD_SHEET] = sheetIndex;

            List<ImportPlanSourceItem> dynamicItems = new List<ImportPlanSourceItem>();
            foreach (ImportPlanSourceItem item in importPlan.Source.Items)
            {
                ImportionSourceItem importionSourceItem;
                if (!importion.TryGetImportionSourceItem(item.Name, out importionSourceItem))
                {
                    continue;
                }

                if (item.IsDynamic)
                {
                    // 动态列之后处理，因为涉及到列转行的问题
                    dynamicItems.Add(item);
                    continue;
                }

                // 普通列
                data[item.IdentityName] = item.ProcessValue(kernel, readHandler(importionSourceItem.Index));
            }

            // 动态列
            foreach (ImportPlanSourceItem item in dynamicItems)
            {
                ImportionSourceItem importionSourceItem;
                if (!importion.TryGetImportionSourceItem(item.Name, out importionSourceItem))
                {
                    continue;
                }

                for (int i = 0; i < importionSourceItem.Colspan; i++)
                {
                    int index = i + importionSourceItem.Index;
                    Edata colToRowData = data.Clone();
                    colToRowData[item.IdentityName] = item.ProcessValue(kernel, readHandler(index));
                    colToRowData[item.DynamicTitleIdentityName] = dataSchema.Columns[index].ColumnName;
                    Save(colToRowData, ref numberCounter);
                }
            }

            Save(data, ref numberCounter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="numberCounter"></param>
        private void Save(Edata data, ref int numberCounter)
        {
            // 跳过空数据
            if (!data.IsUpdated())
            {
                return;
            }

            data.SetId(Comb.NewComb());
            data[ImportPlanSource.FIELD_NUMBER] = ++numberCounter;
            dao.Save(data);

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public void Save(Edata data)
        {
            dao.Save(data);
        }

        /// <summary>
        /// 获取的首条、次条和末条数据
        /// </summary>
        /// <param name="resultCode"></param>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <param name="last"></param>
        /// <returns></returns>
        public bool GetFirstLastData(int resultCode, out Edata first, out Edata second, out Edata last)
        {
            first = second = last = null;
            List<Edata> firstSecond = dao.CreateCriteria(ImportPlanSource.ENTITY)
               .Add(VariableExpression.Eq(ImportPlanSource.FIELD_RESULT, resultCode))
               .AddOrder(Order.Asc(ImportPlanSource.FIELD_NUMBER))
               .SetMaxResults(3)
               .List();
            if (firstSecond.Count > 0)
            {
                first = firstSecond[0];
                if (firstSecond.Count > 1)
                {
                    second = firstSecond[1];
                    if (firstSecond.Count > 2)
                    {
                        last = dao.CreateCriteria(ImportPlanSource.ENTITY)
                           .Add(VariableExpression.Eq(ImportPlanSource.FIELD_RESULT, resultCode))
                           .AddOrder(Order.Desc(ImportPlanSource.FIELD_NUMBER))
                           .SetMaxResults(1)
                           .First();

                    }
                }
            }

            return first != null;
        }

        /// <summary>
        /// 获取总数量
        /// </summary>
        /// <returns></returns>
        public int GetCount()
        {
            return dao.CreateCriteria(ImportPlanSource.ENTITY).GetRecordCount();
        }

        /// <summary>
        /// 获取指定结果数量
        /// </summary>
        /// <param name="resultCode"></param>
        /// <returns></returns>
        public int GetCount(int resultCode)
        {
            ICriteria criteria = dao.CreateCriteria(ImportPlanSource.ENTITY)
               .Add(VariableExpression.Eq(ImportPlanSource.FIELD_RESULT, resultCode));
            return criteria.GetRecordCount();
        }

        /// <summary>
        /// 获取已完成的最大序数
        /// </summary>
        /// <returns></returns>
        public int GetCompletedMaxNumber()
        {
            Edata data = dao.CreateCriteria(ImportPlanSource.ENTITY)
               .Add(VariableExpression.Ne(ImportPlanSource.FIELD_RESULT, ImportPlanSource.RESULT_NONE))
               .AddOrder(Order.Desc(ImportPlanSource.FIELD_NUMBER))
               .SetMaxResults(1)
               .UniqueResult();
            return data == null ? 0 : data.GetInt32(ImportPlanSource.FIELD_NUMBER);
        }

        /// <summary>
        /// 用于分片导入
        /// </summary>
        /// <param name="resultCode"></param>
        /// <param name="startNumber"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<Edata> List(int resultCode, int startNumber, int count)
        {
            return dao.CreateCriteria(ImportPlanSource.ENTITY)
               .Add(VariableExpression.Eq(ImportPlanSource.FIELD_RESULT, resultCode))
               .Add(VariableExpression.Ge(ImportPlanSource.FIELD_NUMBER, startNumber))
               .AddOrder(Order.Asc(ImportPlanSource.FIELD_NUMBER))
               .SetMaxResults(count)
               .List();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resultCode"></param>
        /// <param name="pageInfo"></param>
        /// <returns></returns>
        public List<Edata> List(int resultCode, PagingInfo pageInfo)
        {
            ICriteria criteria = dao.CreateCriteria(ImportPlanSource.ENTITY)
               .Add(VariableExpression.Eq(ImportPlanSource.FIELD_RESULT, resultCode))
               .AddOrder(Order.Asc(ImportPlanSource.FIELD_NUMBER));
            return Inquiry.List(criteria, pageInfo);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public Edata Get(int number)
        {
            return dao.CreateCriteria(ImportPlanSource.ENTITY, true)
               .Add(VariableExpression.Eq(ImportPlanSource.FIELD_NUMBER, number))
               .UniqueResult();
        }

        #region 释放非托管资源

        /// <summary>
        /// Releases unmanaged resources and performs other cleanup operations before the
        /// <see cref="T:Libra.Data.Engine.Dao"/> is reclaimed by garbage collection.
        /// </summary>
        ~ImportPlanSourceAccessObject()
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
        /// Disposes the specified disposing.
        /// </summary>
        /// <param name="disposing">if set to <c>true</c> [disposing].</param>
        private void Dispose(bool disposing)
        {
            if (!isDisposed)
            {
                if (disposing)
                {
                    dao.Dispose();
                }
                isDisposed = true;
            }
        }

        #endregion
    }
}