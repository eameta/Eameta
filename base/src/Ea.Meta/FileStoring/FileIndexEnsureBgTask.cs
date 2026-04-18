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

using Ea.Background.Tasking;
using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Island;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.FileStoring;

/// <summary>
/// 确保文件索引的文件已存在（针对外部存储）
/// </summary>
[XmlSerializable]
[GuidAttribute("90969e03-0a0d-4da8-a95f-0f145b3ed46a")] //039e96900d0aa84da95f0f145b3ed46a
public sealed class FileIndexEnsureBgTask : EdataBgTask
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="taskItem"></param>
    protected override void DealWithItemImpl(IRunningContext runningContext, BgTaskItem taskItem)
    {
        foreach (string targetDataKeyString in taskItem.Content.Split(Formatter.COMMA_CHAR))
        {
            DataKey targetDataKey = Plain.DeserializeDataKey(targetDataKeyString);
            Edata targetData = Inquiry.Get(runningContext, targetDataKey);
            FileIndexBentitySpec bentitySpec = BentitySpec.Get<FileIndexBentitySpec>(runningContext);
            IFileStorage fileStorage = bentitySpec.GetFileStorage(runningContext, targetData);
            bool result = fileStorage.EnsureAsync(runningContext, targetData.Id).GetAwaiter().GetResult();
            targetData[bentitySpec.IsExistsBfield.EntityFieldName] = result;
            if (targetData.IsUpdated())
            {
                EdataModifyCommand.Execute(runningContext, targetData);
            }
        }
    }
}
