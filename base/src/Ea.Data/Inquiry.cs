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
using Ea.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 查询帮助类
    /// </summary>
    public static class Inquiry
    {
        /// <summary>
        /// 获取标识
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public static string GetToken(IRunningContext runningContext, DataKey dataKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (dataKey.IsEmpty)
            {
                return null;
            }
            return runningContext.Actuator<IDao>().GetToken(dataKey);
        }

        /// <summary>
        /// 获取标识
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static string GetToken(IRunningContext runningContext, string entityName, Comb id)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (string.IsNullOrEmpty(entityName) || id == Comb.Empty)
            {
                return null;
            }
            return runningContext.Actuator<IDao>().GetToken(entityName, id);
        }

        /// <summary>
        /// 尝试获取标识
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="id"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public static bool TryGetToken(IRunningContext runningContext, string entityName, Comb id, out string token)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (string.IsNullOrEmpty(entityName) || id == Comb.Empty)
            {
                token = null;
                return false;
            }
            return runningContext.Actuator<IDao>().TryGetToken(entityName, id, out token);
        }

        /// <summary>
        /// 尝试获取标识
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entitySn"></param>
        /// <param name="id"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public static bool TryGetToken(IRunningContext runningContext, int entitySn, Comb id, out string token)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (entitySn <= 0 || id == Comb.Empty)
            {
                token = null;
                return false;
            }
            return runningContext.Actuator<IDao>().TryGetToken(new DataKey(entitySn, id), out token);
        }

        /// <summary>
        /// 尝试获取标识
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public static bool TryGetToken(IRunningContext runningContext, DataKey dataKey, out string token)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (dataKey.IsEmpty)
            {
                token = null;
                return false;
            }
            return runningContext.Actuator<IDao>().TryGetToken(dataKey, out token);
        }

        /// <summary>
        /// 获取标识
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIntKey"></param>
        /// <returns></returns>
        public static string GetToken(IRunningContext runningContext, DataIntKey dataIntKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Actuator<IDao>().GetToken(dataIntKey);
        }

        /// <summary>
        /// 尝试获取标识
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIntKey"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public static bool TryGetToken(IRunningContext runningContext, DataIntKey dataIntKey, out string token)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (dataIntKey.IsEmpty)
            {
                token = null;
                return false;
            }

            Entity entity = runningContext.Service<IEntityService>().Get(dataIntKey.EntitySn);
            if (entity.IntIdEmpty == dataIntKey.Id)
            {
                token = null;
                return true;
            }

            return runningContext.Actuator<IDao>().TryGetToken(dataIntKey, out token);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static Edata Get(IRunningContext runningContext, string entityName, Comb id)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            ArgumentValidation.CheckEmpty(nameof(id), id);
            int entitySn = runningContext.Service<IEntityService>().Get(entityName).Sn;
            return runningContext.Actuator<IDao>().Load(new DataKey(entitySn, id));
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public static Edata Get(IRunningContext runningContext, DataKey dataKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            return runningContext.Actuator<IDao>().Load(dataKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="id"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, string entityName, Comb id, out Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            ArgumentValidation.CheckEmpty(nameof(id), id);
            int entitySn = runningContext.Service<IEntityService>().Get(entityName).Sn;
            return runningContext.Actuator<IDao>().TryLoad(new DataKey(entitySn, id), out data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, DataKey dataKey, out Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            return runningContext.Actuator<IDao>().TryLoad(dataKey, out data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIntKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, DataIntKey dataIntKey, out Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            Entity entity = runningContext.Service<IEntityService>().Get(dataIntKey.EntitySn);
            ICriteria criteria = runningContext.Actuator<IDao>()
                .CreateCriteria(entity.Name)
                .Add(VariableExpression.Eq(entity.IntIdFieldName, dataIntKey.Id));
            data = criteria.UniqueResult();
            return data != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public static Edata First(IRunningContext runningContext, string entityName, Expression condition)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return runningContext.Actuator<IDao>().CreateCriteria(entityName)
                .Add(condition, true)
                .First();
        }

        /// <summary>
        /// 批量查询，且修正分页信息
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public static List<Edata> List(ICriteria criteria, ref PagingInfo pagingInfo)
        {
            ArgumentValidation.CheckNull(nameof(criteria), criteria);
            if (pagingInfo == null)
            {
                List<Edata> results2 = criteria.List();
                pagingInfo = new PagingInfo(Int32.MaxValue, 0, results2.Count, true);
                return criteria.List();
            }

            // 确保有ORDER BY，否则分页可能出错
            if (criteria.OrdersCount == 0)
            {
                Entity entity;
                if (criteria.Dao.RunningContext.Service<IEntityService>().TryGet(criteria.EntityName, out entity))
                {
                    Order order = entity.GetAnyOrder();
                    if (order != null)
                    {
                        criteria.AddOrder(order);
                    }
                }
            }

            if (!pagingInfo.IsInquiringItemCount)
            {
                // 无需查询总记录数时，直接执行分页查询，并估算总记录数
                criteria.SetFirstResult(pagingInfo.FirstItemIndex)
                    // 多查询一条，方便估算记录总数
                    .SetMaxResults(pagingInfo.Size + 1);
                List<Edata> results2 = criteria.List();
                // 估算记录数
                if (results2.Count <= pagingInfo.Size)
                {
                    // 当前为末页，可以准确计算总记录数
                    pagingInfo = pagingInfo.SetItemCount(pagingInfo.FirstItemIndex + results2.Count);
                }
                else
                {
                    // 有下一页时，估算总记录数
                    pagingInfo = pagingInfo.SetItemCount(pagingInfo.FirstItemIndex + results2.Count);
                    // 去掉最后一条
                    results2.RemoveAt(results2.Count - 1);
                }
                return results2;
            }

            // 下面采用多种方式来减少查询，提高效率

            criteria.SetFirstResult(pagingInfo.FirstItemIndex);
            if (pagingInfo.Size < Int32.MaxValue)
            {
                // 多请求一条数据，这样可以快速判断出是否是最后一页。
                // 再根据是否为最后一页的信息，可以进行其它一些优化计算。
                criteria.SetMaxResults(pagingInfo.Size + 1);
            }

            // 这里增加按某个顺序排序的功能，避免因为数据顺序不固定，导致有些记录无法显示的错误。

            // 
            List<Edata> results = criteria.List();
            if (results.Count == 0)
            {
                // 特别处理结果为空的情况，分为两种：

                // 1. 本来就没有任何数据。
                if (pagingInfo.FirstItemIndex == 0)
                {
                    pagingInfo = pagingInfo.SetItemCount(0);
                    return results;
                }

                // 2. 指定的页码超过当前的实际页数，导致没有查询到任何数据。
                pagingInfo = pagingInfo.SetItemCount(criteria.GetRecordCount());
                if (pagingInfo.ItemCount == 0)
                {
                    return results;
                }

                return criteria.SetFirstResult(pagingInfo.FirstItemIndex)
                    .SetMaxResults(pagingInfo.Size)
                    .List();
            }

            if (results.Count <= pagingInfo.Size)
            {
                // 当前已经是最后一页，可以直接计算出记录数
                pagingInfo = pagingInfo.SetItemCount(pagingInfo.FirstItemIndex + results.Count);
                return results;
            }

            // 不是最后一页，需要增加一次查询出记录数
            pagingInfo = pagingInfo.SetItemCount(criteria.GetRecordCount());
            results.RemoveAt(results.Count - 1);
            return results;
        }

        /// <summary>
        /// 批量查询
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public static List<Edata> List(ICriteria criteria, PagingInfo pagingInfo)
        {
            ArgumentValidation.CheckNull(nameof(criteria), criteria);
            return List(criteria, ref pagingInfo);
        }

        #region 简单表查询

        /// <summary>
        /// 批量查询，返回简单表查询
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public static SimpleTable SimpleTable(ICriteria criteria, ref PagingInfo pagingInfo)
        {
            ArgumentValidation.CheckNull(nameof(criteria), criteria);
            if (pagingInfo == null)
            {
                SimpleTable results1 = criteria.GetSimpleTable();
                pagingInfo = new PagingInfo(Int32.MaxValue, 0, results1.Rows.Count);
                return results1;
            }

            if (!pagingInfo.IsInquiringItemCount)
            {
                criteria.SetFirstResult(pagingInfo.FirstItemIndex)
                    .SetMaxResults(pagingInfo.Size);
                SimpleTable results2 = criteria.GetSimpleTable();
                pagingInfo = pagingInfo.SetItemCount(results2.Rows.Count);
                return results2;
            }

            criteria.SetFirstResult(pagingInfo.FirstItemIndex);
            if (pagingInfo.Size < Int32.MaxValue)
            {
                // 多请求一条数据，这样可以快速判断出是否是最后一页。
                // 再根据是否为最后一页的信息，可以进行其它一些优化计算。
                criteria.SetMaxResults(pagingInfo.Size + 1);
            }

            // 这里增加按某个顺序排序的功能，避免因为数据顺序不固定，导致有些记录无法显示的错误。

            // 
            SimpleTable results = criteria.GetSimpleTable();
            if (results.Rows.Count == 0)
            {
                // 特别处理结果为空的情况，分为两种：

                // 1. 本来就没有任何数据。
                if (pagingInfo.FirstItemIndex == 0)
                {
                    pagingInfo = pagingInfo.SetItemCount(0);
                    return results;
                }

                // 2. 指定的页码超过当前的实际页数，导致没有查询到任何数据。
                pagingInfo = pagingInfo.SetItemCount(criteria.GetRecordCount());
                if (pagingInfo.ItemCount == 0)
                {
                    return results;
                }

                return criteria.SetFirstResult(pagingInfo.FirstItemIndex)
                    .SetMaxResults(pagingInfo.Size)
                    .GetSimpleTable();
            }

            if (results.Rows.Count <= pagingInfo.Size)
            {
                // 当前已经是最后一页，可以直接计算出记录数
                pagingInfo = pagingInfo.SetItemCount(pagingInfo.FirstItemIndex + results.Rows.Count);
                return results;
            }

            // 不是最后一页，需要增加一次查询出记录数
            pagingInfo = pagingInfo.SetItemCount(criteria.GetRecordCount());
            results.RemoveLast();
            return results;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static int GetMaxIntId(IRunningContext runningContext, Entity entity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entity), entity);

            if (!entity.HasIntIdField)
            {
                throw new NotSupportedException();
            }

            Edata data = runningContext.Actuator<IDao>()
                .CreateCriteria(entity.Name)
                .SetMaxResults(1)
                .AddOrder(Order.Desc(entity.IntIdFieldName))
                .UniqueResult();
            return data == null ? 0 : data.GetInt32(entity.IntIdFieldName);
        }

        #region 轮询并分页，一次查询后逐条轮询并分页调用

        /// <summary>
        /// 轮询并分页，一次查询后逐条轮询并分页调用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        /// <param name="pageSize"></param>
        /// <param name="handler">返回值：是否继续，参数：运行上下文、数据、数据总计数、分组索引</param>
        /// <returns></returns>
        public static int ForEachPage(IRunningContext runningContext, ICriteria criteria, int pageSize, Func<IRunningContext, List<Edata>, int, int, bool> handler)
        {
            return ForEachPage(runningContext, criteria, pageSize, null, handler);
        }

        /// <summary>
        /// 轮询并分页，一次查询后逐条轮询并分页调用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        /// <param name="pageSize"></param>
        /// <param name="viewCriteriaCreated"></param>
        /// <param name="handler">返回值：是否继续，参数：运行上下文、数据、数据总计数、页索引</param>
        /// <returns></returns>
        public static int ForEachPage(IRunningContext runningContext, ICriteria criteria, int pageSize, Action<IDao, ICriteria> viewCriteriaCreated, Func<IRunningContext, List<Edata>, int, int, bool> handler)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(criteria), criteria);
            ArgumentValidation.CheckRange(nameof(pageSize), 1, Int32.MaxValue, pageSize);
            ArgumentValidation.CheckNull(nameof(handler), handler);

            int counter = 0;
            int counterInPage = 0;
            List<Edata> page = new List<Edata>();
            int pageIndex = 0;
            criteria.ForEach(delegate (Edata data)
            {
                counter++;
                counterInPage++;
                page.Add(data);
                if (counterInPage >= pageSize)
                {
                    handler(runningContext, page, counter, pageIndex);
                    pageIndex++;
                    counterInPage = 0;
                    page = new List<Edata>();
                }
                return true;
            }, viewCriteriaCreated);

            // 处理最后一组
            if (page.Count > 0)
            {
                handler(runningContext, page, counter, pageIndex);
            }

            return counter;
        }

        #endregion

        #region 翻页查询，每页执行一次查询

        /// <summary>
        /// 翻页查询，每页执行一次查询
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        /// <param name="pageSize"></param>
        public static void PageInquiries(IRunningContext runningContext, ICriteria criteria, int pageSize, Action<List<Edata>> handler)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(criteria), criteria);
            ArgumentValidation.CheckNull(nameof(handler), handler);

            PagingInfo.Page(pageSize, pagingInfo =>
            {
                PagingInfo current = pagingInfo;
                List<Edata> dataList = Inquiry.List(criteria, ref current);
                handler(dataList);
                return current;
            });
        }

        #endregion
    }
}
