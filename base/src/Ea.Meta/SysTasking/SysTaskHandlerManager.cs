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
using System.Linq;
using System.Reflection;
using System.Text;

namespace Ea.SysTasking;

/// <summary>
/// 系统任务处理器管理器，按类型的固定标识（<see cref="GuidAttribute"/>）登记与查找处理器
/// </summary>
internal sealed class SysTaskHandlerManager
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    private readonly Dictionary<Comb, ISysTaskHandler> handlers = new Dictionary<Comb, ISysTaskHandler>();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    private SysTaskHandlerManager(Kernel kernel)
    {
        foreach (Type handlerType in kernel.Extension.SimpleClass(typeof(ISysTaskHandler)).Types)
        {
            if (!kernel.TryGetTypeId(handlerType, out Comb typeId))
            {
                // 没有固定标识的处理器无法持久化到任务表，直接跳过
                Logger.Warn($"系统任务处理器{handlerType}缺少GuidAttribute，已忽略。");
                continue;
            }

            try
            {
                handlers[typeId] = kernel.CreateInstance<ISysTaskHandler>(handlerType);
            }
            catch (Exception ex)
            {
                Logger.Error($"系统任务处理器{handlerType}创建失败，已忽略。", ex);
            }
        }
    }

    /// <summary>
    /// 获取处理器管理器（同一内核共享一份）
    /// </summary>
    /// <param name="kernel"></param>
    /// <returns></returns>
    public static SysTaskHandlerManager GetInstance(Kernel kernel)
    {
        ArgumentValidation.CheckNull(nameof(kernel), kernel);
        return kernel.ObjectPool.GetSingleton<SysTaskHandlerManager>(() => new SysTaskHandlerManager(kernel));
    }

    /// <summary>
    /// 已登记的处理器
    /// </summary>
    public ICollection<ISysTaskHandler> Handlers
    {
        get { return handlers.Values; }
    }

    /// <summary>
    /// 按任务类型获取处理器，找不到时抛出异常
    /// </summary>
    /// <param name="taskType"></param>
    /// <returns></returns>
    public ISysTaskHandler Get(Comb taskType)
    {
        if (TryGet(taskType, out ISysTaskHandler handler))
        {
            return handler;
        }

        StringBuilder builder = new StringBuilder();
        foreach (KeyValuePair<Comb, ISysTaskHandler> item in handlers)
        {
            if (builder.Length > 0)
            {
                builder.Append(", ");
            }
            builder.Append(item.Value.GetType().FullName).Append('(').Append(item.Key).Append(')');
        }

        throw new CodeException($"找不到任务类型为“{taskType}”的系统任务处理器（已登记：{builder}）。");
    }

    /// <summary>
    /// 按任务类型尝试获取处理器
    /// </summary>
    /// <param name="taskType"></param>
    /// <param name="handler"></param>
    /// <returns></returns>
    public bool TryGet(Comb taskType, out ISysTaskHandler handler)
    {
        if (!taskType.IsEmpty)
        {
            return handlers.TryGetValue(taskType, out handler);
        }

        handler = null;
        return false;
    }
}
