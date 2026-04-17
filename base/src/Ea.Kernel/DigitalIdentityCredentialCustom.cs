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

using Ea.Customization;
using Ea.Customization.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Ea;

/// <summary>
/// 
/// </summary>
public sealed class DigitalIdentityCredentialCustom : PlainStringCustom
{
    /// <summary>
    /// 对比数据库中的配置文件内容与硬盘上的配置文件内容，如果不一致，则用数据库中的文件替换掉硬盘
    /// </summary>
    /// <param name="runningContext"></param>
    public static bool Compare(IRunningContext runningContext)
    {
        DigitalIdentityCredentialCustom digitalIdentityCredentialCustom;
        if (CustomUtil.TryGet(runningContext, out digitalIdentityCredentialCustom))
        {
            // 对比文件内容并替换
            return FileUtil.MutexCompareAndWrite(runningContext.Kernel.Properties.Credential.FilePath, digitalIdentityCredentialCustom.Value);
        }
        return false;
    }
}
