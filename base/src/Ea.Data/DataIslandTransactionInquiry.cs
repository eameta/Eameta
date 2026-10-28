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

using Ea.Data.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据岛事务查询，查询出的数据都会体现出本次事务的变化
    /// </summary>
    public sealed class DataIslandTransactionInquiry
    {
        private readonly IDataIslandTransaction dataIslandTransaction;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataIslandTransaction"></param>
        public DataIslandTransactionInquiry(IDataIslandTransaction dataIslandTransaction)
        {
            ArgumentValidation.CheckNull(nameof(dataIslandTransaction), dataIslandTransaction);
            this.dataIslandTransaction = dataIslandTransaction;
        }

        /// <summary>
        /// 获取具有指定标识的数据（根据情况在数据岛和数据库中查询）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private bool TryGetImpl(IRunningContext runningContext, DataKey dataKey, out Edata data)
        {
            Kernel kernel = runningContext.Kernel;

            DataIslandData dataIslandData;
            if (dataIslandTransaction.TryGet(dataKey, out dataIslandData))
            {
                DataStatus dataStatus = dataIslandData.DataStatus;

                DataIslandData parentDataIslandData = null;
                if (dataIslandTransaction.ContainsInTransaction(dataKey))
                {
                    parentDataIslandData = dataIslandData.Parent;
                }
                else
                {
                    parentDataIslandData = dataIslandData;
                    dataIslandData = null;
                }

                if (dataStatus == DataStatus.New)
                {
                    // 新增状态的数据只在数据岛中，直接加载即可
                    data = new Edata(runningContext.Service<IEntityService>().Get(dataKey.EntitySn), DataStatus.New);
                    if (parentDataIslandData != null)
                    {
                        data.BatchSet(kernel, parentDataIslandData);
                        data.ClearHistory();
                    }
                    if (dataIslandData != null)
                    {
                        data.BatchSet(kernel, dataIslandData);
                    }
                    return true;
                }
                else
                {
                    // 修改和删除状态时需要先从数据库中获取数据，然后再附加上数据岛的更改数据
                    if (runningContext.Actuator<IDao>().TryLoad(dataKey, out data))
                    {
                        if (parentDataIslandData != null)
                        {
                            data.BatchSet(kernel, parentDataIslandData);
                            data.ClearHistory();
                        }
                        if (dataIslandData != null)
                        {
                            data.BatchSet(kernel, dataIslandData);
                        }
                        return true;
                    }
                    else
                    {
                        // 在数据库中找不到已存在数据，可能是数据是新增的或已被删除
                        if (parentDataIslandData != null)
                        {
                            // 新增未保存数据
                            data = new Edata(runningContext.Service<IEntityService>().Get(dataKey.EntitySn), DataStatus.Deleting);
                            data.BatchSet(kernel, parentDataIslandData);
                            data.ClearHistory();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            else
            {
                // 直接从数据库查询
                return runningContext.Actuator<IDao>().TryLoad(dataKey, out data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private Edata UpdateBy(IRunningContext runningContext, Edata data)
        {
            if (!data.Entity.HasIdField)
            {
                return data;
            }

            data.UpdateBy(dataIslandTransaction.Parent);
            data.ClearHistory();

            data.UpdateBy(dataIslandTransaction);

            return data;
        }

        /// <summary>
        /// 查询关联数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="startKey"></param>
        /// <param name="joinSequence"></param>
        /// <returns></returns>
        public ICollection<Edata> GetJoinings(IRunningContext runningContext, DataKey startKey, JoinSequence joinSequence)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(startKey), startKey);
            ArgumentValidation.CheckNull(nameof(joinSequence), joinSequence);

            Edata startData;
            if (!TryGetImpl(runningContext, startKey, out startData))
            {
                return new List<Edata>();
            }

            List<Edata> currents = new List<Edata>();
            currents.Add(startData);

            foreach (JoinSegment joinSegment in joinSequence)
            {
                List<Edata> starts = currents;
                currents = new List<Edata>();
                // 正向和负向采用不同的处理方式
                if (joinSegment.IsNegative)
                {
                    // 负向关系
                    foreach (Edata start in starts)
                    {
                        currents.AddRange(InquiryNegativeJoinImpl(runningContext, start, joinSegment));
                    }
                }
                else
                {
                    // 正向关系
                    if (joinSegment.IntCite != null)
                    {
                        throw new NotSupportedException(String.Format("Not support positive segment \"{0}\" in sequence \"{1}\".", joinSegment, joinSequence));
                    }
                    else
                    {
                        foreach (Edata start in starts)
                        {
                            Edata current = InquiryPositiveJoinImpl(runningContext, start, joinSegment);
                            if (current != null)
                            {
                                currents.Add(current);
                            }
                        }
                    }
                }
            }

            return currents;
        }

        /// <summary>
        /// 根据起始数据和负向关联片段查询数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="start"></param>
        /// <param name="joinSegment"></param>
        /// <returns></returns>
        private ICollection<Edata> InquiryNegativeJoinImpl(IRunningContext runningContext, Edata start, JoinSegment joinSegment)
        {
            EdataTable results =  new EdataTable(joinSegment.EndEntity);

            foreach(Edata data in joinSegment.Inquiry(runningContext.Actuator<IDao>(), start, null))
            {
                results.Add(UpdateBy(runningContext, data));
            }

            // 从数据岛中遍历获取符合条件的新数据
            DataKey startKey = start.DataKey;
            dataIslandTransaction.Recurse(results.Entity.Sn, delegate (DataIslandData dataIslandData) {
                if (!results.Contains(dataIslandData.DataKey.Id) && startKey == joinSegment.GetDataKey(dataIslandData))
                {
                    Edata data = new Edata(results.Entity);
                    data.SetId(dataIslandData.Id);
                    data.UpdateBy(dataIslandTransaction);
                    results.Add(data);
                }
            });

            return results;
        }

        private sealed class NegativeFilter
        {
            private readonly DataKey startKey;
            private readonly JoinSegment joinSegment;
            private readonly EdataTable results;

            public NegativeFilter(DataKey startKey, JoinSegment joinSegment, EdataTable results)
            {
                this.startKey = startKey;
                this.joinSegment = joinSegment;
                this.results = results;
            }

            public bool Filter(DataIslandData did)
            {
                return !results.Contains(did.DataKey.Id)
                    && startKey == joinSegment.GetDataKey(did);
            }
        }

        /// <summary>
        /// 根据起始数据和正向关联片段查询数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="start"></param>
        /// <param name="joinSegment"></param>
        /// <returns></returns>
        private Edata InquiryPositiveJoinImpl(IRunningContext runningContext, Edata start, JoinSegment joinSegment)
        {
            DataKey dataKey = joinSegment.GetDataKey(start);
            if (dataKey.IsEntityEmpty)
            {
                return null;
            }

            Edata data;
            if (TryGetImpl(runningContext, dataKey, out data))
            {
                return data;
            }

            return null;
        }
    }
}
