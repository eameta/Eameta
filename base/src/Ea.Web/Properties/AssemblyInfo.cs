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
using System.Reflection;
using System.Runtime.CompilerServices;
using Ea;
using Ea.Web;
using Ea.Web.Css;
using Ea.Web.Properties;
using Ea.Web.Resource;
using Ea.Web.Script;

// 有关程序集的常规信息通过下列属性集
// 控制。更改这些属性值可修改
// 与程序集关联的信息。

[assembly: AssemblyTitle("Ea.Web")]
[assembly: AssemblyDescription("")]
[assembly: Addin("036c9958e5f0f9498034391b363b4b0a", typeof (Resources), AddinTypes.Web, null, null)]
[assembly: InternalsVisibleTo("Ea.Web.Tests, PublicKey=0024000004800000940000000602000000240000525341310004000001000100157cb1ead330c03e2498df396fa89f194945dad7ff81255e20ac39aef854b52afd0db70b009f94114bc913afaf9b1ffe3636c68f8b34848ba2ea9c59fc7a63ef67820794bd7144c09e8759a2b10218845c9cf986cf62c3c154d6ded942881a53a438367318d75056bcc3dd59954caa90b5200db8404298e525a5d6677ebfedc2")]
[assembly: InternalsVisibleTo("Ea.Design.Web, PublicKey=0024000004800000940000000602000000240000525341310004000001000100157cb1ead330c03e2498df396fa89f194945dad7ff81255e20ac39aef854b52afd0db70b009f94114bc913afaf9b1ffe3636c68f8b34848ba2ea9c59fc7a63ef67820794bd7144c09e8759a2b10218845c9cf986cf62c3c154d6ded942881a53a438367318d75056bcc3dd59954caa90b5200db8404298e525a5d6677ebfedc2")]

// jquery.js
[assembly: ScriptResource("Ea.Web.Resources.jquery.js", true,
    Children = new string[] {
        "appendix",
        "cls",
        "ba-throttle-debounce",
        "rangyinputs",
        "easing",
        "sortable",
        // tagify
        ".Ea.Web.Resources.tagify",
        // bootstrap引入，用于弹出层控制，如下拉框、提示框等
        ".Ea.Web.Resources.popper",
        // 图片查看
        ".Ea.Web.Resources.viewer",
        // 全屏
        ".Ea.Web.Resources.screenfull",
        // 日志组件（带级别控制）
        ".Ea.Web.Resources.loglevel"
    })]
// bootstrap.bundle.js
[assembly: ScriptResource("Ea.Web.Resources.bootstrap.bundle.js", true,
    Requires = new string[] { "Ea.Web.Resources.jquery.js" },
    Children = new string[] {
        ".Ea.Web.Resources.flatpickr",
        ".Ea.Web.Resources.bootstrap-select",
        ".Ea.Web.Resources.bootstrap-select.lang"
    })]
// Ea.js
[assembly: ScriptResource("Ea.Web.Resources.Ea.js", true,
    Requires = new string[] { "Ea.Web.Resources.jquery.js" },
    Children = new string[] {
        "minimum",
        // 下面的顺序不要调整，因为顺序是按依赖关系来的
        "Md5",
        "Api",
        "Authentication",
        "Authorization",
        "Logout",
        "PageAccessor",
        "PageInfo",
        "FrameInfo",
        "FrameManager",
        "Page",
        "Open",
        "Modal",
        // 链接右键菜单（在对话框、新标签、新窗口中打开）
        "LinkMenu",
        "Alert",
        "Confirm",
        "Forbid",
        "Prompt",
        "SourceViewer",
        "Select",
        "Toast",
        "PageLoading",

        "ExpressionInsert",
        "ExpressionInsert.BentityTab",
        "ExpressionInsert.FunctionTab",
        "ExpressionInsert.SpecialTab",

        "PatternedConditionEdit",
        "PatternedConditionEdit.BentityTab",
        "PatternedConditionEdit.SpecialTab",

        "OrdersEdit"
    })]
// Ea.Data.js
[assembly: ScriptResource("Ea.Web.Resources.Ea.Data.js", true,
    Requires = new string[] { "Ea.Web.Resources.Ea.js" },
    Children = new string[] {
        "Bentity",
        "BentityScalar",
        "BiciteBfieldInput",
        "BooleanBfieldCheckBox",
        "BooleanBfieldRadioList",
        "CiteDropdown",
        "DataIdInput",
        "DateTimeBfieldInput",
        "DateTimeBfieldRollInput",
        "DecimalBfieldInput",
        // 可编辑表格
        "DynamicTable",
        "DynamicTableCursors",
        "DynamicTableEvents",
        "DynamicTableColumn",
        "DynamicTableBfieldColumn",
        "DynamicTableFieldBfieldInputColumn",
        "DynamicTableBooleanBfieldColumn",
        "DynamicTableDateTimeBfieldColumn",
        "DynamicTableIntCiteBfieldColumn",
        "DynamicTableNumericBfieldColumn",
        "DynamicTableSiciteBfieldColumn",
        "DynamicTableTextBfieldColumn",

        // IEdataChoice数据收集器，用于批量选择数据
        "EdataChoiceCollector",
        "EnumBfieldSelect",

        "FileBfield",
        "FileListBfield",
        "Int32BfieldInput",
        "Int64BfieldInput",
        "IntCiteBfieldSelect",
        "IntCiteBfieldRadioList",
        "Island",
        "Island.ExpressionPool",
        "Island.Events",
        "Island.EdataEvents",
        "Island.EdataFieldEvents",
        "Island.ExpressionEvents",
        "Island.Batcher",
        "MetaEnumBfieldSelect",
        "MetaTextEnumBfieldSelect",
        "MoneyBfieldInput",
        "MultiBiciteBfieldInput",
        "MultiSiciteBfieldInput",
        "SiciteBfieldInput",
        "SiciteBfieldSelect",
        "Suggest",
        "TextBfieldInput"
    })]

