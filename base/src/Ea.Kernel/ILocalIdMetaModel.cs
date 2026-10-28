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
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ea;

/// <summary>
/// 本地Id模型接口，便于AI理解和使用模型
/// </summary>
public interface ILocalIdMetaModel
{
    /// <summary>
    /// 本地Id
    /// </summary>
    int LocalId
    {
        get;
        set;
    }

    /// <summary>
    /// 写入完全Id（类型+本地Id）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="writer"></param>
    void WriteTypeLocalId(IRunningContext runningContext, Utf8JsonWriter writer);
}
