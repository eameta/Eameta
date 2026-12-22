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
using System.Threading.Tasks;
using Ea.Data;
using Ea.Globalization;
using Ea.Logging;

namespace Ea
{
    /// <summary>
    /// 运行上下文
    /// </summary>
    public interface IRunningContext: IDisposable
    {
        /// <summary>
        /// 运行上下文启动时间
        /// </summary>
        DateTime StartingTime
        {
            get;
        }

        /// <summary>
        /// 运行上下启动时间
        /// </summary>
        DateTimeOffset StartingTimeOffset
        {
            get;
        }

        /// <summary>
        /// 备注（主要用于事务处理）
        /// </summary>
        string Comment
        {
            get;
        }

        /// <summary>
        /// 内核
        /// </summary>
        Kernel Kernel
        {
            get;
        }

        /// <summary>
        /// 简单强类型数据转换器
        /// </summary>
        Plain Plain
        {
            get;
        }

        /// <summary>
        /// 日志上下文（这里为加速缓存）
        /// </summary>
        LogContext LogContext
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        ResourceManager Resource
        {
            get;
        }

        /// <summary>
        /// 开始事务模式
        /// </summary>
        /// <param name="comment"></param>
        /// <returns></returns>
        ITransactionalRunningContext BeginTransaction(string comment);

        /// <summary>
        /// 是否在事务中
        /// </summary>
        bool IsInTransaction
        {
            get;
        }

        /// <summary>
        /// 当前暂存目标事务标识；为空表示直接写入正式区
        /// </summary>
        Comb StagingTransactionId
        {
            get;
        }

        /// <summary>
        /// 获取执行器
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        T Actuator<T>();

        /// <summary>
        /// 获取执行器
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="subkey"></param>
        /// <returns></returns>
        T Actuator<T>(object subkey);

        /// <summary>
        /// 尝试释放执行器，正在事务中时不执行，不抛出异常（释放昂贵资源，比如：数据库连接等）
        /// </summary>
        void TryReleaseActuators();

        /// <summary>
        /// 获取服务
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        T Service<T>();

        /// <summary>
        /// 尝试获取服务，不自动创建（服务不存在或正在重启时返回空）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        T TryService<T>();

        /// <summary>
        /// 释放服务
        /// </summary>
        /// <typeparam name="T"></typeparam>
        void ReleaseService<T>();

        /// <summary>
        /// 进入元数据写锁（设计态元数据变更期间持有，事务结束时释放）。
        /// 写锁期间其它线程读取元数据需要等待。
        /// </summary>
        /// <returns>释放句柄（非事务场景由调用方释放）</returns>
        IDisposable EnterMetaWrite();

        #region 执行类

        /// <summary>
        /// 获取正在执行的命令，没有则返回空
        /// </summary>
        /// <returns></returns>
        public ICommand GetCurrentExecuting();

        /// <summary>
        /// 获取正在执行的根命令，没有则返回空
        /// </summary>
        /// <returns></returns>
        public ICommand GetRootExecuting();

        /// <summary>
        /// 在正在执行命令中查找符合条件的命令，找不到返回空
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public T FindExecuting<T>(Predicate<T> predicate) where T : ICommand;

        /// <summary>
        /// 执行命令
        /// </summary>
        /// <param name="command"></param>
        void Execute(ICommand command);

        /// <summary>
        /// 执行命令
        /// </summary>
        /// <param name="commands"></param>
        void Execute(params ICommand[] commands);

        /// <summary>
        /// 执行或加入事务后命令，当前为非事务时，直接执行
        /// </summary>
        /// <param name="command"></param>
        void TranscationEnd(ICommand command);

        /// <summary>
        /// 指定标识命令是否已执行
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        bool IsExecuted(string identity);

        #endregion

        #region 执行命令事件处理

        /// <summary>
        /// 执行命令前调用（比如：检查无限循环）
        /// </summary>
        /// <param name="command"></param>
        void OnExecutingCommand(ICommand command);

        /// <summary>
        /// 执行命令后调用
        /// </summary>
        /// <param name="command"></param>
        void OnExecutedCommand(ICommand command);

        #endregion

        #region 事务类

        /// <summary>
        /// 以事务方式执行命令
        /// </summary>
        /// <param name="command"></param>
        void Transact(ICommand command);

