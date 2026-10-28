// 打印页适配脚本：从平台接口取回「模板 JSON + 业务数据」，交给 hiprint 在浏览器端渲染与打印。
//
// 平台（.NET）只提供数据与模板 JSON 的存储/返回，模板的解析与渲染完全在浏览器端由 hiprint 完成。
// 页面参数见 ea-print-api.js 的说明。
//
// 打印页按「打印操作」打开：一个打印操作可以有多个打印模板（版式），
// 因此本脚本先用 templatesUrl 取回该操作的模板清单，填充页顶的模板下拉，再按选中的模板取数渲染；
// 下拉旁的「打印」按钮用当前已渲染的版式与数据手动打印。
//
// 动作由链接上的 mode 参数决定（由 Ea.Web.Mold.Printing 的打印入口控件拼出）：
//   preview —— 只渲染，由用户确认后再打印（默认，也与「没带 mode」时按打印操作配置的行为一致）；
//   print   —— 渲染后立即调起打印对话框；
//   pdf     —— 渲染后导出 PDF（见 ea-print-pdf.js），不再打印。
// 其中 print / pdf 两种动作通常由打印入口用**隐藏 iframe** 加载本页完成（见 ea-print-button.js），
// 此时页面里的提示用户看不见，所以每种结果都要回执给父页面（postToParent）。
//
// 元素类型：模板 JSON 里的元素只存 tid（hiprint 的 getJsonTid 形态），元素类型（字段名、表格列等）
// 保存在注册表里，恢复模板时按 tid 回查；hiprint 查不到的元素会被直接丢弃，
// 因此渲染前必须用与设计页**同一套**定义注册元素类型（见 ea-print-hiprint-fields.js）。
(function (global) {
    'use strict';

    var CANVAS_ID = 'ea-print-canvas';
    var TOOLBAR_ID = 'ea-print-toolbar';
    var SELECT_ID = 'ea-print-template';
    var PRINT_BUTTON_ID = 'ea-print-action';

    var started = false;

    // 当前已渲染的版式与数据：选择栏的「打印」按钮按它打印；
    // 切换模板或重新取数时先作废，避免打出上一次的内容
    var currentPrintTemplate = null;
    var currentData = null;
    var currentOptions = null;

    // 当前模板名（导出 PDF 的文件名用，见 renderTemplate）
    var currentTemplateName = '';

    // 本页是否被嵌入（页内打印时由隐藏 iframe 加载）：
    // 嵌入时把结果回执给父页面 —— 隐藏 iframe 里的提示用户看不见
    function postToParent(type, message) {
        if (global.parent === global) {
            return;
        }

        try {
            global.parent.postMessage({ source: 'ea-print', type: type, message: message || '' }, '*');
        }
        catch (e) {
            // 跨域等异常忽略：父页面收不到回执时会按超时兜底清理 iframe
        }
    }

    // 统一的失败出口：页面内提示 + 回执给父页面
    function fail(text) {
        global.EaPrint.error(text);
        postToParent('error', text);
    }

    function start() {
        if (started) {
            return;
        }
        started = true;

        if (!global.hiprint) {
            fail('hiprint未加载，请检查前端资源（/hiprint/*）是否可访问。');
            return;
        }
        if (!global.jQuery) {
            fail('jQuery未加载，请检查前端资源（/hiprint/*）是否可访问。');
            return;
        }

        bindPrintAction();

        var ctx = global.EaPrint.params();

        // 按打印操作打开：先取模板清单，再由用户（或默认模板）决定渲染哪一个
        if (ctx.templatesUrl) {
            global.EaPrint.get(ctx.templatesUrl).then(function (payload) {
                startWithTemplates(ctx, payload);
            }).catch(function (error) {
                fail('打印模板列表获取失败：' + (error && error.message ? error.message : error));
            });
            return;
        }

        // 兼容：直接给出数据地址时不做模板切换，按该地址渲染（没有字段接口，只注册基础元素）
        if (!ctx.dataUrl) {
            fail('没有配置打印数据接口（页面参数dataUrl缺失）。');
            return;
        }
        registerElementTypes(null);
        loadAndRender(buildDataUrl(ctx, ctx.dataUrl));
    }

    // 工具栏动作：手动打印 / 导出 PDF（都用当前已渲染的版式与数据）
    function bindPrintAction() {
        var button = global.document.getElementById(PRINT_BUTTON_ID);
        if (button) {
            button.onclick = function () {
                if (!currentPrintTemplate) {
                    global.EaPrint.message('还没有可打印的内容（请先选择打印模板，等取数完成后再打印）。');
                    return;
                }

                try {
                    currentPrintTemplate.print(currentData, buildPrintOptions(currentOptions));
                }
                catch (e) {
                    fail('调用打印失败：' + (e && e.message ? e.message : e));
                }
            };
        }

        // 导出 PDF（依赖 canvg/html2canvas/jsPDF 由 ea-print-pdf.js 按需加载）
        var exportButton = global.document.getElementById('ea-print-export-pdf');
        if (exportButton) {
            exportButton.onclick = function () {
                if (!currentPrintTemplate) {
                    global.EaPrint.message('还没有可导出的内容（请先选择打印模板，等取数完成后再导出）。');
                    return;
                }

                exportPdf(currentPrintTemplate, currentData);
            };
        }
    }

    // 打印参数：份数多于 1 份时才需要传给打印引擎
    function buildPrintOptions(options) {
        return options && options.copies && options.copies > 1 ? { copies: options.copies } : undefined;
    }

    // 填充模板下拉并渲染默认模板
    function startWithTemplates(ctx, payload) {
        var templates = (payload && payload.templates) || [];
        if (templates.length === 0) {
            fail('该打印操作还没有打印模板，请先在打印操作配置里新增并设计模板。');
            return;
        }

        var select = global.document.getElementById(SELECT_ID);
        var toolbar = global.document.getElementById(TOOLBAR_ID);

        var defaultIndex = 0;
        templates.forEach(function (template, index) {
            var option = global.document.createElement('option');
            option.value = String(index);
            option.text = template.name + (template.isDefault ? '（默认）' : '');
            select.add(option);
            if (template.isDefault) {
                defaultIndex = index;
            }
        });

        select.value = String(defaultIndex);
        select.onchange = function () {
            renderTemplate(ctx, templates[Number(select.value)]);
        };

        // 元素类型按该打印操作的字段注册一次（同一操作下的模板共用同一份字段清单），
        // 之后切换模板不必重复注册
        registerElementTypes(templates[defaultIndex]).then(function () {
            toolbar.style.display = '';
            renderTemplate(ctx, templates[defaultIndex]);
        });
    }

    // 注册元素类型：字段清单按模板给出（模板清单里带 fieldsUrl）
    function registerElementTypes(template) {
        if (!global.EaPrintElementTypes) {
            fail('打印元素类型未加载，请检查前端资源（/print/ea-print-hiprint-fields.js）是否可访问。');
            return global.Promise.resolve();
        }

        var url = template && template.fieldsUrl;
        if (!url) {
            // 没有字段接口：只注册基础元素（字段元素与明细表格都无法还原，与老行为一致）
            global.hiprint.init({ providers: [global.EaPrintElementTypes.createProvider([])] });
            return global.Promise.resolve();
        }

        return global.EaPrint.get(url).then(function (payload) {
            // 字段清单与明细描述必须与设计页一致：模板里的元素只存 tid
            global.hiprint.init({
                providers: [global.EaPrintElementTypes.createProvider(
                    (payload && payload.fields) || [],
                    (payload && payload.details) || [])]
            });
        }).catch(function (error) {
            fail('打印字段获取失败：' + (error && error.message ? error.message : error));
            global.hiprint.init({ providers: [global.EaPrintElementTypes.createProvider([])] });
        });
    }

    // 按选中的模板取数（数据标识由入口带出，原样回传给接口）
    function renderTemplate(ctx, template) {
        if (!template || !template.dataUrl) {
            fail('该打印模板没有可用的取数接口。');
            return;
        }

        // 导出 PDF 时用模板名作文件名
        currentTemplateName = template.name || '';

        loadAndRender(buildDataUrl(ctx, template.dataUrl));
    }

    // 数据标识：单条（dk）优先，其次批量（keys）；都不带时由服务端按打印操作的批量范围取数
    function buildDataUrl(ctx, url) {
        var result = url;
        var separator = result.indexOf('?') >= 0 ? '&' : '?';
        if (ctx.dk) {
            result += separator + 'dk=' + encodeURIComponent(ctx.dk);
        }
        else if (ctx.keys) {
            result += separator + 'keys=' + encodeURIComponent(ctx.keys);
        }
        return result;
    }

    function loadAndRender(url) {
        global.EaPrint.get(url).then(function (payload) {
            render(payload);
        }).catch(function (error) {
            fail('打印数据获取失败：' + (error && error.message ? error.message : error));
        });
    }

    // 文件名清洗：模板名是用户起的，可能含路径分隔符等字符（会让下载失败或落到意外的位置）
    function safeFileName(name) {
        return String(name || '').replace(/[\\\/:*?"<>|]/g, '_').replace(/\s+/g, ' ').trim() || 'print';
    }

    // 导出 PDF（mode=pdf）：hiprint 的 PDF 依赖（canvg/html2canvas/jsPDF）由 ea-print-pdf.js 按需加载
    function exportPdf(printTemplate, data) {
        if (!global.EaPrintPdf) {
            fail('导出PDF的脚本未加载，请检查前端资源（/print/ea-print-pdf.js）是否可访问。');
            return;
        }

        var fileName = safeFileName(currentTemplateName || global.document.title) + '.pdf';
        global.EaPrintPdf.export(printTemplate, data, fileName).then(function () {
            global.EaPrint.message('已导出PDF：' + fileName);
            postToParent('exported');
        }).catch(function (error) {
            fail('导出PDF失败：' + (error && error.message ? error.message : error));
        });
    }

    function render(payload) {
        var container = global.document.getElementById(CANVAS_ID);

        // 开始渲染新内容：先作废旧的「可打印内容」，「打印」按钮在此之前会提示没有内容
        currentPrintTemplate = null;
        currentData = null;
        currentOptions = null;

        // 位置/尺寸必须是数字：hiprint 打印渲染会用「上一个元素 top + height」累加位置，
        // 数字字符串会退化成拼接（"127.989.75"），后续元素的 top 变无效值被浏览器丢弃、
        // 元素就跑到纸张顶部。这里对模板载荷做一次规范化（旧模板也能修）。
        var template = global.EaPrint.normalizeTemplate((payload && payload.template) || {});
        var data = (payload && payload.data) || [];
        var options = (payload && payload.options) || {};

        if (!template.panels || template.panels.length === 0) {
            fail('该打印模板还没有内容，请先在模板配置页设计并保存。');
            return;
        }
        if (data.length === 0) {
            // 仍然渲染版式（模板可能本来就是静态内容），但要给出线索
            global.EaPrint.message('没有取到可打印的数据（可能超出数据范围，或查询条件没有匹配的数据）。');
            postToParent('empty');
        }

        var printTemplate;
        try {
            printTemplate = new global.hiprint.PrintTemplate({ template: template });
            global.jQuery(container).html(printTemplate.getHtml(data));
        }
        catch (e) {
            fail('渲染打印模板失败：' + (e && e.message ? e.message : e));
            return;
        }

        // 渲染成功：登记为当前可打印内容（选择栏的「打印」按钮据此打印）
        currentPrintTemplate = printTemplate;
        currentData = data;
        currentOptions = options;

        // 动作：链接上带的 mode 优先（preview / print / pdf，见 AbstractPrintOperationHyperlink），
        // 没带时按打印操作的配置（preview === false 表示渲染后直接打印）
        var mode = (global.EaPrint.params().mode || '').toLowerCase();
        if (mode === 'pdf') {
            // 导出 PDF 后不再调起打印
            exportPdf(printTemplate, data);
            return;
        }

        if (mode === 'print' || (!mode && options.preview === false)) {
            try {
                printTemplate.print(data, buildPrintOptions(options));
            }
            catch (e) {
                fail('调用打印失败：' + (e && e.message ? e.message : e));
                return;
            }

            // 已发起打印：父页面据此延时移除页内 iframe（打印窗口由 hiprint 自己创建，移除它不影响本次打印）
            postToParent('printed');
        }
    }

    if (global.document.readyState === 'loading') {
        global.document.addEventListener('DOMContentLoaded', start);
    }
    else {
        start();
    }

    global.eaPrint = { start: start };
})(window);
