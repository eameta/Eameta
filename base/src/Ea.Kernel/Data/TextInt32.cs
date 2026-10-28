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

using Ea.PlainSerialization;
using Ea.Properties;
using Ea.Xml;
using ReverseMarkdown.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data;

/// <summary>
/// 文本和整数，一般用于文本值后面带数量的应用，比如：返回一批文本的使用次数
/// </summary>
[XmlSerializable]
[GuidAttribute("37667e03-cc2a-456d-be73-a8a821a431c1")] //037e66372acc6d45be73a8a821a431c1
public sealed class TextInt32
{
    /// <summary>
    /// 
    /// </summary>
    public string Text
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public int Value
    {
        get;
        set;
    }
}
