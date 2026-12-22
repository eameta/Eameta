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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Command;
using Ea.SysTasking;
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.FileStoring;

/// <summary>
/// 文件外部存储系统的补传任务处理器：把暂存在文件区本地目录的文件上传到外部存储，并回写“是否存在”
/// </summary>
[GuidAttribute("c2b8a9e4-6f1c-4d70-9c0e-8a5f3b2d7e61")] //03e4a9b8c26f704d9c0e8a5f3b2d7e61
internal sealed class FileStorageEnsureSysTaskHandler : ISysTaskHandler
{
    /// <summary>
    /// 载荷中文件索引标识的键名
    /// </summary>
    public const string PAYLOAD_FILE_INDEX_ID = "FileIndexId";

    /// <summary>
    /// 默认最大重试次数
    /// </summary>
    private const int DEFAULT_MAX_RETRY_COUNT = 5;

    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="task"></param>
    /// <returns></returns>
    public async Task ExecuteAsync(IRunningContext runningContext, SysTaskInstance task)
    {
        Comb fileIndexId = GetFileIndexId(task);
        FileIndexBentitySpec bentitySpec = BentitySpec.Get<FileIndexBentitySpec>(runningContext);

        if (!Inquiry.TryGet(runningContext, bentitySpec.EntityName, fileIndexId, out Edata data))
        {
            // 文件索引已被删除，任务自然结束
            Logger.Warn($"文件索引{fileIndexId}已不存在，跳过外部存储。");
            return;
        }

        if (data.GetInt32(bentitySpec.IsExistsBfield.EntityFieldName) == (int)NullableBoolean.True)
        {
            // 已完成外部存储（例如已被读取路径或其他节点补传过），幂等返回
            return;
        }

        IFileStorage fileStorage = bentitySpec.GetFileStorage(runningContext, data);
        bool result = await fileStorage.EnsureAsync(runningContext, fileIndexId);
        if (!result)
        {
            // 抛出异常，交给系统任务的重试机制处理
            throw new CodeException($"文件索引{fileIndexId}尚未完成外部存储，稍后重试。");
        }

        data[bentitySpec.IsExistsBfield.EntityFieldName] = true;
        EdataModifyCommand.Execute(runningContext, data);
    }

    /// <summary>
    /// 外部存储异步保存是否可用（系统任务表已配置且处理器已登记）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    internal static bool IsAvailable(IRunningContext runningContext)
    {
        if (!BentitySpec.TryGetValid<SysTaskBentitySpec>(runningContext, out _))
        {
            return false;
        }

        return runningContext.Kernel.TryGetTypeId(typeof(FileStorageEnsureSysTaskHandler), out Comb typeId)
            && SysTaskHandlerManager.GetInstance(runningContext.Kernel).TryGet(typeId, out _);
    }

    /// <summary>
    /// 登记一个补传任务（在提交后立即执行；失败由轮询任务重试）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="fileIndexId"></param>
    /// <param name="disk"></param>
    /// <returns>是否登记成功，未登记时调用方应退回同步保存</returns>
    internal static bool TryEnqueue(IRunningContext runningContext, Comb fileIndexId, FileDisk disk)
    {
        if (!IsAvailable(runningContext))
        {
            return false;
        }

        Comb typeId = runningContext.Kernel.GetTypeId(typeof(FileStorageEnsureSysTaskHandler));
        ISysTaskHandler handler = SysTaskHandlerManager.GetInstance(runningContext.Kernel).Get(typeId);

        PlainDictionary payload = new PlainDictionary();
        payload[PAYLOAD_FILE_INDEX_ID] = fileIndexId;

        SysTaskInstance task = SysTaskInstance.CreateForHandler(runningContext, handler, payload);
        task.Comment = $"文件索引{fileIndexId}外部存储（文件区{disk.Key}）";
        task.MaxRetryCount = DEFAULT_MAX_RETRY_COUNT;

        Principal principal = Principal.Current;
        if (principal.Identity != null && !principal.Identity.UserKey.IsEmpty)
        {
            task.UserKey = principal.Identity.UserKey;
        }

        runningContext.Service<ISysTaskService>().Create(runningContext, task);
        // 提交后立即在同一进程执行（暂存文件在本机，跨节点重试见文档说明）
        runningContext.TranscationEnd(new SysTaskCommand(task.Id));
        return true;
    }

    /// <summary>
    /// 从载荷中取文件索引标识
    /// </summary>
    /// <param name="task"></param>
    /// <returns></returns>
    private static Comb GetFileIndexId(SysTaskInstance task)
    {
        if (task.Payload == null || !task.Payload.Contains(PAYLOAD_FILE_INDEX_ID))
        {
            throw new CodeException($"文件外部存储任务{task.Id}缺少载荷“{PAYLOAD_FILE_INDEX_ID}”。");
        }

        object value = task.Payload[PAYLOAD_FILE_INDEX_ID];
        if (value is Comb comb)
        {
            return comb;
        }
        if (value is string text)
        {
            return Plain.DeserializeComb(text);
        }

        throw new CodeException($"文件外部存储任务{task.Id}的载荷“{PAYLOAD_FILE_INDEX_ID}”类型无效（{value?.GetType()}）。");
    }
}
