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
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Ea.Data;
using Ea.Globalization;
using Ea.Logging;
using Ea.Meta;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class RunningContext : IRunningContext
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private Kernel kernel;
        private readonly DateTime startingTime;
        private readonly Hashtable objects = new Hashtable();
        private readonly Dictionary<string, IPrimaryMetaModel> temporaryPrimaryMetaModels = new Dictionary<string, IPrimaryMetaModel>();
        private bool disposed;
        private readonly ActuatorManager actuatorManager;
        private ITransactionalRunningContext currentTransaction;
        private readonly Stack<ICommand> executingCommands = new();
        private readonly List<ICommand> executedCommands = new();
        private readonly HashSet<string> executedCommandIdentities = new();
        private readonly List<ICommand> transactedCommands = new();
        // 事务提交后命令集合
        private readonly List<ICommand> transactionEndCommands = new();
        private readonly Stack<IDataIsland> dataIslands = new();
        // 正在执行中的命令数（不含后继子命令）
        private int executingCommandWithoutSubsequencesCount = 0;
        // 执行中的命令（不含后继子命令）数上限
        private const int ExecutingCommandMaxCount = 50;

        private LogContext logContextCache;

        /// <summary>
        /// 元数据写锁的持有句柄（当前运行上下文内有效）
        /// </summary>
        private IDisposable metaWriteHandle;

        /// <summary>
        /// 当前暂存目标事务标识（为空表示写正式区）
        /// </summary>
        private Comb stagingTransactionId;

        /// <summary>
        /// 暂存作用域内待重启的服务类型（为空表示不延迟重启）
        /// </summary>
        private HashSet<Type> stagingServiceTypes;

        /// <summary>
        /// 暂存作用域是否延迟重启
        /// </summary>
        private bool stagingRestartDeferred;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="comment"></param>
        internal RunningContext(Kernel kernel, string comment)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            this.kernel = kernel;
            startingTime = DateTimeUtil.PreciseNow();
            StartingTimeOffset = new DateTimeOffset(startingTime);
            LogContext.SetCurrent(kernel);
            string logKey = StringPool.Intern($"{nameof(RunningContext)} {comment}");
            Logger.Start(logKey, nameof(RunningContext));
            try
            {
                actuatorManager = new ActuatorManager(this, ActuatorFactoryManager.GetManager(kernel));
            }
            catch
            {
                // 创建出错时，闭合性能标签
                Logger.Stop();
                throw;
            }
        }

        /// <summary>
        /// 内核
        /// </summary>
        public Kernel Kernel
        {
            get { return kernel; }
        }

        /// <summary>
        /// 运行上下文启动时间
        /// </summary>
        public DateTime StartingTime
        {
            get { return startingTime; }
        }

        /// <summary>
        /// 运行上下文启动时间
        /// </summary>
        public DateTimeOffset StartingTimeOffset
        {
            get;
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comment
        {
            get;
            private set;
        }

        /// <summary>
        /// 简单强类型数据转换器
        /// </summary>
        public Plain Plain
        {
            get { return kernel.Plain; }
        }

        /// <summary>
        /// 日志上下文（缓存提速）
        /// </summary>
        public LogContext LogContext
        {
            get { return logContextCache ??= LogContext.Current; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ResourceManager Resource
        {
            get => kernel.Resource;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Actuator<T>()
        {
            return actuatorManager.Get<T>(null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="subkey"></param>
        /// <returns></returns>
        public T Actuator<T>(object subkey)
        {
            return actuatorManager.Get<T>(subkey);
        }

        /// <summary>
        /// 获取指定类型服务
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Service<T>()
        {
            return (T) kernel.Services.EnsureGet(this, typeof (T));
        }

        /// <summary>
        /// 尝试获取指定类型服务，不自动创建（服务不存在或正在重启时返回空）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T TryService<T>()
        {
            return (T) kernel.Services.TryGet(typeof (T));
        }

        /// <summary>
        /// 释放指定类型的服务
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public void ReleaseService<T>()
        {
            kernel.Services.Release(this, typeof (T));
        }

        /// <summary>
        /// 进入元数据写锁（设计态元数据变更期间持有，事务结束时释放）
        /// </summary>
        /// <returns></returns>
        public IDisposable EnterMetaWrite()
        {
            if (metaWriteHandle != null)
            {
                return metaWriteHandle;
            }

            metaWriteHandle = MetaDataLock.Get(kernel).Write();
            return metaWriteHandle;
        }

        /// <summary>
        /// 释放元数据写锁
        /// </summary>
        private void ReleaseMetaWrite()
        {
            IDisposable handle = metaWriteHandle;
            metaWriteHandle = null;
            if (handle != null)
            {
                handle.Dispose();
            }
        }

        #region 执行类

        /// <summary>
        /// 获取正在执行的命令，没有则返回空
        /// </summary>
        /// <returns></returns>
        public ICommand GetCurrentExecuting()
        {
            if (executingCommands.Count == 0)
            {
                return null;
            }
            return executingCommands.Peek();
        }

        /// <summary>
        /// 获取正在执行的根命令，没有则返回空
        /// </summary>
        /// <returns></returns>
        public ICommand GetRootExecuting()
        {
            return executingCommands.LastOrDefault();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public T FindExecuting<T>(Predicate<T> predicate) where T: ICommand
        {
            foreach(ICommand command in executingCommands)
            {
                if (command is T typeCommand && predicate(typeCommand))
                {
                    return typeCommand;
                }
            }
            return default;
        }

        /// <summary>
        /// 执行命令
        /// </summary>
        /// <param name="command"></param>
        public void Execute(ICommand command)
        {
            ArgumentValidation.CheckNull(nameof(command), command);
            InternalExecute(command);
        }

        /// <summary>
        /// 执行命令集合
        /// </summary>
        /// <param name="commands"></param>
        public void Execute(params ICommand[] commands)
        {
            if (commands.Length == 0)
            {
                return;
            }

            foreach (ICommand command in commands)
            {
                InternalExecute(command);
            }
        }

        /// <summary>
        /// 执行命令
        /// </summary>
        /// <param name="command"></param>
        internal void InternalExecute(ICommand command)
        {
            command.RunningContext = this;
            // 执行前压栈
            executingCommands.Push(command);
            try
            {
                command.Execute();
            }
            finally
            {
                // 执行后出栈
                executingCommands.Pop();
            }

            executedCommands.Add(command);
            if (command.Identity != null)
            {
                executedCommandIdentities.Add(command.Identity);
            }

            if (currentTransaction != null)
            {
                // 事务情况下，将当前命令注册到事务命令集合中，以便于回滚
                transactedCommands.Add(command);
            }
            else
            {
                // 非事务情况下，立即释放受当前命令影响的服务
                foreach (Type serviceType in CommandProfile.GetManager(kernel).Get(command.GetType()).InfectedServiceTypes)
                {
                    kernel.Services.Release(this, serviceType);
                }
            }
        }

        /// <summary>
        /// 执行或加入事务后命令，当前为非事务时，直接执行
        /// </summary>
        /// <param name="command"></param>
        public void TranscationEnd(ICommand command)
        {
            ArgumentValidation.CheckNull(nameof(command), command);

            if (currentTransaction != null)
            {
                transactionEndCommands.Add(command);
            }
            else
            {
                // 立即执行
                InternalExecute(command);
            }
        }

        /// <summary>
        /// 指定标识命令是否已执行
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public bool IsExecuted(string identity)
        {
            if (identity == null)
            {
                return false;
            }
            return executedCommandIdentities.Contains(identity);
        }

        #endregion

        /// <summary>
        /// 当前暂存目标事务标识（为空表示写正式区）
        /// </summary>
        public Comb StagingTransactionId
        {
            get { return stagingTransactionId; }
        }

        /// <summary>
        /// 是否处于延迟重启的暂存作用域
        /// </summary>
        internal bool IsStagingRestartDeferred
        {
            get { return stagingRestartDeferred; }
        }

        /// <summary>
        /// 进入暂存作用域（返回的对象释放时恢复原有暂存目标）
        /// </summary>
        /// <param name="transactionId">暂存目标事务标识</param>
        /// <param name="deferRestart">是否延迟到作用域结束时统一重启相关服务</param>
        /// <returns>作用域</returns>
        internal IDisposable EnterStaging(Comb transactionId, bool deferRestart = true)
        {
            Comb previousTransactionId = stagingTransactionId;
            HashSet<Type> previousServiceTypes = stagingServiceTypes;
            bool previousDeferred = stagingRestartDeferred;

            stagingTransactionId = transactionId;
            stagingServiceTypes = deferRestart ? new HashSet<Type>() : null;
            stagingRestartDeferred = deferRestart;
            return new StagingScope(this, previousTransactionId, previousServiceTypes, previousDeferred);
        }

        /// <summary>
        /// 登记暂存作用域内受影响的服务类型
        /// </summary>
        /// <param name="serviceType">服务类型</param>
        internal void AddStagingServiceType(Type serviceType)
        {
            if (serviceType == null || stagingServiceTypes == null)
            {
                return;
            }
            stagingServiceTypes.Add(serviceType);
        }

        /// <summary>
        /// 按元数据路径登记暂存作用域内受影响的服务类型
        /// </summary>
        /// <param name="metaPath">元数据路径</param>
        internal void AddStagingServiceTypeByPath(string metaPath)
        {
            if (String.IsNullOrEmpty(metaPath) || stagingServiceTypes == null)
            {
                return;
            }

            IPrimaryMetaModelProvider provider;
            if (MetaModelManager.GetInstance(kernel).TryGetProvider(metaPath, out provider) && provider.ServiceType != null)
            {
                stagingServiceTypes.Add(provider.ServiceType);
            }
        }

        /// <summary>
        /// 退出暂存作用域，恢复原有暂存目标，并在最外层统一重启受影响的服务
        /// </summary>
        /// <param name="previousTransactionId">进入前的暂存事务标识</param>
        /// <param name="previousServiceTypes">进入前的服务类型集合</param>
        /// <param name="previousDeferred">进入前的是否延迟重启</param>
        private void ExitStaging(Comb previousTransactionId, HashSet<Type> previousServiceTypes, bool previousDeferred)
        {
            HashSet<Type> currentServiceTypes = stagingServiceTypes;
            stagingTransactionId = previousTransactionId;
            stagingServiceTypes = previousServiceTypes;
            stagingRestartDeferred = previousDeferred;

            if (currentServiceTypes == null || currentServiceTypes.Count == 0)
            {
                return;
            }

            if (previousServiceTypes != null)
            {
                // 嵌套作用域：合并到外层，由最外层统一重启
                previousServiceTypes.UnionWith(currentServiceTypes);
                return;
            }

            // 最外层：统一重启一次
            Kernel.Services.Restart(this, currentServiceTypes);
        }

        /// <summary>
        /// 取运行上下文的内部实例（包装器时取被包装的实例）
        /// </summary>
        /// <param name="runningContext">运行上下文</param>
        /// <returns>内部实例；无法取到时返回 null</returns>
        internal static RunningContext UnwrapRunningContext(IRunningContext runningContext)
        {
            if (runningContext == null)
            {
                return null;
            }

            RunningContext context = runningContext as RunningContext;
            if (context != null)
            {
                return context;
            }

            RunningContextTransactionWrapper wrapper = runningContext as RunningContextTransactionWrapper;
            return wrapper == null ? null : wrapper.Inner;
        }

        /// <summary>
        /// 暂存作用域
        /// </summary>
        private sealed class StagingScope : IDisposable
        {
            private readonly RunningContext context;
            private readonly Comb previousTransactionId;
            private readonly HashSet<Type> previousServiceTypes;
            private readonly bool previousDeferred;
            private bool disposed;

            internal StagingScope(RunningContext context, Comb previousTransactionId, HashSet<Type> previousServiceTypes, bool previousDeferred)
            {
                this.context = context;
                this.previousTransactionId = previousTransactionId;
                this.previousServiceTypes = previousServiceTypes;
                this.previousDeferred = previousDeferred;
            }

            public void Dispose()
            {
                if (disposed)
                {
                    return;
                }
                disposed = true;
                context.ExitStaging(previousTransactionId, previousServiceTypes, previousDeferred);
            }
        }

        #region 事务类

        /// <summary>
        /// 尝试释放执行器，正在事务中时不执行，不抛出异常（释放昂贵资源，比如：数据库连接等）
        /// </summary>
        public void TryReleaseActuators()
        {
            if (currentTransaction != null)
            {
                // 事务中时，不释放
                return;
            }
            actuatorManager.Reload();
        }

        /// <summary>
        /// 启动事务（（注意重复启动事务时，返回的是初次启动的事务）
        /// </summary>
        /// <param name="comment"></param>
        /// <returns></returns>
        public ITransactionalRunningContext BeginTransaction(string comment)
        {
            if (currentTransaction != null)
            {
                ((RunningContextTransactionWrapper)currentTransaction).IncreaseInTransacting();
                return currentTransaction;
            }

            return new RunningContextTransactionWrapper(this, comment);
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsInTransaction
        {
            get => currentTransaction != null;
        }

        /// <summary>
        /// 提交事务
        /// </summary>
        public void CommitTransaction()
        {
            // 不支持提交事务
            throw new CodeException(Resources.Ex_Ea_RunningContext_CommitFailWhenTransactionIsNotStarting);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="trc"></param>
        /// <param name="comment"></param>
        private void OnTransactionCreated(ITransactionalRunningContext trc, string comment)
        {
            actuatorManager.EnableTransaction();
            currentTransaction = trc;
            transactedCommands.Clear();
            Comment = comment;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="executingEndCommand">执行事务后命令</param>
        private void OnTransactionEnd(bool executingEndCommand)
        {
            // 设置运行上下文为非事务状态
            actuatorManager.Reload();
            currentTransaction = null;

            // 事务结束（提交或回滚）后释放元数据写锁，确保写锁覆盖到事务提交
            ReleaseMetaWrite();

            // 执行事务后命令
            if (executingEndCommand && transactionEndCommands.Count > 0)
            {
                foreach(ICommand command in transactionEndCommands)
                {
                    InternalExecute(command);
                }
            }

            Comment = null;
        }

        #region 事务执行快捷方法

        /// <summary>
        /// 以事务方式执行命令
        /// </summary>
        /// <param name="command"></param>
        public void Transact(ICommand command)
        {
            Transact((string)null, command);
        }

        /// <summary>
        /// 以事务方式执行命令
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="command"></param>
        public void Transact(string comment, ICommand command)
        {
            ArgumentValidation.CheckNull(nameof(command), command);

            using (ITransactionalRunningContext runningContext = BeginTransaction(comment))
            {
                runningContext.Execute(command);
                runningContext.CommitTransaction();
            }
        }

        /// <summary>
        /// 以事务方式执行命令集合
        /// </summary>
        /// <param name="commands"></param>
        public void Transact(params ICommand[] commands)
        {
            Transact((string)null, commands);
        }

        /// <summary>
        /// 以事务方式执行命令集合
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="commands"></param>
        public void Transact(string comment, params ICommand[] commands)
        {
            if (commands.Length == 0)
            {
                return;
            }

            using (ITransactionalRunningContext runningContext = BeginTransaction(comment))
            {
                foreach (ICommand command in commands)
                {
                    runningContext.Execute(command);
                }
                runningContext.CommitTransaction();
            }
        }

        /// <summary>
        /// 以事务方式执行指定方法
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="handler"></param>
        public void Transact(string comment, Action<ITransactionalRunningContext> handler)
        {
            ArgumentValidation.CheckNull("handler", handler);
            using (ITransactionalRunningContext runningContext = BeginTransaction(comment))
            {
                handler(runningContext);
                runningContext.CommitTransaction();
            }
        }

        #endregion

        #endregion

        #region 执行命令事件处理

        /// <summary>
        /// 执行命令前调用（比如：检查无限循环）
        /// </summary>
        /// <param name="command"></param>
        void IRunningContext.OnExecutingCommand(ICommand command)
        {
            if (executingCommandWithoutSubsequencesCount >= ExecutingCommandMaxCount)
            {
                throw new EaException("运行中的命令数量超过上限，请检查是否存在无限循环！");
            }
            executingCommandWithoutSubsequencesCount++;
        }

        /// <summary>
        /// 执行命令后调用
        /// </summary>
        /// <param name="command"></param>
        void IRunningContext.OnExecutedCommand(ICommand command)
        {
            executingCommandWithoutSubsequencesCount--;
        }

        #endregion

        #region 存取对象方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value">值（允许为空）</param>
        public void SetObject(string name, object value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            objects[name] = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns>找不到时返回null</returns>
        public object GetObject(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return objects[name];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public object GetObject(string name, Func<object> handler)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            ArgumentValidation.CheckNull(nameof(handler), handler);

            object result = objects[name];
            if (result == null)
            {
                if (objects.ContainsKey(name))
                {
                    return result;
                }

                objects[name] = (result = handler());
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="primaryMetaModel"></param>
        public void SetTemporary(IPrimaryMetaModel primaryMetaModel)
        {
            ArgumentValidation.CheckNull(nameof(primaryMetaModel), primaryMetaModel);
            temporaryPrimaryMetaModels[primaryMetaModel.MetaPath] = primaryMetaModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaPath"></param>
        /// <param name="primaryMetaModel"></param>
        /// <returns></returns>
        public bool TryGetTemporary(string metaPath, out IPrimaryMetaModel primaryMetaModel)
        {
            ArgumentValidation.CheckEmpty(nameof(metaPath), metaPath);
            return temporaryPrimaryMetaModels.TryGetValue(metaPath, out primaryMetaModel);
        }

        #endregion

        #region 获取文本资源

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        string IRunningContext.GetString(object value)
        {
            return Kernel.Resource.GetString(value);
        }

        #endregion

        #region 数据岛

        /// <summary>
        /// 创建初始数据岛
        /// </summary>
        /// <returns></returns>
        public IDataIsland CreateDataIsland()
        {
            IDataIsland dataIsland = Service<IDataIslandService>().Create(this);
            dataIslands.Push(dataIsland);
            return dataIsland;
        }

        /// <summary>
        /// 删除当前数据岛
        /// </summary>
        /// <returns></returns>
        public IDataIsland DeleteDataIsland()
        {
            if(dataIslands.Count == 0)
            {
                throw new ArgumentException("Data islands is empty.");
            }
            return dataIslands.Pop();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataIslandId"></param>
        /// <returns></returns>
        public IDataIsland BindDataIsland(Comb dataIslandId)
        {
            ArgumentValidation.CheckEmpty(nameof(dataIslandId), dataIslandId);
            IDataIsland dataIsland = Service<IDataIslandService>().Get(this, dataIslandId);
            dataIslands.Push(dataIsland);
            return dataIsland;
        }

        /// <summary>
        /// 是否有数据岛
        /// </summary>
        /// <returns></returns>
        public bool HasDataIsland()
        {
            return dataIslands.Count > 0;
        }

        /// <summary>
        /// 获取当前数据岛，没有时抛出异常
        /// </summary>
        /// <returns></returns>
        public IDataIsland GetDataIsland()
        {
            if (dataIslands.Count == 0)
            {
                throw new DataIslandException("Haven't initialed DataIsland!");
            }
            return dataIslands.Peek();
        }

        /// <summary>
        /// 确保运行上下文的数据岛，并返回（有则返回，没有则创建并返回）
        /// </summary>
        /// <returns></returns>
        public IDataIsland EnsureDataIsland()
        {
            if (dataIslands.Count == 0)
            {
                return CreateDataIsland();
            }
            return dataIslands.Peek();
        }

        /// <summary>
        /// 获取当前数据岛，没有时返回空值
        /// </summary>
        /// <returns></returns>
        public IDataIsland NullSafeGetDataIsland()
        {
            if (dataIslands.Count == 0)
            {
                return null;
            }
            return dataIslands.Peek();
        }

        /// <summary>
        /// 包装当前数据岛为事务型数据岛；如当前无数据岛，则新增数据岛并包装为事务型数据岛
        /// </summary>
        /// <returns></returns>
        /// <remarks>包装出的事务型数据岛为空数据岛，原数据岛为上一层</remarks>
        public IDataIslandTransaction InheritDataIslandTransaction()
        {
            if (dataIslands.Count == 0)
            {
                CreateDataIsland();
            }
            IDataIslandTransaction dataIslandTransaction = new DataIslandTransaction(dataIslands.Pop());
            dataIslands.Push(dataIslandTransaction);
            return dataIslandTransaction;
        }

        /// <summary>
        /// 确保转换当前数据岛为事务型数据岛。当前已是，直接返回；当前不是则封装为事务型；如当前无数据岛，则新建数据岛并转换为事务型数据岛
        /// </summary>
        /// <returns></returns>
        /// <remarks>转换出的事务型数据岛为原数据岛的数据</remarks>
        public IDataIslandTransaction ConvertDataIslandTransaction()
        {
            IDataIslandTransaction dataIslandTransaction;
            if (dataIslands.Count == 0)
            {
                // 为空则直接新建
                CreateDataIsland();
                dataIslandTransaction = new DataIslandTransaction(dataIslands.Pop());
                dataIslands.Push(dataIslandTransaction);
            }
            else
            {
                IDataIsland dataIsland = dataIslands.Pop();
                if (dataIsland is IDataIslandTransaction dit)
                {
                    // 当前已经是事务型数据岛，直接返回即可
                    dataIslandTransaction = dit;
                }
                else
                {
                    // 转换当前数据岛为事务型数据岛
                    DataIslandTransaction ndit = new DataIslandTransaction(new DataIsland(dataIsland.Id, dataIsland.Creator));
                    ((DataIsland)dataIsland).RecurseOriginal(did =>
                    {
                        ndit.InsertInternal(did);
                    });
                    dataIslandTransaction = ndit;
                }
                dataIslands.Push(dataIslandTransaction);
            }
            return dataIslandTransaction;
        }

        /// <summary>
        /// 持久化数据岛，并展平所有事务封装
        /// </summary>
        /// <returns></returns>
        public IDataIsland SaveDataIsland()
        {
            IDataIsland dataIsland = GetDataIsland();

            // 展平事务并保存
            Service<IDataIslandService>().Save(this, dataIsland);

            IDataIsland root = dataIsland;
            while (root is IDataIslandTransaction)
            {
                root = ((IDataIslandTransaction)root).Parent;
            }

            if (root != dataIsland)
            {
                // 替换为展平事务后的数据岛
                dataIslands.Pop();
                dataIslands.Push(root);
            }
            return root;
        }

        /// <summary>
        /// 持久化数据岛，并展平所有事务封装
        /// </summary>
        /// <returns></returns>
        public async Task<IDataIsland> SaveDataIslandAsync()
        {
            IDataIsland dataIsland = GetDataIsland();

            // 展平事务并保存
            await Service<IDataIslandService>().SaveAsync(this, dataIsland);

            IDataIsland root = dataIsland;
            while (root is IDataIslandTransaction)
            {
                root = ((IDataIslandTransaction)root).Parent;
            }

            if (root != dataIsland)
            {
                // 替换为展平事务后的数据岛
                dataIslands.Pop();
                dataIslands.Push(root);
            }
            return root;
        }

        #endregion

        #region 释放相关服务

        /// <summary>
        /// 释放相关服务
        /// </summary>
        /// <param name="restart"></param>
        private void ReleaseServices(bool restart)
        {
            CommandProfileManager manager = CommandProfile.GetManager(kernel);
            HashSet<Type> serviceTypes = new HashSet<Type>();

            foreach (ICommand command in executedCommands)
            {
                foreach (Type serviceType in manager.Get(command.GetType()).InfectedServiceTypes)
                {
                    serviceTypes.Add(serviceType);
                }
            }

            if (restart)
            {
                // 原子重启：重启期间其它线程对相关服务的获取会等待，重启成功后才提交事务
                kernel.Services.Restart(this, serviceTypes);
                return;
            }

            foreach (Type serviceType in serviceTypes)
            {
                kernel.Services.Release(this, serviceType);
            }
        }

        #endregion

        #region 释放资源

        /// <summary>
        /// 
        /// </summary>
        void IDisposable.Dispose()
        {
            try
            {
                Dispose(true);
                GC.SuppressFinalize(this);
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        ~RunningContext()
        {
            // 析构函数不释放托管资源
            Dispose(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (disposed)
            {
                return;
            }

            // 释放托管资源
            if (disposing)
            {
                // 清空所有已执行命令的运行上下文
                foreach (ICommand command in executedCommands)
                {
                    command.RunningContext = null;
                }
                executedCommands.Clear();

                // 释放执行器
                try
                {
                    actuatorManager.Reload();
                }
                catch(Exception ex)
                {
                    // 在释放资源时出错，忽略异常
                    Logger.Error("Actuator manager reload error.", ex);
                }

                if (currentTransaction != null)
                {
                    Logger.Error("Current transaction was not disposed.");
                }

                kernel = null;
            }

            // 释放非托管资源
            disposed = true;
        }

        #endregion

        #region 事务处理器封装

        /// <summary>
        /// 事务处理器封装
        /// </summary>
        internal sealed class RunningContextTransactionWrapper : ITransactionalRunningContext
        {
            private readonly RunningContext runningContext;

            /// <summary>
            /// 被包装的运行上下文
            /// </summary>
            internal RunningContext Inner
            {
                get { return runningContext; }
            }
            private readonly string comment;
            private bool committed;
            /// <summary>
            /// 当前正在进行中的事务数（因为事务虽然可以重复发起，但实际处理时仅有一个，只是事务数在增加而已）
            /// </summary>
            private int inTransacting;

            /// <summary>
            /// 事务处理器封装
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="comment"></param>
            public RunningContextTransactionWrapper(RunningContext runningContext, string comment)
            {
                string[] logTags = string.IsNullOrEmpty(comment)
                    ? new string[] { nameof(ITransactionalRunningContext) }
                    : new string[] { nameof(ITransactionalRunningContext), comment };
                Logger.Start(nameof(RunningContextTransactionWrapper), logTags);
                try
                {
                    this.runningContext = runningContext;
                    this.comment = comment;
                    inTransacting = 1;
                    runningContext.OnTransactionCreated(this, comment);
                }
                catch
                {
                    // 确保异常情况下闭合计时标签
                    Logger.Stop();
                    throw;
                }
            }

            /// <summary>
            /// 增加进行中的事务数
            /// </summary>
            public void IncreaseInTransacting()
            {
                inTransacting++;
            }

            /// <summary>
            /// 减少进行中的事务数
            /// </summary>
            /// <returns></returns>
            private int DecreaseInTransaction()
            {
                inTransacting--;
                return inTransacting;
            }

            /// <summary>
            /// 
            /// </summary>
            DateTime IRunningContext.StartingTime
            {
                get { return runningContext.StartingTime; }
            }

            /// <summary>
            /// 
            /// </summary>
            DateTimeOffset IRunningContext.StartingTimeOffset
            {
                get => runningContext.StartingTimeOffset;
            }

            /// <summary>
            /// 
            /// </summary>
            string IRunningContext.Comment
            {
                get { return comment; }
            }

            /// <summary>
            /// 
            /// </summary>
            Kernel IRunningContext.Kernel
            {
                get { return runningContext.Kernel; }
            }

            /// <summary>
            /// 
            /// </summary>
            Plain IRunningContext.Plain
            {
                get { return runningContext.Plain; }
            }

            /// <summary>
            /// 
            /// </summary>
            ResourceManager IRunningContext.Resource
            {
                get => runningContext.Resource;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="value"></param>
            /// <returns></returns>
            string IRunningContext.GetString(object value)
            {
                return runningContext.Kernel.Resource.GetString(value);
            }

            /// <summary>
            /// 
            /// </summary>
            LogContext IRunningContext.LogContext
            {
                get { return runningContext.LogContext; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="comment"></param>
            /// <returns></returns>
            ITransactionalRunningContext IRunningContext.BeginTransaction(string comment)
            {
                return runningContext.BeginTransaction(comment);
            }

            /// <summary>
            /// 
            /// </summary>
            Comb IRunningContext.StagingTransactionId
            {
                get { return runningContext.StagingTransactionId; }
            }

            bool IRunningContext.IsInTransaction
            {
                get => true;
            }

            /// <summary>
            /// 
            /// </summary>
            void ITransactionalRunningContext.CommitTransaction()
            {
                if (inTransacting > 1)
                {
                    // 还有事务运行，不执行提交
                    return;
                }

                committed = true;
                bool rollbackable = true;
                bool success = false;
                try
                {
                    runningContext.ReleaseServices(true);
                    rollbackable = false;
                    runningContext.actuatorManager.Commit();
                    success = true;
                }
                catch (Exception ex)
                {
                    Logger.Error("Fail to commit transcation.", ex);
                    // 回滚事务
                    if (rollbackable)
                    {
                        Rollback();
                    }
                    throw;
                }
                finally
                {
                    // 设置运行上下文为非事务状态
                    runningContext.OnTransactionEnd(success);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <typeparam name="T"></typeparam>
            /// <returns></returns>
            T IRunningContext.Actuator<T>()
            {
                return runningContext.Actuator<T>();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <typeparam name="T"></typeparam>
            /// <param name="subkey"></param>
            /// <returns></returns>
            T IRunningContext.Actuator<T>(object subkey)
            {
                return runningContext.Actuator<T>(subkey);
            }

            /// <summary>
            /// 
            /// </summary>
            void IRunningContext.TryReleaseActuators()
            {
                runningContext.TryReleaseActuators();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <typeparam name="T"></typeparam>
            /// <returns></returns>
            T IRunningContext.Service<T>()
            {
                return runningContext.Service<T>();
            }

            /// <summary>
            /// 尝试获取指定类型服务，不自动创建（服务不存在或正在重启时返回空）
            /// </summary>
            /// <typeparam name="T"></typeparam>
            /// <returns></returns>
            T IRunningContext.TryService<T>()
            {
                return runningContext.TryService<T>();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <typeparam name="T"></typeparam>
            void IRunningContext.ReleaseService<T>()
            {
                runningContext.ReleaseService<T>();
            }

            /// <summary>
            /// 进入元数据写锁（转发到内部运行上下文）
            /// </summary>
            /// <returns></returns>
            IDisposable IRunningContext.EnterMetaWrite()
            {
                return runningContext.EnterMetaWrite();
            }

            /// <summary>
            /// 获取正在执行的命令，没有则返回空
            /// </summary>
            /// <returns></returns>
            ICommand IRunningContext.GetCurrentExecuting()
            {
                return runningContext.GetCurrentExecuting();
            }

            /// <summary>
            /// 获取正在执行的根命令，没有则返回空
            /// </summary>
            /// <returns></returns>
            ICommand IRunningContext.GetRootExecuting()
            {
                return runningContext.GetRootExecuting();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <typeparam name="T"></typeparam>
            /// <param name="predicate"></param>
            /// <returns></returns>
            T IRunningContext.FindExecuting<T>(Predicate<T> predicate)
            {
                return runningContext.FindExecuting(predicate);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="command"></param>
            void IRunningContext.Execute(ICommand command)
            {
                runningContext.Execute(command);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="commands"></param>
            void IRunningContext.Execute(params ICommand[] commands)
            {
                runningContext.Execute(commands);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="command"></param>
            void IRunningContext.TranscationEnd(ICommand command)
            {
                runningContext.TranscationEnd(command);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="identity"></param>
            /// <returns></returns>
            bool IRunningContext.IsExecuted(string identity)
            {
                return runningContext.IsExecuted(identity);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="command"></param>
            void IRunningContext.Transact(ICommand command)
            {
                runningContext.Execute(command);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="comment"></param>
            /// <param name="command"></param>
            void IRunningContext.Transact(string comment, ICommand command)
            {
                runningContext.Execute(command);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="commands"></param>
            void IRunningContext.Transact(params ICommand[] commands)
            {
                runningContext.Execute(commands);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="comment"></param>
            /// <param name="commands"></param>
            void IRunningContext.Transact(string comment, params ICommand[] commands)
            {
                runningContext.Execute(commands);
            }

            /// <summary>
            /// 以事务方式执行指定方法
            /// </summary>
            /// <param name="comment"></param>
            /// <param name="handler"></param>
            public void Transact(string comment, Action<ITransactionalRunningContext> handler)
            {
                handler(this);
            }

            #region 执行命令事件处理

            /// <summary>
            /// 执行命令前调用（比如：检查无限循环）
            /// </summary>
            /// <param name="command"></param>
            void IRunningContext.OnExecutingCommand(ICommand command)
            {
                ((IRunningContext)runningContext).OnExecutingCommand(command);
            }

            /// <summary>
            /// 执行命令后调用
            /// </summary>
            /// <param name="command"></param>
            void IRunningContext.OnExecutedCommand(ICommand command)
            {
                ((IRunningContext)runningContext).OnExecutedCommand(command);
            }

            #endregion

            /// <summary>
            /// 
            /// </summary>
            /// <param name="name"></param>
            /// <param name="value"></param>
            void IRunningContext.SetObject(string name, object value)
            {
                runningContext.SetObject(name, value);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="name"></param>
            /// <returns></returns>
            object IRunningContext.GetObject(string name)
            {
                return runningContext.GetObject(name);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="name"></param>
            /// <param name="handler"></param>
            /// <returns></returns>
            object IRunningContext.GetObject(string name, Func<object> handler)
            {
                return runningContext.GetObject(name, handler);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="primaryMetaModel"></param>
            void IRunningContext.SetTemporary(IPrimaryMetaModel primaryMetaModel)
            {
                runningContext.SetTemporary(primaryMetaModel);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="metaPath"></param>
            /// <param name="primaryMetaModel"></param>
            /// <returns></returns>
            bool IRunningContext.TryGetTemporary(string metaPath, out IPrimaryMetaModel primaryMetaModel)
            {
                return runningContext.TryGetTemporary(metaPath, out primaryMetaModel);
            }

            /// <summary>
            /// 创新新的数据岛，并绑定数据岛到运行上下文
            /// </summary>
            /// <returns></returns>
            public IDataIsland CreateDataIsland()
            {
                return runningContext.CreateDataIsland();
            }

            /// <summary>
            /// 删除当前数据岛
            /// </summary>
            /// <returns></returns>
            public IDataIsland DeleteDataIsland()
            {
                return runningContext.DeleteDataIsland();
            }

            /// <summary>
            /// 绑定数据岛到运行上下文
            /// </summary>
            /// <param name="dataIslandId"></param>
            /// <returns></returns>
            public IDataIsland BindDataIsland(Comb dataIslandId)
            {
                return runningContext.BindDataIsland(dataIslandId);
            }

            /// <summary>
            /// 是否有数据岛
            /// </summary>
            /// <returns></returns>
            public bool HasDataIsland()
            {
                return runningContext.HasDataIsland();
            }

            /// <summary>
            /// 获取已绑定到运行上下文的数据岛
            /// </summary>
            /// <returns></returns>
            public IDataIsland GetDataIsland()
            {
                return runningContext.GetDataIsland();
            }

            /// <summary>
            /// 确保运行上下文的数据岛，并返回（有则返回，没有则创建并返回）
            /// </summary>
            /// <returns></returns>
            public IDataIsland EnsureDataIsland()
            {
                return runningContext.EnsureDataIsland();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public IDataIsland NullSafeGetDataIsland()
            {
                return runningContext.NullSafeGetDataIsland();
            }

            /// <summary>
            /// 
            /// </summary>
            public IDataIslandTransaction InheritDataIslandTransaction()
            {
                return runningContext.InheritDataIslandTransaction();
            }

            /// <summary>
            /// 
            /// </summary>
            public IDataIslandTransaction ConvertDataIslandTransaction()
            {
                return runningContext.ConvertDataIslandTransaction();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public IDataIsland SaveDataIsland()
            {
                return runningContext.SaveDataIsland();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public async Task<IDataIsland> SaveDataIslandAsync()
            {
                return await runningContext.SaveDataIslandAsync();
            }

            /// <summary>
            /// 
            /// </summary>
            private void Rollback()
            {
                try
                {
                    // 逆序逐一回滚实现了回滚接口的命令
                    List<ICommand> commands = runningContext.transactedCommands;
                    for (int i = commands.Count - 1; i >= 0; i--)
                    {
                        IUndoableCommand undoable = commands[i] as IUndoableCommand;
                        if (undoable != null)
                        {
                            try
                            {
                                undoable.Undo();
                            }
                            catch(Exception ex)
                            {
                                // 这里再抛异常不合适，不方便排查真正的错误，只能记录日志
                                Logger.Error(string.Format("Transaction rollback command \"{0}\" error.", undoable.GetType()), ex);
                            }
                        }
                    }
                }
                finally
                {
                    runningContext.actuatorManager.Rollback();
                    runningContext.ReleaseServices(false);
                    Logger.Info("Roll back the transaction.");
                }
            }

            #region 释放资源

            /// <summary>
            /// 
            /// </summary>
            void IDisposable.Dispose()
            {
                // 还有其它事务在执行，不执行资源释放
                if (DecreaseInTransaction() > 0)
                {
                    Logger.Stop();
                    return;
                }

                try
                {
                    if (!committed)
                    {
                        // 回滚事务
                        Rollback();
                    }
                }
                finally
                {
                    try
                    {
                        // 结束运行上下文的事务状态
                        runningContext.OnTransactionEnd(false);
                    }
                    finally
                    {
                        Logger.Stop();
                    }
                }
            }

            #endregion
        }

        #endregion
    }
}