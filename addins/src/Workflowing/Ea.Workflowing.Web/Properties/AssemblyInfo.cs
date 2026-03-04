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
