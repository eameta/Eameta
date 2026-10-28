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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Batch;

/// <summary>
/// 批处理查询
/// </summary>
public static class BatchProcessingInquiry
{
    /// <summary>
    /// 获取指定标识的后台任务
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="processingType"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    public static BatchProcessing Get(IRunningContext runningContext, Type processingType, Comb id)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckEmpty(nameof(id), id);

        BatchProcessingBentitySpec spec = BentitySpec.Get<BatchProcessingBentitySpec>(runningContext);
        Edata data = Inquiry.Get(runningContext, spec.EntityName, id);

        BatchProcessing bgTask = runningContext.Kernel.CreateInstance<BatchProcessing>(processingType);

        bgTask.Load(runningContext, data);
        return bgTask;
    }

    /// <summary>
    /// 获取指定标识的后台任务
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    public static BatchProcessing Get(IRunningContext runningContext, Comb id)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckEmpty(nameof(id), id);

        BatchProcessingBentitySpec spec = BentitySpec.Get<BatchProcessingBentitySpec>(runningContext);
        Edata data = Inquiry.Get(runningContext, spec.EntityName, id);

        string xml = data.GetString(spec.SerializationBfield.EntityFieldName);
        BatchProcessing bgTask = (BatchProcessing)XmlUtil.Deserialize(runningContext.Kernel, xml);

        bgTask.Id = data.Id;
        bgTask.Comment = data.GetString(spec.CommentBfield.EntityFieldName);
        bgTask.Load(runningContext, data);
        return bgTask;
    }

}
