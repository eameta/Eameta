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

using Ea.Data;
using Ea.Data.Command;
using Ea.Data.FileStoring;
using Ea.Expressive;
using System;
using System.Collections.Generic;

namespace Ea.FileStoring;

/// <summary>
/// 文件索引引用数维护：引用数 = 指向该索引的表文件行数
/// </summary>
/// <remarks>
/// 不用“存储值 ±1”的累加方式，而是按“实际行数 ± 本次增量”回写：
/// 一是存量数据里的引用数可能本来就是错的（旧逻辑只写过 1），按实际值算可以顺带纠正；
/// 二是结果只取决于当前数据，不会因为漏触发一次而永久偏移。
/// </remarks>
internal static class FileIndexReferenceCount
{
    /// <summary>
    /// 计算目标引用数（实际计数 + 增量，最小为 0）
    /// </summary>
    /// <param name="actualCount">当前真实的引用行数</param>
    /// <param name="delta">本次变更带来的增量（新增/换文件为 +1、解除引用为 -1、仅重算为 0）</param>
    /// <returns></returns>
    internal static int GetTargetCount(int actualCount, int delta)
    {
        int targetCount = actualCount + delta;
        return targetCount < 0 ? 0 : targetCount;
    }

    /// <summary>
    /// 计算文件索引当前的真实引用行数
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="fileIndexId"></param>
    /// <returns></returns>
    internal static int Calculate(IRunningContext runningContext, Comb fileIndexId)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        if (fileIndexId.IsEmpty)
        {
            return 0;
        }

        BentityFileBentitySpec bentityFileSpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
        return runningContext.Actuator<IDao>()
            .CreateCriteria(bentityFileSpec.EntityName)
            .Add(VariableExpression.Eq(bentityFileSpec.IndexBfield.EntitySicite.LocalIdFieldName, fileIndexId))
            .GetRecordCount();
    }

    /// <summary>
    /// 按“实际计数 + 增量”同步引用数（与存储值不同才回写，存量错误值随之纠正）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="fileIndexId"></param>
    /// <param name="delta"></param>
    internal static void Synchronize(IRunningContext runningContext, Comb fileIndexId, int delta)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        if (fileIndexId.IsEmpty)
        {
            return;
        }

        FileIndexBentitySpec bentitySpec = BentitySpec.Get<FileIndexBentitySpec>(runningContext);
        if (!Inquiry.TryGet(runningContext, bentitySpec.EntityName, fileIndexId, out Edata fileIndexData))
        {
            // 索引已被删除，无需维护
            return;
        }

        int targetCount = GetTargetCount(Calculate(runningContext, fileIndexId), delta);
        if (fileIndexData.GetInt32(bentitySpec.RefCountBfield.EntityFieldName) == targetCount)
        {
            return;
        }

        fileIndexData[bentitySpec.RefCountBfield.EntityFieldName] = targetCount;
        EdataModifyCommand.Execute(runningContext, fileIndexData);
    }

    /// <summary>
    /// 按数据状态给出需要同步的（文件索引，增量）清单
    /// </summary>
    /// <param name="status">表文件数据的状态</param>
    /// <param name="originalIndexId">变更前的文件索引（新增时为空；删除时为被删行指向的索引）</param>
    /// <param name="currentIndexId">变更后的文件索引（删除时为空）</param>
    /// <returns></returns>
    internal static IReadOnlyList<(Comb IndexId, int Delta)> GetSynchronizations(DataStatus status, Comb originalIndexId, Comb currentIndexId)
    {
        List<(Comb IndexId, int Delta)> results = new List<(Comb IndexId, int Delta)>();
        switch (status)
        {
            case DataStatus.New:
                // 新增：行还没落库，实际行数不含它，+1
                if (!currentIndexId.IsEmpty)
                {
                    results.Add((currentIndexId, 1));
                }
                break;

            case DataStatus.Existing:
                if (!currentIndexId.IsEmpty)
                {
                    if (!originalIndexId.IsEmpty && originalIndexId != currentIndexId)
                    {
                        // 换了文件：旧索引少一行（旧行还在库里，实际行数含它），新索引多一行
                        results.Add((originalIndexId, -1));
                        results.Add((currentIndexId, 1));
                    }
                    else
                    {
                        // 索引未变：按实际行数重算，顺带纠正历史错误值
                        results.Add((currentIndexId, 0));
                    }
                }
                break;

            case DataStatus.Deleting:
                // 删除：行还在库里，实际行数含它，-1
                if (!originalIndexId.IsEmpty)
                {
                    results.Add((originalIndexId, -1));
                }
                break;
        }
        return results;
    }
}
