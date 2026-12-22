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
    /// 
    /// </summary>
    public sealed class DataIslandInquiry
    {
        private readonly IDataIsland dataIsland;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public DataIslandInquiry(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            dataIsland = runningContext.EnsureDataIsland();
        }

        /// <summary>
        /// 指定数据岛查询（一般仅供特殊情况下使用）
        /// </summary>
        /// <param name="dataIsland"></param>
        public DataIslandInquiry(IDataIsland dataIsland)
        {
            ArgumentValidation.CheckNull(nameof(dataIsland), dataIsland);
            this.dataIsland = dataIsland;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public Edata Get(IRunningContext runningContext, DataKey dataKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            Edata data;
            if (TryGetImpl(runningContext, dataKey, true, out data))
            {
                return data;
            }

            throw new NotFoundException(string.Format("Cannot find data by {0}, please ensure data had been created.", dataKey));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="fromDb"></param>
        /// <returns></returns>
        public Edata Get(IRunningContext runningContext, DataKey dataKey, bool fromDb)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            Edata data;
            if (TryGetImpl(runningContext, dataKey, fromDb, out data))
            {
                return data;
            }

            throw new NotFoundException(string.Format("Cannot find data by {0}, please ensure data had been created.", dataKey));
        }


        /// <summary>
        /// 尝试获取具有指定标识的数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="fromDb">找不到时允许从数据库加载</param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, DataKey dataKey, bool fromDb, out Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);
            return TryGetImpl(runningContext, dataKey, fromDb, out data);
        }

        /// <summary>
        /// 获取具有指定标识的数据（根据情况在数据岛和数据库中查询）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="fromDb">找不到时允许从数据库加载</param>
        /// <param name="data"></param>
        /// <returns></returns>
        private bool TryGetImpl(IRunningContext runningContext, DataKey dataKey, bool fromDb, out Edata data)
        {
            DataIslandData dataIslandData;
            if (dataIsland.TryGet(dataKey, out dataIslandData))
            {
                if (dataIslandData.DataStatus == DataStatus.New)
                {
                    // 新增状态的数据只在数据岛中，直接加载即可
                    data = new Edata(runningContext.Service<IEntityService>().Get(dataKey.EntitySn), DataStatus.New);
                    data.BatchSet(runningContext.Kernel, dataIslandData);
                    return true;
                }
                else if (dataIslandData.DataStatus == DataStatus.Deleting)
                {
                    // 当前为删除状态的数据

                    // 删除状态的数据原本是新增状态（即新增后删除）
                    if (dataIslandData.IsNew)
                    {
                        data = new Edata(runningContext.Service<IEntityService>().Get(dataKey.EntitySn), DataStatus.New);
                        data.BatchSet(runningContext.Kernel, dataIslandData);
                        return true;
                    }
                    else
                    {
                        // 删除状态的数据为已存在数据
                        if (TryLoad(runningContext, dataKey, out data))
                        {
                            data.UpdateBy(dataIslandData);
                            return true;
                        }
                        else
                        {
                            // 在数据库中找不到已存在数据，可能是数据被删除（比如被别的并发删除）
                            data = new Edata(runningContext.Service<IEntityService>().Get(dataKey.EntitySn), DataStatus.Deleting);
                            data.BatchSet(runningContext.Kernel, dataIslandData);
                            return true;
                        }
                    }
                }
                else
                {
                    // 避免在数据库中查询空值Id
                    if (dataKey.IsIdEmpty)
                    {
                        data = null;
                        return false;
                    }

                    // 修改时需要先从数据库中获取数据，然后再附加上数据岛的更改数据
                    if (TryLoad(runningContext, dataKey, out data))
                    {
                        data.UpdateBy(dataIslandData);
                        return true;
                    }
                    else
                    {
                        // 在数据库中找不到已存在数据，可能是数据被删除
                        // 也可能是新数据，但没有调用Create方法，所以数据岛会认为该数据是已有数据
                        return false;
                    }
                }
            }
            else
            {
                // 直接从数据库查询
                if (fromDb)
                {
                    return TryLoad(runningContext, dataKey, out data);
                }
                else
                {
                    data = null;
                    return false;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private static bool TryLoad(IRunningContext runningContext, DataKey dataKey, out Edata data)
        {
            // 避免在数据库中查询空值Id
            if (dataKey.IsIdEmpty)
            {
                data = null;
                return false;
            }

            return runningContext.Actuator<IDao>().TryLoad(dataKey, out data);
        }

        /// <summary>
        /// 尝试获取具有指定标识的新增数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryGetForNew(IRunningContext runningContext, DataKey dataKey, out Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);

            DataIslandData dataIslandData;
            if (dataIsland.TryGet(dataKey, out dataIslandData))
            {
                if (dataIslandData.DataStatus == DataStatus.New)
                {
                    // 新增状态的数据只在数据岛中，直接加载即可
                    data = new Edata(runningContext.Service<IEntityService>().Get(dataKey.EntitySn), DataStatus.New);
                    data.BatchSet(runningContext.Kernel, dataIslandData);
                    return true;
                }
                else
                {
                    // 数据岛中的数据处于其他状态
                    throw new DataIslandException(String.Format("Data's status is not New ({0} {1}).", dataKey, dataIslandData.DataStatus));
                }
            }
            else
            {
                data = null;
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public bool Contains(DataKey dataKey)
        {
            return dataIsland.TryGet(dataKey, out _);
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

            data.UpdateBy(dataIsland);
            return data;
        }

        /// <summary>
        /// 查询关联数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="startKey"></param>
        /// <param name="joinSequence"></param>
        /// <param name="includeEmptyId">是否包含空Id数据</param>
        /// <returns></returns>
        public ICollection<Edata> GetJoinings(IRunningContext runningContext, DataKey startKey, JoinSequence joinSequence, bool includeEmptyId = false)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(startKey), startKey);
            ArgumentValidation.CheckNull(nameof(joinSequence), joinSequence);

            Edata startData;
            if (!TryGet(runningContext, startKey, true, out startData))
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
                        // 字典引用
                        foreach (Edata start in starts)
                        {
                            Edata current = InquiryPositiveIntCiteJoinImpl(runningContext, start, joinSegment);
                            if (current != null)
                            {
                                currents.Add(current);
                            }
                        }
                    }
                    else
                    {
                        // 引用单表和引用多表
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

            // 去掉空Id数据（空Id数据可用于编辑界面的暂存数据）
            if (!includeEmptyId)
            {
                currents = currents.FindAll(data => !data.Id.IsEmpty);
            }

            return currents;
        }

        #region 根据起始数据和负向关联片段查询数据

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
            dataIsland.Recurse(results.Entity.Sn, delegate (DataIslandData dataIslandData) {
                if (!results.Contains(dataIslandData.DataKey.Id) && startKey == joinSegment.GetDataKey(dataIslandData))
                {
                    Edata data = new Edata(results.Entity);
                    data.SetId(dataIslandData.Id);
                    data.UpdateBy(dataIsland);
                    results.Add(data);
                }
            });

            return results;
        }

        /// <summary>
        /// 
        /// </summary>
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

        #endregion

        #region 根据起始数据和正向关联片段查询数据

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

            // 引用多表有两种情况：指定引用表 或 不指定引用表
            if (joinSegment.Bicite != null)
            {
                if (joinSegment.IsPendentBicite)
                {
                    // 不指定引用表 且 全键目标表不在引用多表范围内
                    if (!joinSegment.Bicite.Items.Contains(dataKey.EntitySn))
                    {
                        return null;
                    }
                }
                else
                {
                    // 指定引用表不等于全键目标表
                    if (dataKey.EntitySn != joinSegment.BiciteTargetEntitySn)
                    {
                        return null;
                    }
                }
            }

            Edata data;
            if (TryGet(runningContext, dataKey, true, out data))
            {
                return data;
            }

            return null;
        }

        #endregion

        #region 根据起始数据和正向关联片段查询数据（字典）

        /// <summary>
        /// 根据起始数据和正向关联片段查询数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="start"></param>
        /// <param name="joinSegment"></param>
        /// <returns></returns>
        private Edata InquiryPositiveIntCiteJoinImpl(IRunningContext runningContext, Edata start, JoinSegment joinSegment)
        {
            DataIntKey dataIntKey = joinSegment.GetDataIntKey(start);

            Edata data;
            if (Inquiry.TryGet(runningContext, dataIntKey, out data))
            {
                return data;
            }

            return null;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public string GetToken(IRunningContext runningContext, DataKey dataKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);

            return GetTokenImpl(runningContext, dataKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIntKey"></param>
        /// <returns></returns>
        public string GetToken(IRunningContext runningContext, DataIntKey dataIntKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return GetTokenImpl(runningContext, dataIntKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public ICollection<DataToken> GetTokens(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);

            Dictionary<DataKey, DataToken> tokens = new Dictionary<DataKey, DataToken>();
            LoadTokens(runningContext, tokens, data);
            return tokens.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="tokens"></param>
        /// <param name="data"></param>
        private void LoadTokens(IRunningContext runningContext, Dictionary<DataKey, DataToken> tokens, Edata data)
        {
            foreach (EntitySicite sicite in data.Entity.Sicites)
            {
                DataKey dataKey = sicite.InternalGetDataKey(data);
                if (dataKey.IsIdEmpty || tokens.ContainsKey(dataKey))
                {
                    continue;
                }
                tokens.Add(dataKey, new DataToken(dataKey, GetTokenImpl(runningContext, dataKey)));
            }

            foreach (EntityBicite bicite in data.Entity.Bicites)
            {
                DataKey dataKey = bicite.InternalGetDataKey(data);
                if (dataKey.IsIdEmpty || tokens.ContainsKey(dataKey))
                {
                    continue;
                }
                tokens.Add(dataKey, new DataToken(dataKey, GetTokenImpl(runningContext, dataKey)));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public ICollection<DataIntToken> GetIntTokens(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);

            Dictionary<DataIntKey, DataIntToken> tokens = new Dictionary<DataIntKey, DataIntToken>();
            LoadIntTokens(runningContext, tokens, data);
            return tokens.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="tokens"></param>
        /// <param name="data"></param>
        private void LoadIntTokens(IRunningContext runningContext, Dictionary<DataIntKey, DataIntToken> tokens, Edata data)
        {
            foreach (EntityIntCite intCite in data.Entity.IntCites)
            {
                DataIntKey dataIntKey = intCite.InternalGetDataIntKey(data);
                if (dataIntKey.IsEmpty || tokens.ContainsKey(dataIntKey))
                {
                    continue;
                }
                tokens.Add(dataIntKey, new DataIntToken(dataIntKey, GetTokenImpl(runningContext, dataIntKey)));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        private string GetTokenImpl(IRunningContext runningContext, DataKey dataKey)
        {
            Entity entity = runningContext.Service<IEntityService>().Get(dataKey.EntitySn);
            if (entity.TokenField == null)
            {
                return dataKey.ToString();
            }

            DataIslandData dataIslandData;
            if (dataIsland.TryGet(dataKey, out dataIslandData))
            {
                object tokenObj = dataIslandData[entity.TokenFieldName];
                return tokenObj?.ToString();
            }

            if (dataKey.Id.IsEmpty)
            {
                return string.Empty;
            }

            if (Inquiry.TryGetToken(runningContext, dataKey, out string token))
            {
                return token;
            }
            return dataKey.Id.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIntKey"></param>
        /// <returns></returns>
        private string GetTokenImpl(IRunningContext runningContext, DataIntKey dataIntKey)
        {
            Entity entity = runningContext.Service<IEntityService>().Get(dataIntKey.EntitySn);
            if (entity.TokenField == null)
            {
                return dataIntKey.ToString();
            }

            if (Inquiry.TryGetToken(runningContext, dataIntKey, out string token))
            {
                return token;
            }
            return dataIntKey.Id.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public object GetItem(DataKey dataKey, string itemName)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);

            DataIslandData dataIslandData;
            if (dataIsland.TryGet(dataKey, out dataIslandData))
            {
                return dataIslandData[itemName];
            }

            return null;
        }
    }
}
