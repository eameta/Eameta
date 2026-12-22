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
using Ea.Xml;

namespace Ea.Globalization;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("2fafa403-892b-4c6b-b384-49f956c0727c")] //03a4af2f2b896b4cb38449f956c0727c
public sealed class TypeText: AbstractText
{
    /// <summary>
    /// 
    /// </summary>
    public TypeText()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    public TypeText(Type value)
    {
        Value = value;
    }

    /// <summary>
    /// 
    /// </summary>
    public Type Value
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
        return Value == null ? null : runningContext.Kernel.Resource.GetString(Value, culture);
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
