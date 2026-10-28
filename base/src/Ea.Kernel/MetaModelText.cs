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
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Ea.Globalization;
using Ea.Xml;

namespace Ea;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[Guid("bbaca303-0263-48d8-80f7-0bf35f1c6c3c")] //03a3acbb6302d84880f70bf35f1c6c3c
public sealed class MetaModelText : AbstractText
{
    /// <summary>
    /// 
    /// </summary>
    public MetaModelKey Key
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="culture"></param>
    /// <returns></returns>
    protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
    {
        if (MetaUtil.GetModelManager(runningContext.Kernel).TryGet(runningContext, Key, out IMetaModel metaModel))
        {
            if (metaModel is IMetaModelDisplayName displayName)
            {
                return displayName.DisplayName.Get(runningContext, culture);
            }
        }
        return null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesignPrompt(IRunningContext runningContext)
    {
        return InnerGet(runningContext, Thread.CurrentThread.CurrentUICulture);
    }
}
