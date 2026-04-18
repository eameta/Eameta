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
using Ea.Web.Deployment;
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
        "ui",
        // JSON格式化显示
        "jsonview",
        // tagify
        ".Ea.Web.Resources.tagify",
        // daterangepicker依赖moment
        ".Ea.Web.Resources.moment",
        // bootstrap引入，用于弹出层控制，如下拉框、提示框等
        ".Ea.Web.Resources.popper",
        // 图片查看
        ".Ea.Web.Resources.viewer",
        // 全屏
        ".Ea.Web.Resources.screenfull",
        // 瀑布式排版
        ".Ea.Web.Resources.masonry",
        // 滚动日期控件（用于手机）
        ".Ea.Web.Resources.rolldate",
        // 日期范围输入控件
        ".Ea.Web.Resources.daterangepicker" })]
// bootstrap.bundle.js
[assembly: ScriptResource("Ea.Web.Resources.bootstrap.bundle.js", true,
    Requires = new string[] { "Ea.Web.Resources.jquery.js" },
    Children = new string[] {
        ".Ea.Web.Resources.jedate",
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
        "Authentication",
        "Authorization",
        "PageAccessor",
        "FormSubmit",
        "PageInfo",
        "FrameInfo",
        "FrameManager",
        "Page",
        "Open",
        "Modal",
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
        "DataIdInput",
        "DateTimeBfieldInput",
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

        "FileBfield",
        "FileListBfield",
        "Int32BfieldInput",
        "Int64BfieldInput",
        "IntCiteBfieldSelect",
        "Island",
        "Island.ExpressionPool",
        "Island.Events",
        "Island.EdataEvents",
        "Island.EdataFieldEvents",
        "Island.ExpressionEvents",
        "Island.Batcher",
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
        "bgTaskButton",
        "DropdownCheckBoxList",
        "Focus",
        "HtmlEditor",
        "listActive",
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
// Ea.AjaxLogin
[assembly: ScriptResource("Ea.Web.Authentication.AjaxLogin.js", ScriptType.Module)]
// Captcha
[assembly: ScriptResource("Ea.Web.Resources.Ea.Captcha.js", ScriptType.Module)]
// UEditor编辑控件
[assembly: ScriptResource("Ea.Web.Resources.ueditor.ueditor.config.js", ScriptType.Module)]
[assembly: ScriptResource("Ea.Web.Resources.ueditor.ueditor.all.js", ScriptType.Module)]
[assembly: ScriptResource("Ea.Web.Resources.ueditor.ueditor.parse.js", ScriptType.Module)]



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
        "navs",
        // 角标
        "subscript",
        "table",
        "table-tree",
        "tooltip",
        ".Ea.Web.Resources.jedate",
        ".Ea.Web.Resources.bootstrap-select",
        ".Ea.Web.Resources.viewer",
        // 日期范围输入
        ".Ea.Web.Resources.daterangepicker",
        // tagify
        ".Ea.Web.Resources.tagify"
    })]
[assembly: CssResource("Ea.Web.Resources.jquery.ui.css", CssType.NecessaryImportant, new string[] { "Ea.Web.Resources.bootstrap.addins.css" },
    Children = new string[] { ".Ea.Web.Resources.jquery.jsonview" })]
[assembly: CssResource("Ea.Web.Resources.MdiController.css", CssType.Optional, null)]

[assembly: AnyResource("Ea.Web.Resources.TreeView.gif", "image/gif")]
