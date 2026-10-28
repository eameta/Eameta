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

using Ea.Data.Inner;
using System.Collections.Generic;
using System.Reflection;
using System;
using System.Data;
using System.Diagnostics;
using System.Threading;
using Quartz;
using ProtoBuf.Serializers;
using System.Threading.Tasks;
using System.Transactions;
using Ea.Data.Command;
using Ea.Properties;

namespace Ea.Data.Island
{
    /// <summary>
    /// 数据岛批处理器，增删改数据，并自动进行内部计算，并采用数据岛事务来封装变化，便于计算完成后取出本次所有变化
    /// </summary>
    public sealed class DataIslandBatcher: IDisposable
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Queue<IDataIslandBatcherAction> actions = new Queue<IDataIslandBatcherAction>();
        private readonly bool isInteractive;

        private IRunningContext runningContext;
        private bool isDisposed;

        /// <summary>
        /// 一个运行上下文中只能有一个数据岛批处理器
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="isConvert">是否采用转换方式，否则采用继承方式</param>
        /// <param name="isInteractive"></param>
        private DataIslandBatcher(IRunningContext runningContext, bool isConvert, bool isInteractive)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            this.runningContext = runningContext;
            if (isConvert)
            {
                this.runningContext.ConvertDataIslandTransaction();
            }
            else
            {
                this.runningContext.InheritDataIslandTransaction();
            }
            this.isInteractive = isInteractive;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public DataIslandInquiry GetInquiry()
        {
            return new DataIslandInquiry(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public DataIslandTransactionInquiry GetTransactionInquiry(IRunningContext runningContext)
        {
            return new DataIslandTransactionInquiry((IDataIslandTransaction)runningContext.GetDataIsland());
        }

        #region 后继动作

        /// <summary>
        /// 加入动作
        /// </summary>
        /// <param name="action"></param>
        public void Enqueue(IDataIslandBatcherAction action)
        {
            ArgumentValidation.CheckNull(nameof(action), action);
            actions.Enqueue(action);
        }

        /// <summary>
        /// 
        /// </summary>
        private void ExecuteAllActions()
        {
            while(actions.Count > 0)
            {
                IDataIslandBatcherAction action = actions.Dequeue();
                action.Execute(runningContext, this);
            }
        }

        #endregion

        #region 创建

        /// <summary>
        /// 创建数据
        /// </summary>
        /// <param name="dataKey"></param>
        public void Create(DataKey dataKey)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);
            CreateImpl(dataKey, null);
        }