        /// <summary>
        /// 以事务方式执行命令
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="command"></param>
        void Transact(string comment, ICommand command);

        /// <summary>
        /// 以事务方式执行命令
        /// </summary>
        /// <param name="commands"></param>
        void Transact(params ICommand[] commands);

        /// <summary>
        /// 以事务方式执行命令
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="commands"></param>
        void Transact(string comment, params ICommand[] commands);

        /// <summary>
        /// 以事务方式执行指定方法
        /// </summary>
        /// <param name="comment"></param>
        /// <param name="handler"></param>
        void Transact(string comment, Action<ITransactionalRunningContext> handler);

        #endregion

        #region 存取对象方法

        /// <summary>
        /// 设置对象
        /// </summary>
        /// <param name="name">名称</param>
        /// <param name="value">值（允许为空）</param>
        void SetObject(string name, object value);

        /// <summary>
        /// 获取指定对象
        /// </summary>
        /// <param name="name"></param>
        /// <returns>找不到时返回null</returns>
        object GetObject(string name);

        /// <summary>
        /// 获取指定对象，没有时调用方法创建
        /// </summary>
        /// <param name="name"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        object GetObject(string name, Func<object> handler);

        /// <summary>
        /// 暂存设计中的主元模型（防止重复获取模型导致死循环）
        /// </summary>
        /// <param name="primaryMetaModel"></param>
        void SetTemporary(IPrimaryMetaModel primaryMetaModel);

        /// <summary>
        /// 获取暂存的设计中的主元模型
        /// </summary>
        /// <param name="metaPath"></param>
        /// <param name="primaryMetaModel"></param>
        /// <returns></returns>
        bool TryGetTemporary(string metaPath, out IPrimaryMetaModel primaryMetaModel);

        #endregion

        /// <summary>
        /// 获取资源文本
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        string GetString(object value);

        #region 数据岛相关

        /// <summary>
        /// 创建新数据岛，并绑定到运行上下文，并返回该数据岛
        /// </summary>
        /// <returns></returns>
        IDataIsland CreateDataIsland();

        /// <summary>
        /// 删除当前数据岛，如果当前没有数据岛，则抛出异常
        /// </summary>
        /// <returns></returns>
        IDataIsland DeleteDataIsland();

        /// <summary>
        /// 绑定已有数据岛到运行上下文，并返回该数据岛
        /// </summary>
        /// <param name="dataIslandId"></param>
        /// <returns></returns>
        IDataIsland BindDataIsland(Comb dataIslandId);

        /// <summary>
        /// 是否有数据岛
        /// </summary>
        /// <returns></returns>
        bool HasDataIsland();

        /// <summary>
        /// 获取已绑定到运行上下文的数据岛，没有则抛出异常
        /// </summary>
        /// <returns></returns>
        IDataIsland GetDataIsland();

        /// <summary>
        /// 确保运行上下文的数据岛，并返回（有则返回，没有则创建并返回）
        /// </summary>
        /// <returns></returns>
        IDataIsland EnsureDataIsland();

        /// <summary>
        /// 获取已绑定到运行上下文的数据岛，没有时返回空值
        /// </summary>
        /// <returns></returns>
        IDataIsland NullSafeGetDataIsland();

        /// <summary>
        /// 继承当前数据岛为事务型数据岛；如当前无数据岛，则新增空数据岛并继承空数据岛为事务型数据岛
        /// </summary>
        /// <returns></returns>
        /// <remarks>继承出的事务型数据岛为空数据岛，原数据岛为上一层</remarks>
        IDataIslandTransaction InheritDataIslandTransaction();

        /// <summary>
        /// 转换当前数据岛为事务型数据岛；如当前无数据岛，则新建数据岛并转换为事务型数据岛
        /// </summary>
        /// <returns></returns>
        /// <remarks>转换出的事务型数据岛为原数据岛的数据</remarks>
        IDataIslandTransaction ConvertDataIslandTransaction();

        /// <summary>
        /// 展平并保存当前数据岛
        /// </summary>
        /// <returns></returns>
        IDataIsland SaveDataIsland();

        /// <summary>
        /// 展平并保存当前数据岛
        /// </summary>
        /// <returns></returns>
        Task<IDataIsland> SaveDataIslandAsync();

        #endregion
    }
}
