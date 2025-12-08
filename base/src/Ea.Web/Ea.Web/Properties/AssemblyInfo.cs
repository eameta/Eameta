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
[assembly: InternalsVisibleTo("Ea.Web.Tests, PublicKey=0024000004800000940000000602000000240000525341310004000001000100990b7a2c9f8fceec4720c852d0e5e3a871823659aaec0a78dbcf7c05fb3f837bc77e649115a929f407107d50011d6eab387e7b4f04e226b8bca8f46dbfa5f63ef860e89c1c538901dbda20a0aa78205fe3dc6c92cc1bd8ec40da6d9aa281c2f9b38e84df43bc412c0bdf8cc6e8f626312bcf6f8c7b26cb52d76e8beb67c395a2")]
[assembly: InternalsVisibleTo("Ea.Design.Web, PublicKey=0024000004800000940000000602000000240000525341310004000001000100990b7a2c9f8fceec4720c852d0e5e3a871823659aaec0a78dbcf7c05fb3f837bc77e649115a929f407107d50011d6eab387e7b4f04e226b8bca8f46dbfa5f63ef860e89c1c538901dbda20a0aa78205fe3dc6c92cc1bd8ec40da6d9aa281c2f9b38e84df43bc412c0bdf8cc6e8f626312bcf6f8c7b26cb52d76e8beb67c395a2")]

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
// logicflow
[assembly: CssResource("Ea.Web.Resources.logicflow.min.css", CssType.NecessaryNormal, null)]

[assembly: AnyResource("Ea.Web.Resources.TreeView.gif", "image/gif")]