// Ea.UI.js
[assembly: ScriptResource("Ea.Web.Resources.Ea.UI.js", true,
    Requires = new string[] { "Ea.Web.Resources.Ea.js", "Ea.Web.Resources.bootstrap.bundle.js" },
    Children = new string[] {
        "bpButton",
        "DropdownCheckBoxList",
        "Focus",
        "listActive",
        "mdiHead",
        "multipleButton",
        "OneDimCellPanel",
        "Pagination",
        "ScrollPanel",
        "SelectTransfer",
        "Sortable",
        "Switch",
        "tableEa",
        "tableFrozen",
        "tableAdjustment",
        "tableIndividuality",
        "tableFilter",
        "tableTree",
        "fieldsetListFilter",
        "Tabs",
        "TreeView",
        "UlTreeView",
        "Upload",
        "ValueDisplayPopup"
    })]
// Ea.Mdi.js
[assembly: ScriptResource("Ea.Web.Mold.Ea.Mdi.js", ScriptType.Module,
    Requires = new string[] { "Ea.Web.Resources.Ea.js" },
    Children = new string[] { "Iframes", "Region", "Tabs" })]
[assembly: ScriptResource("Ea.Web.Deployment.ApplicationPackageImportPreview.js")]

/*
 * 以下是模块化脚本（由控件来决定是否加载，且加载位置与控件相同）
 */
// Ea.Login
[assembly: ScriptResource("Ea.Web.Authentication.Login.js", ScriptType.Module)]
// Ea.Web.Data.Operational.BentityPollingIsExists.js
[assembly: ScriptResource("Ea.Web.Data.Operational.BentityWaitForIsExists.js", ScriptType.Module)]
// Ea.UI.Int32KeyValueTagifyInput.js 文本和Int32键值的TagifyInput控件
[assembly: ScriptResource("Ea.Web.Resources.Ea.UI.Int32KeyValueTagifyInput.js", ScriptType.Module)]
// Captcha
[assembly: ScriptResource("Ea.Web.Resources.Ea.Captcha.js", ScriptType.Module)]
// JSON格式化显示
[assembly: ScriptResource("Ea.Web.Resources.jquery.jsonview.js", ScriptType.Module)]
// 滚动日期编辑
[assembly: ScriptResource("Ea.Web.Resources.rolldate.js", ScriptType.Module)]
// UEditor编辑控件
[assembly: ScriptResource("Ea.Web.Resources.ueditor.ueditor.config.js", ScriptType.Module)]
[assembly: ScriptResource("Ea.Web.Resources.ueditor.ueditor.all.js", ScriptType.Module)]
[assembly: ScriptResource("Ea.Web.Resources.ueditor.ueditor.parse.js", ScriptType.Module)]
// 主题切换控件
[assembly: ScriptResource("Ea.Web.Resources.Ea.UI.ThemeSwitch.js", ScriptType.Module)]
// 鼠标拖动滚动控件
[assembly: ScriptResource("Ea.Web.Resources.Ea.UI.enableDragScroll.js", ScriptType.Module)]



// 样式
[assembly: CssResource("Ea.Web.Resources.bootstrap.css", CssType.NecessaryImportant, null)]
[assembly: CssResource("Ea.Web.Resources.bootstrap.addins.css", CssType.NecessaryImportant, new string[] { "Ea.Web.Resources.bootstrap.css" },
    Children = new string[] {
        "authorize",
        "avatar",
        "btn",
        "form",
        "icon",
        "scrollbar",
        "mdi",
        "modal",
        "offcanvas",
        "queries",
        // 角标
        "subscript",
        "table",
        "table-tree",
        "tooltip",
        // 日期时间控件
        ".Ea.Web.Resources.flatpickr",
        ".Ea.Web.Resources.bootstrap-select",
        // 图片查看控件
        ".Ea.Web.Resources.viewer",
        // tagify
        ".Ea.Web.Resources.tagify"
    })]
[assembly: CssResource("Ea.Web.Resources.jquery.ui.css", CssType.NecessaryImportant, new string[] { "Ea.Web.Resources.bootstrap.addins.css" },
    Children = new string[] { ".Ea.Web.Resources.jquery.jsonview" })]
[assembly: CssResource("Ea.Web.Resources.MdiController.css", CssType.Optional, null)]

[assembly: AnyResource("Ea.Web.Resources.TreeView.gif", "image/gif")]