        /// <summary>
        /// 创建数据
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="fieldNameValues"></param>
        public void Create(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> fieldNameValues)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);
            ArgumentValidation.CheckNull(nameof(fieldNameValues), fieldNameValues);
            CreateImpl(dataKey, fieldNameValues);
        }

        /// <summary>
        /// 创建数据
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="fieldNameValues"></param>
        private void CreateImpl(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> fieldNameValues)
        {
            Entity entity = runningContext.Service<IEntityService>().Get(dataKey.EntitySn);

            Edata data = new Edata(entity);
            data.SetId(dataKey.Id);
            if (fieldNameValues != null)
            {
                data.BatchSet(runningContext.Kernel, fieldNameValues);
            }

            // 子表行新增且未显式提供顺序数时，自动按主表下当前最大顺序数 + 1 装填（从 1 开始）
            FillChildOrdinalIfAbsent(dataKey, fieldNameValues, data);

            IDataIsland dataIsland = runningContext.GetDataIsland();
            dataIsland.Create(dataKey);
            dataIsland.Set(dataKey, data.Diff());
        }

        /// <summary>
        /// 新增的子表数据若配置了顺序数字段且未显式提供顺序数，自动装填
        /// （已显式提供则保持不动，客户端插入/移动时计算的 0、负数、小数等会被尊重）
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="fieldNameValues"></param>
        /// <param name="data"></param>
        private void FillChildOrdinalIfAbsent(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> fieldNameValues, Edata data)
        {
            Bentity bentity = runningContext.Service<IBentityService>().Get(dataKey.EntitySn);
            AbstractChildBfield childBfield = bentity.GetChildBfield();
            if (childBfield == null)
            {
                return;
            }

            // 顺序字段配置于实体关系 EntityChild.OrdinalFieldName（子表实体顺序字段的实体字段名）；
            // 键名比较、Edata 读写、查询均使用该实体字段名，与前端 currents 键保持一致
            if (childBfield.EntityChild.OrdinalField == null)
            {
                return;
            }

            // 显式提供了有效顺序数时不覆盖；提供了 0/null/空字符串（页面未填）视为未提供，
            // 因为顺序数从 1 开始（前端插入到首行之前取 0 与首值的中间值，不会产生 0）
            string ordinalFieldName = childBfield.EntityChild.OrdinalFieldName;
            if (fieldNameValues != null)
            {
                foreach (KeyValuePair<string, object> fieldNameValue in fieldNameValues)
                {
                    if (string.Equals(fieldNameValue.Key, ordinalFieldName, StringComparison.OrdinalIgnoreCase)
                        && !EdataReorder.IsEmptyOrdinal(fieldNameValue.Value))
                    {
                        return;
                    }
                }
            }

            // 顺序数已非空（防御）也不覆盖
            object current = data[ordinalFieldName];
            if (!EdataReorder.IsEmptyOrdinal(current))
            {
                return;
            }

            // 主表外键缺失（游离数据）无法确定所属分组，不装填
            Comb hostId = data.GetComb(childBfield.HostIdFieldName);
            if (hostId.IsEmpty)
            {
                return;
            }

            object appended = childBfield.GetAppendedOrdinal(runningContext, hostId);
            if (appended != null)
            {
                data[ordinalFieldName] = appended;
            }
        }

        #endregion

        #region 修改

        /// <summary>
        /// 修改数据（修改的数据状态可能是新增、已存在或删除中）
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="fieldNameValues"></param>
        public void Modify(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> fieldNameValues)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);
            ArgumentValidation.CheckNull(nameof(fieldNameValues), fieldNameValues);
            ModifyImpl(dataKey, fieldNameValues);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="fieldNameValues"></param>
        private void ModifyImpl(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> fieldNameValues)
        {
            Logger.Start($"Island modify {dataKey}", "Island", "Island modify");
            try
            {
                Edata data;
                if (!new DataIslandInquiry(runningContext).TryGet(runningContext, dataKey, true, out data))
                {
                    if (Logger.IsDebugEnabled)
                    {
                        Logger.Debug($"数据岛修改取消({dataKey})，因为找不到数据。");
                    }
                    return;
                }

                data = data.ClearHistory();
                data.BatchSet(runningContext.Kernel, fieldNameValues);
                if (!data.IsUpdated())
                {
                    if (Logger.IsDebugEnabled)
                    {
                        Logger.Debug($"数据岛修改取消({dataKey})，因为数据无变化。");
                    }
                    return;
                }

                IDataIsland dataIsland = runningContext.GetDataIsland();
                if (Logger.IsDebugEnabled)
                {
                    Logger.Debug($"Island modify {dataKey}: {data.DebuggerDiff}");
                    Logger.StartStop($"Island modify {dataKey}: {data.DebuggerDiff}", "Island", "Island modify");
                }
                dataIsland.Set(dataKey, data.Diff());
            }
            finally
            {
                Logger.Stop();
            }
        }

        #endregion

        #region 创建或修改

        /// <summary>
        /// 创建或修改，有数据则修改，没有数据则创建
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="fieldNameValues"></param>
        public void CreateOrModify(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> fieldNameValues)
        {
            ArgumentValidation.CheckEntityEmpty(nameof(dataKey), dataKey);

            if (GetInquiry().Contains(dataKey))
            {
                ModifyImpl(dataKey, fieldNameValues);
            }
            else
            {
                CreateImpl(dataKey, fieldNameValues);
            }
        }

        #endregion

        #region 删除

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemNameValues"></param>
        public void Delete(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> itemNameValues)
        {
            ArgumentValidation.CheckEmpty(nameof(dataKey), dataKey);
            DeleteImpl(dataKey, itemNameValues);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemNameValues"></param>
        private void DeleteImpl(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> itemNameValues)
        {
            runningContext.GetDataIsland().Delete(dataKey, itemNameValues);
        }

        #endregion

        #region 调整顺序

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySn"></param>
        /// <param name="dataIds"></param>
        public void Reorder(int entitySn, List<Comb> dataIds)
        {
            ArgumentValidation.CheckNull(nameof(dataIds), dataIds);
            Bentity bentity = runningContext.Service<IBentityService>().Get(entitySn);
            ReorderImpl(bentity, dataIds);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        /// <param name="dataIds"></param>
        private void ReorderImpl(Bentity bentity, List<Comb> dataIds)
        {
            DataIslandInquiry islandInquiry = new DataIslandInquiry(runningContext);
            if (bentity.IsChild)
            {
                // 子表优先用子表字段的顺序数
                EntityField ordinalField = bentity.GetChildBfield().EntityChild.OrdinalField;
                if (ordinalField == null)
                {
                    // 没有顺序数字段
                    return;
                }

                List<Edata> dataList = new List<Edata>(dataIds.Count);
                foreach(Comb dataId in dataIds)
                {
                    Edata data = islandInquiry.Get(runningContext, new DataKey(bentity.Entity.Sn, dataId));
                    data = data.ClearHistory();
                    dataList.Add(data);
                }

                new EdataReorder(ordinalField, dataList);
                IDataIsland dataIsland = runningContext.GetDataIsland();
                foreach(Edata data in dataList)
                {
                    if (data.IsUpdated())
                    {
                        dataIsland.Set(data.DataKey, data.Diff());
                    }
                }
            }
            else
            {
                // 普通表则用普通的排序

            }
        }

        #endregion

        /// <summary>
        /// 数据后处理（增删改数据之后调用）
        /// </summary>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        private void Postprocess(Edata data, EntityFieldBits updatedFields)
        {
            Logger.Start(string.Format("DataIslandBatcher Postprocess {0}.{1}.", data.EntityName, data.Id), "DataIslandBatcher Postprocess");
            try
            {
                // 执行交互式计算
                BentityInnercomputingBundle intercomputingBundle;
                if (runningContext.Service<IInnercomputingService>().TryGet(data.EntityName, out intercomputingBundle))
                {
                    intercomputingBundle.Execute(runningContext, this, data, updatedFields, isInteractive);
                }

                ExecuteAllActions();
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 获取当前事务的所有本次发生变化的数据
        /// </summary>
        /// <returns></returns>
        private ICollection<KeyValuePair<Edata, EntityFieldBits>> GetCurrentTransactionAllChanged()
        {
            List<KeyValuePair<Edata, EntityFieldBits>> datas = new List<KeyValuePair<Edata, EntityFieldBits>>();

            // 本次发生变化
            IDataIslandTransaction transaction = (IDataIslandTransaction)runningContext.GetDataIsland();

            foreach (DataIslandData dataIslandData in transaction.GetAllChanged(false))
            {
                Edata data;
                switch (dataIslandData.SelfDataStatus)
                {
                    case DataStatus.Deleting:
                        if (new DataIslandInquiry(transaction.Parent).TryGet(runningContext, dataIslandData.DataKey, true, out data))
                        {
                            data = data.ClearHistory();
                        }
                        else
                        {
                            data = new Edata(runningContext.Service<IEntityService>().Get(dataIslandData.DataKey.EntitySn));
                            data.SetId(dataIslandData.Id);
                        }
                        data.Status = DataStatus.Deleting;
                        break;
                    case DataStatus.Existing:
                        // 这两种状态的数据也有可能是新增的数据，因为状态仅仅表示当前的变化
                        data = new DataIslandInquiry(transaction.Parent).Get(runningContext, dataIslandData.DataKey);
                        data = data.ClearHistory();
                        break;

                    case DataStatus.New:
                        data = new Edata(runningContext.Service<IEntityService>().Get(dataIslandData.Sn));
                        data.SetId(dataIslandData.Id);
                        break;

                    default:
                        throw new NotSupportedException();
                }

                /* Parent为空，这段代码应该是多余的，测试无误后删除
                if (dataIslandData.Parent != null)
                {
                    data.UpdateBy(dataIslandData.Parent);
                    data = data.ClearHistory();
                }*/

                EntityFieldBits entityFieldBits;
                if (data.Status == DataStatus.Deleting)
                {
                    // 删除字段相当于所有字段都发生改变
                    entityFieldBits = new EntityFieldBits(data.Entity);
                    entityFieldBits.SetAll(true);
                }
                else
                {
                    data.UpdateBy(dataIslandData);
                    entityFieldBits = data.GetUpdatedFields();
                }
                datas.Add(new KeyValuePair<Edata, EntityFieldBits>(data.ClearHistory(), entityFieldBits));
            }

            return datas;
        }

        /// <summary>
        /// 循环执行处理，直到没有数据变化为止，并将事务上的数据提交合并到数据岛
        /// </summary>
        public void Commit()
        {
            // 循环执行处理，直到没有数据变化为止
            int count = 0;
            try
            {
                while (!((IDataIslandTransaction)runningContext.GetDataIsland()).IsSelfEmpty)
                {
                    count++;
                    Logger.Start(string.Format("DataIslandBatcher commit #{0} time.", count), "DataIslandBatcher commit");
                    try
                    {
                        ICollection<KeyValuePair<Edata, EntityFieldBits>> dataAndUpdateItems = GetCurrentTransactionAllChanged();
                        // 增加一层新包装，用于存放新变化
                        runningContext.InheritDataIslandTransaction();
                        foreach (KeyValuePair<Edata, EntityFieldBits> dataAndChanges in dataAndUpdateItems)
                        {
                            Postprocess(dataAndChanges.Key, dataAndChanges.Value);
                        }

                        if (count > 100)
                        {
                            // 循环计算次数超过上限
                            throw new CodeException(Resources.Ex_Ea_Data_Island_DataIslandBatcher_TooManyLoop);
                        }

                    }
                    finally
                    {
                        Logger.Stop();
                    }
                }
            }
            finally
            {
            }
        }

        /// <summary>
        /// 采用继承的方式，打开（创建）数据岛批处理器
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="isInteractive"></param>
        /// <returns></returns>
        public static DataIslandBatcher OpenInherit(IRunningContext runningContext, bool isInteractive)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            object obj = runningContext.GetObject(nameof(DataIslandBatcher));
            if (obj != null)
            {
                throw new NotSupportedException($"{nameof(DataIslandBatcher)} was existed, cannot not be created.");
            }

            DataIslandBatcher batcher = new DataIslandBatcher(runningContext, false, isInteractive);
            runningContext.SetObject(nameof(DataIslandBatcher), batcher);
            return batcher;
        }

        /// <summary>
        /// 采用转换的方式，打开（创建）数据岛批处理器
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="isInteractive"></param>
        /// <returns></returns>
        public static DataIslandBatcher OpenConvert(IRunningContext runningContext, bool isInteractive)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            object obj = runningContext.GetObject(nameof(DataIslandBatcher));
            if (obj != null)
            {
                throw new NotSupportedException($"{nameof(DataIslandBatcher)} was existed, cannot not be created.");
            }

            DataIslandBatcher batcher = new DataIslandBatcher(runningContext, true, isInteractive);
            runningContext.SetObject(nameof(DataIslandBatcher), batcher);
            return batcher;
        }

        /// <summary>
        /// 获取当前数据岛批量处理器，找不到时抛出异常
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static DataIslandBatcher Get(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            object obj = runningContext.GetObject(nameof(DataIslandBatcher));
            if (obj != null && obj is DataIslandBatcher dataIslandBatcher)
            {
                return dataIslandBatcher;
            }
            throw new NotSupportedException($"{nameof(DataIslandBatcher)}不存在，请创建后再调用本方法。");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static bool Has(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.GetObject(nameof(DataIslandBatcher)) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public static ICommand Wrap(ICommand command)
        {
            ArgumentValidation.CheckNull(nameof(command), command);
            return new WrapCommand(new ICommand[] { command });
        }

        /// <summary>
        /// 确保用<see cref="DataIslandBatcher"/>包装命令，确保命令执行时能获取<see cref="DataIslandBatcher"/>
        /// </summary>
        /// <param name="commands"></param>
        /// <returns></returns>
        public static ICommand Wrap(params ICommand[] commands)
        {
            ArgumentValidation.CheckNull(nameof(commands), commands);
            return new WrapCommand(commands);
        }

        #region 释放非托管资源

        /// <summary>
        /// 
        /// </summary>
        ~DataIslandBatcher()
        {
            try
            {
                Dispose(false);
            }
            catch (InvalidOperationException)
            {
            }
        }

        /// <summary>
        /// 执行与释放或重置非托管资源相关的应用程序定义的任务。
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            // 防止Finalize调用
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (isDisposed)
            {
                return;
            }

            /*
             * 释放托管资源
             */
            if (disposing)
            {
                if (runningContext != null)
                {
                    // 从运行上下中注销数据岛批处理器
                    runningContext.SetObject(nameof(DataIslandBatcher), null);
                }
                runningContext = null;
            }

            /*
             * 释放非托管资源
             */

            isDisposed = true;
        }

        #endregion

        #region 包装命令

        /// <summary>
        /// 
        /// </summary>
        private sealed class WrapCommand : AbstractCommand
        {
            private readonly ICommand[] commands;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="commands"></param>
            public WrapCommand(ICommand[] commands)
            {
                this.commands = commands;
            }

            /// <summary>
            /// 
            /// </summary>
            protected override void Execute()
            {
                if (Has(RunningContext))
                {
                    foreach (var command in commands)
                    {
                        Execute(command);
                    }
                }
                else
                {
                    using (DataIslandBatcher dataIslandBatcher = OpenInherit(RunningContext, false))
                    {
                        foreach (var command in commands)
                        {
                            Execute(command);
                        }
                    }
                }
            }
        }

        #endregion
    }
}
