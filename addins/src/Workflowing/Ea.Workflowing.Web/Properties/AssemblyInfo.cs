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

using Ea;
using Ea.Web.Css;
using Ea.Web.Script;
using Ea.Workflowing.Web.Properties;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// 有关程序集的一般信息由以下
// 控制。更改这些特性值可修改
// 与程序集关联的信息。
[assembly: AssemblyTitle("Ea.Workflowing.Web")]
[assembly: AssemblyDescription("")]
[assembly: Addin("0389b3ad857c54448c0835af8b60e1b9", typeof(Resources), AddinTypes.Web, new string[] { "037c3a6753a6184c8d8b808946025645" }, null)]

[assembly: ScriptResource("Ea.Workflowing.Web.Base.js",
    Children = new string[]
    {
        ".Ea.Workflowing.Web.Graph"
    })]


[assembly: CssResource("Ea.Workflowing.Web.Graph.css", CssType.NecessaryNormal, null)]
