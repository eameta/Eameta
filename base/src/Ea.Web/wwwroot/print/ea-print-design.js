// 模板设计页适配脚本：从平台接口取回「字段元数据 + 已有模板 JSON」，
// 交给 hiprint 设计器在浏览器端完成设计，设计结果再回传给平台保存。
//
// 页面布局与预览/打印都照 hiprint 官网 demo2（本地对应 wwwroot/hiprint/custom.html）：
//   · 顶部工具栏用 hiprint 自带的 .hiprint-toolbar 样式（纸张预设 + 自定义宽高 + 旋转/清空），
//     右端是保存 / 预览 / 打印；
//   · 左栏用 hiprint 的 .small-printElement-types，得到与 demo2 一致的两列按钮外观；
//   · 页签（页面切换）栏放在画布上方（仍是 hiprint 的 paginationContainer）；
//   · 预览 = printTemplate.getHtml() 塞进 bootstrap 模态框；打印 = printTemplate.print()，
//     模态框里的「打印」按预览好的 HTML 走 printByHtml。
//
// 平台（.NET）只提供字段元数据与模板 JSON 的存储/返回，模板的设计、解析与渲染
// 完全在浏览器端由 hiprint 完成。页面参数见 ea-print-api.js 的说明。
//
// 元素类型（tid ↔ 字段名）由 ea-print-hiprint-fields.js 统一定义：
// 设计页与打印页必须用同一套，否则模板里的元素在打印端会按 tid 查不到、被 hiprint 丢弃。
//
// 关于“模板载入失败：Cannot read properties of undefined (reading 'click')”：
// hiprint 的设计态渲染（BasePrintElement.getHtml）在满足下面任一条件时会**先推一个 target 为空的
// 占位结果**，紧接着 design() 取 `[0].target.click(...)` 就崩：
//   1) 元素的流式顶部超过纸张页脚（r > paperFooter）；
//   2) 元素底部超出纸张页脚（r + height > paperFooter）；
// 其中 r 对普通元素恒等于元素自身的 top（公式化简后 r = top），height 若为“数字字符串”则
// `r + height` 退化成字符串拼接、条件必然误判。因此载入与保存都要：
//   a) 把 left/top/width/height 规范化为数字；b) 把底部越出纸张的元素上移回纸张内（只修 top，左右位置不动）。
// 万一还是崩，init() 会退一步用“紧凑排布”把模板打开，避免模板彻底打不开。
(function (global) {
    'use strict';

    var CANVAS_ID = 'ea-print-design-canvas';
    var FIELD_PANEL_ID = 'ea-print-design-fields';
    var SETTING_PANEL_ID = 'ea-print-design-setting';
    var PAGINATION_SELECTOR = '.ea-print-pagination';

    // 保存接口的载荷字段名（与 SavePrintTemplateJson.PARAM_JSON 一致）
    var PAYLOAD_FIELD = 'json';

    // 纸张信息缺失时的兜底（A4：宽 210mm ≈ 595pt，内容底 805pt —— 与 hiprint 默认一致）
    var DEFAULT_PAPER_WIDTH = 595;
    var DEFAULT_CONTENT_BOTTOM = 805;

    var started = false;
    var printTemplate = null;

    // 上次保存提交的模板文本：与当前文本比对即可判断“有未保存的改动”（打开完成时置基线，每次保存成功后更新）。
    // 用文本比对而不是监听改动事件：getJson() 与保存走同一条生成路径，既准确又不会误报。
    var savedJson = null;

    // 排障用：载入的字段与模板数据（控制台可 `copy(JSON.stringify(eaPrintDesign.debug.template))`）
    var debug = { fields: [], details: [], template: null };

    // 取数值（取不到返回空引用，调用方据此跳过）
    function toNumber(value) {
        var number = parseFloat(value);
        return isFinite(number) ? number : null;
    }

    // px → pt：设计器 DOM 上的样式是 px，而元素 options 里的位置/尺寸单位是 pt，必须换算
    function convertPxToPt(px) {
        var hinnn = global.hinnn;
        if (hinnn && hinnn.px && typeof hinnn.px.toPt === 'function') {
            var pt = toNumber(hinnn.px.toPt(px));
            if (pt !== null) {
                return pt;
            }
        }
        return px;
    }

    // 纸张尺寸（pt）：优先用模板里的面板信息，缺失时按 A4 兜底
    function getPaperMetrics(panel) {
        var width = toNumber(panel.width);
        var contentBottom = toNumber(panel.paperFooter);
        var paperHeight = toNumber(panel.height);

        return {
            width: width !== null && width > 0 ? width : DEFAULT_PAPER_WIDTH,
            contentBottom: contentBottom !== null && contentBottom > 0
                ? contentBottom
                : (paperHeight !== null && paperHeight > 0 ? paperHeight : DEFAULT_CONTENT_BOTTOM)
        };
    }

    // 规范位置/尺寸类型并拉回纸张范围（返回被修正的元素个数）。
    // 见文件头说明：这是 hiprint 设计态渲染的前提，缺了它模板就载入失败。
    function clampElementPositions(json) {
        var fixed = 0;
        if (!json || !Array.isArray(json.panels)) {
            return fixed;
        }

        json.panels.forEach(function (panel) {
            if (!panel || !Array.isArray(panel.printElements)) {
                return;
            }

            var metrics = getPaperMetrics(panel);

            panel.printElements.forEach(function (element) {
                var options = element && element.options;
                if (!options) {
                    return;
                }

                // 位置/尺寸一律按数字写回：数字字符串会让 hiprint 的流式算术退化成拼接
                ['left', 'top', 'width', 'height'].forEach(function (name) {
                    var value = toNumber(options[name]);
                    if (value !== null) {
                        options[name] = value;
                    }
                });

                // 只修「会导致 hiprint 渲染崩溃」的情形：元素底部越过纸张页脚
                // （getHtml 里 `r + height > paperFooter` 会先推一个 target 为空的占位结果，
                //  design() 随即崩在 [0].target.click）。
                // 左右位置**一律不动**：left 越界不会让它崩（并排元素走 isPositionLeftOrRight 分支），
                // 擅自拉回会改掉用户排好的左右布局。
                var top = toNumber(options.top);
                var height = toNumber(options.height);
                if (top !== null) {
                    var maxTop = Math.max(0, metrics.contentBottom - (height || 0));
                    if (top > maxTop) {
                        console.warn('[ea-print] 元素底部超出纸张（top=' + top + ', height=' + height + '），已把top拉回 ' + maxTop + '。');
                        options.top = maxTop;
                        fixed++;
                    }
                    else if (top < 0) {
                        options.top = 0;
                        fixed++;
                    }
                }
            });
        });

        if (fixed > 0) {
            console.warn('[ea-print] 有 ' + fixed + ' 个元素的位置/尺寸被修正（类型规范化或拉回纸张内）。');
        }
        return fixed;
    }

    // 最后手段：把元素按顺序紧凑排布（前一个元素底部 + 2pt 间距），保证模板无论如何都能打开。
    // 只在 hiprint 仍然渲染失败时使用——位置已经不可救，先让用户能打开、能改。
    function compactElementPositions(json) {
        var fixed = 0;
        if (!json || !Array.isArray(json.panels)) {
            return fixed;
        }

        json.panels.forEach(function (panel) {
            if (!panel || !Array.isArray(panel.printElements)) {
                return;
            }

            var metrics = getPaperMetrics(panel);
            var cursor = 0;

            panel.printElements.forEach(function (element) {
                var options = element && element.options;
                if (!options) {
                    return;
                }

                var height = toNumber(options.height) || 0;
                var width = toNumber(options.width) || 0;

                if (cursor + height > metrics.contentBottom) {
                    // 一页排不下就回到纸张顶部继续（宁可重叠，也不能让模板打不开）
                    cursor = 0;
                }

                options.top = cursor;
                options.left = Math.min(Math.max(toNumber(options.left) || 0, 0), Math.max(0, metrics.width - width));
                cursor += height + 2;
                fixed++;
            });
        });

        console.warn('[ea-print] 模板布局数据异常，已把 ' + fixed + ' 个元素重置为紧凑排布。');
        return fixed;
    }

    // 保存前把“元素类型上的字段名”补进元素实例的 options.field。
    // hiprint 取值按 options.field || printElementType.field 兜底，但落库的模板应当显式带上字段名：
    // 平台的字段校验、打印取数都以模板载荷为准，显式写出来才便于排查（也不至于换引擎就失灵）。
    // 注意：元素类型上不能带 options（会干扰拖拽位置）、也不能带 field（会被 hiprint 过滤掉属性项），
    // 所以这里从 tid 反查（tid 即「eaField.<字段名>」）。
    function ensureElementFields(json) {
        if (!json || !Array.isArray(json.panels)) {
            return json;
        }

        json.panels.forEach(function (panel) {
            if (!panel || !Array.isArray(panel.printElements)) {
                return;
            }

            panel.printElements.forEach(function (element) {
                if (!element) {
                    return;
                }

                var options = element.options || (element.options = {});
                if (!options.field && element.printElementType && element.printElementType.field) {
                    options.field = element.printElementType.field;
                }
                if (!options.field) {
                    options.field = global.EaPrintElementTypes.resolveFieldByTid(element.tid);
                }
            });
        });
        return json;
    }

    // 位置兜底：hiprint 从模板 JSON 恢复元素时不会再补位置（initPrintElements 直接用 JSON 里的 options），
    // 所以某个元素的 left/top 一旦缺失，它就固定渲染到纸张左上角（表现为“跑到最顶上”）。
    // 保存前用元素实例/设计器 DOM 上的真实位置回补，回补不了就报出来，避免把坏数据静默存进库。
    function ensureElementPositions(json) {
        // 注意：即使拿不到元素实例（hiprint 内部结构变化）也要做体检并报出来，
        // 否则“缺位置”会继续静默落库。
        if (!json || !Array.isArray(json.panels)) {
            return json;
        }

        var elements = (printTemplate && printTemplate.printElements) || [];

        // 元素实例与 JSON 元素按顺序一一对应：
        // 保存用的是 getJsonTid()，它只输出「有元素的 panel」，但空 panel 不含元素，因此元素序列一致
        var items = [];
        json.panels.forEach(function (panel) {
            if (panel && Array.isArray(panel.printElements)) {
                items = items.concat(panel.printElements);
            }
        });

        items.forEach(function (item, index) {
            if (!item || !item.options) {
                return;
            }

            ['left', 'top'].forEach(function (name) {
                if (item.options[name] !== undefined && item.options[name] !== null) {
                    return;
                }

                var value = readElementPosition(elements[index], name);
                if (value === null) {
                    console.warn('[ea-print] 元素缺少位置属性「' + name + '」，也无法从设计器回读，保存后它会落在纸张左上角：', item);
                    return;
                }
                item.options[name] = value;
            });
        });

        return json;
    }

    // 读取元素在设计器里的真实位置：先取元素状态，再退回设计器 DOM 的样式
    function readElementPosition(element, name) {
        if (!element) {
            return null;
        }

        try {
            var getter = name === 'left' ? 'getLeft' : 'getTop';
            var accessor = element.options && element.options[getter];
            var value = typeof accessor === 'function' ? accessor() : undefined;
            if (typeof value === 'number' && isFinite(value)) {
                return value;
            }
        }
        catch (e) {
            // hiprint 内部结构变化时忽略，继续尝试 DOM
        }

        try {
            var parsed = toNumber(element.designTarget && element.designTarget.css(name));
            if (parsed !== null) {
                // DOM 样式是 px，options 的位置单位是 pt，必须换算后再回填
                return convertPxToPt(parsed);
            }
        }
        catch (e) {
            // 同上
        }

        return null;
    }

    function getJson() {
        if (!printTemplate) {
            return null;
        }

        // 用 getJsonTid() 而不是 getJson()：
        // getJson() 的元素只有 {options, printElementType:{title, type}}——hiprint 的
        // getPrintElementTypeEntity() 只输出 title/type，字段名与表格列都会丢，
        // 打印端既没有 field 也没有 tid，数据无从绑定；
        // getJsonTid() 保留 tid（元素类型注册表里才有 field/columns），打印端按 tid 还原即可。
        var json = ensureElementFields(printTemplate.getJsonTid());
        json = ensureElementPositions(json);
        // 位置/尺寸的类型也要规范化：设计器从 HTML 量取的尺寸是数字字符串，
        // 存进库后会让 hiprint 打印渲染的算术退化成字符串拼接（见 ea-print-api.js 的说明）
        json = global.EaPrint.normalizeTemplate(json);
        // 最后把位置/尺寸拉回纸张范围，避免存出“下次打不开”的模板
        clampElementPositions(json);
        return json;
    }

    // 提示条显示时长（毫秒）：成功看一眼就够，失败给足阅读时间
    var MESSAGE_HIDE_DELAY = { success: 4000, danger: 8000 };

    // 保存结果提示（替代 alert）：塞进工具栏右端的浮层，同一时刻只显示一条
    function showMessage(kind, html) {
        var container = global.jQuery('#ea-print-design-message');
        if (container.length === 0) {
            return;
        }

        container.html('<div class="alert alert-' + (kind === 'success' ? 'success' : 'danger') + '">'
            + html + '</div>').show();

        if (showMessage.timer) {
            global.clearTimeout(showMessage.timer);
        }

        showMessage.timer = global.setTimeout(function () {
            container.hide();
        }, MESSAGE_HIDE_DELAY[kind] || MESSAGE_HIDE_DELAY.danger);
    }

    // 当前模板文本（与保存提交的内容同源）：用于“是否有未保存改动”的比对
    function currentJsonText() {
        return printTemplate ? JSON.stringify(getJson()) : '';
    }

    // 记下“已保存”基线：设计器构建完成后、以及每次保存成功后各记一次
    function markSaved() {
        savedJson = currentJsonText();
    }

    // 关闭/刷新页面时，若有未保存的改动就交给浏览器确认
    function bindUnloadGuard() {
        global.addEventListener('beforeunload', function (event) {
            if (savedJson === null || !printTemplate) {
                return;
            }

            if (currentJsonText() === savedJson) {
                return;
            }

            // 只有浏览器自带的文案可用（自定义文字会被忽略）
            event.preventDefault();
            event.returnValue = '';
        });
    }

    bindUnloadGuard();

    // 保存：把设计结果回传给平台（走平台 API，不经页面回发）
    function save() {
        if (!printTemplate) {
            showMessage('danger', '<strong>未保存</strong><small>设计器尚未就绪，请刷新页面后重试。</small>');
            return;
        }

        var ctx = global.EaPrint.params();
        if (!ctx.saveUrl) {
            showMessage('danger', '<strong>未保存</strong><small>没有配置保存接口。</small>');
            return;
        }

        var json = JSON.stringify(getJson());
        var payload = {};
        payload[PAYLOAD_FIELD] = json;

        global.EaPrint.postForm(ctx.saveUrl, payload).then(function () {
            // 提交的正是这份文本：记成基线，之后关闭页面就不会再提示
            savedJson = json;
            showMessage('success', '<strong>保存成功！</strong><small>保存于 '
                + new Date().toTimeString().slice(0, 8) + '</small>');
        }).catch(function (error) {
            showMessage('danger', '<strong>保存失败！</strong><small>'
                + (error && error.message ? error.message : error) + '</small>');
        });
    }

    // ===== 预览与打印（照 hiprint 官网 demo2 的做法）=====
    //
    // 预览：让 hiprint 按当前模板生成打印 HTML，塞进 bootstrap 模态框；
    // 打印：工具栏按钮直接调用设计器的 print()；模态框里的「打印」用 printByHtml(预览区)
    //       —— 直接打已经生成好的那份 HTML，避免重渲染出不一样的结果。
    //
    // 数据：设计页没有宿主数据上下文，取不到一条真实数据，所以这里都不传数据：
    // 元素各自显示标题占位（字段元素类型的 data 是故意留空的，见 ea-print-hiprint-fields.js）。

    // 预览区的容器
    function previewBody() {
        return global.jQuery('#ea-print-preview-modal .ea-print-preview-body');
    }

    // 生成（并写入）预览内容；返回是否成功
    function renderPreview() {
        if (!printTemplate) {
            global.alert('设计器尚未就绪，无法预览。请刷新页面后重试。');
            return false;
        }

        try {
            previewBody().html(printTemplate.getHtml());
        }
        catch (error) {
            console.error('[ea-print] 预览渲染失败：', error);
            global.alert('预览失败：' + (error && error.message ? error.message : error));
            return false;
        }

        return true;
    }

    function preview() {
        if (renderPreview()) {
            global.jQuery('#ea-print-preview-modal').modal('show');
        }
    }

    // 打印：调起浏览器打印（打印内容由 hiprint 现场生成）
    function print() {
        if (!printTemplate) {
            global.alert('设计器尚未就绪，无法打印。请刷新页面后重试。');
            return;
        }

        printTemplate.print();
    }

    // 从预览内容打印（预览没生成过就先生成）
    function printPreview() {
        if (!previewBody().html() && !renderPreview()) {
            return;
        }

        printTemplate.printByHtml(previewBody());
    }

    function bindToolbarButtons() {
        function bind(id, handler) {
            var element = global.document.getElementById(id);
            if (element) {
                element.onclick = handler;
            }
        }

        // 纸张：与 demo2 一致的一组预设
        ['a3', 'a4', 'a5', 'b3', 'b4', 'b5'].forEach(function (name) {
            bind('ea-print-paper-' + name, function () {
                printTemplate.setPaper(name.toUpperCase());
            });
        });

        // 自定义纸张：按毫米输入宽高（hiprint 的 setPaper(width, height)）。
        // 注意它第一个参数传入的是**字符串**：内部用正则判断“是不是自定义尺寸”，
        // 只认正整数或最多两位小数；不符合就当成纸张类型名（A4 等）去查，查不到会抛 not found pagetype。
        // 所以这里先按同一条规则收敛用户输入，再交给它。
        var PAPER_SIZE = /^([1-9][0-9]*|0\.[0-9]{1,2}|[1-9][0-9]*\.[0-9]{1,2})$/;
        bind('ea-print-custom-apply', function () {
            var widthElement = global.document.getElementById('ea-print-custom-width');
            var heightElement = global.document.getElementById('ea-print-custom-height');
            var width = widthElement ? String(widthElement.value).replace(/\s+/g, '') : '';
            var height = heightElement ? String(heightElement.value).replace(/\s+/g, '') : '';

            if (!PAPER_SIZE.test(width) || !PAPER_SIZE.test(height)) {
                global.alert('请输入自定义纸张的宽度与高度（单位：毫米，正整数或最多两位小数）。');
                return;
            }

            printTemplate.setPaper(width, height);
        });

        bind('ea-print-rotate', function () { printTemplate.rotatePaper(); });
        bind('ea-print-clear', function () { printTemplate.clear(); });

        // 动作按钮：保存 / 预览 / 打印 / 查看 JSON
        bind('ea-print-design-save', save);
        bind('ea-print-preview', preview);
        bind('ea-print-print', print);
        bind('ea-print-preview-print', printPreview);
        // 查看 JSON：把当前设计结果格式化后放进只读 textarea 的模态框（BS3：jQuery 插件方式弹窗）
        bind('ea-print-json', function () {
            if (!printTemplate) {
                global.alert('设计器尚未就绪');
                return;
            }

            global.jQuery('#ea-print-json-text').val(JSON.stringify(getJson(), null, 2));
            global.jQuery('#ea-print-json-modal').modal('show');
        });

        // 复制 JSON：BS3 时代的稳妥做法（选中 textarea + execCommand('copy')）。
        // navigator.clipboard 在离线/非 https 站点上常不可用，所以先用旧接口，失败再提示手动复制。
        bind('ea-print-json-copy', function () {
            var textarea = global.document.getElementById('ea-print-json-text');
            if (!textarea) {
                return;
            }

            textarea.focus();
            textarea.select();

            var copied = false;
            try {
                copied = global.document.execCommand('copy');
            }
            catch (e) {
                copied = false;
            }

            if (!copied) {
                global.alert('复制失败，请手动选择JSON文本后按Ctrl+C复制。');
            }
        });
    }

    // 用当前模板数据构建设计器
    function buildDesigner(template) {
        printTemplate = new global.hiprint.PrintTemplate({
            template: template && template.panels ? template : undefined,
            settingContainer: '#' + SETTING_PANEL_ID,
            paginationContainer: PAGINATION_SELECTOR
        });
        printTemplate.design('#' + CANVAS_ID);

        // 打开完成：应用「位置固定」——被固定的元素在模板加载后立刻锁住拖动（不必先点一次属性面板）。
        // 遍历 printPanels[*].printElements[*]（hiprint 自己的结构，getJsonTid 也是这么走的）
        applyPositionFixedToElements();

        // 打开完成：让表格的左上角方块可以选中「表格」本身（hiprint 漏了这一步，见函数注释）
        bindTableSelectByHandle();

        // 打开完成：点列头时右侧只显示「列属性」（隐藏同时出现的表属性段）
        bindColumnPropertyOnly();

        // 打开完成：编辑组件期间保持它的选中标记（见 bindSelectionKeepAlive）
        bindSelectionKeepAlive();

        // 打开完成：拖入元素后立即按“规范渲染”重绘一次（见 bindDropRepaint）
        bindDropRepaint();

        // 打开完成：在分页栏右侧放「选择组件」下拉（见 bindElementPicker）
        bindElementPicker();

        // 打开完成：把当前状态记为“已保存”基线，此后没有改动就关页面不会提示
        markSaved();
    }

    // 点击表格左上角的红色方块 = 选中表格元素（右侧随即显示表属性，其中就有“列（勾选显示 / 拖动排序）”）。
    //
    // 为什么必须补：TablePrintElement 重写了 getDesignTarget（hiprint.bundle.js:3643-3653），只绑了
    // 单元格的 hidroppable，漏掉了基类那句 designTarget.click(触发选中事件)（1123-1127），所以表格
    // 本体点不动、只能点表头打开面板（那会同时弹出“XX-列属性”）。选中事件沿用 hiprint 自己的入口
    //（window.hinnn + 元素事件键，与基类 click、setColumnsOptions 完全一致）。
    //
    // 两个稳健性处理：
    //   1) 用 document 的**捕获阶段**监听（原生 addEventListener，capture=true）—— 不受冒泡期任何
    //      stopPropagation 影响，也不假设 hiprint 把内容渲染到哪个容器（点击时再按 DOM 反查元素）；
    //   2) 在**脚本加载时**就绑定（不依赖 buildDesigner 何时运行）。
    var tableHandleBound = false;

    function bindTableSelectByHandle() {
        if (tableHandleBound) {
            return;
        }

        tableHandleBound = true;
        document.addEventListener('click', onTableHandleClick, true);
        console.log('[ea-print] 已绑定表格方块选中处理。');
    }

    // 点列头时右侧只显示「列属性」。
    //
    // hiprint 原生行为（bundle:7190-7194）：选中事件的数据里若带 customOptionsInput，它会在“元素属性段”
    // 之后**追加**一段列属性 —— 于是点列头会同时看到表属性 + 列清单 + 列属性。这里在选中事件里把面板中的
    // 第一个 .hiprint-option-items（即表属性段）隐藏，只留列属性段：
    //   #ea-print-design-setting
    //     ├─ div.hiprint-option-items   ← 表属性段（隐藏）
    //     └─ div.hiprint-option-items   ← 列属性段（保留）
    // 用 customOptionsInput 判断，不靠点击位置猜；每次选中都会重建面板，因此无需恢复显示。
    function bindColumnPropertyOnly() {
        if (bindColumnPropertyOnly.bound) {
            return;
        }

        var hinnn = global.hinnn;
        if (!printTemplate || !hinnn || !hinnn.event) {
            return;
        }

        bindColumnPropertyOnly.bound = true;
        hinnn.event.on(printTemplate.getPrintElementSelectEventKey(), function (data) {
            if (!data || !data.customOptionsInput || data.customOptionsInput.length === 0) {
                return;
            }

            global.jQuery('#' + SETTING_PANEL_ID + ' > .hiprint-option-items').first().hide();
        });
    }

    // ===== 编辑期间保持组件的选中标记 =====
    //
    // hiprint 的选中视觉是元素的 .resize-panel：点击元素时 triggerResize 隐藏兄弟、显示自己
    //（bundle:4996-5001）。但它还在 stage 上绑了 click 把所有面板隐藏（bindHidePanel，5113-5121）
    // —— 点元素时 hiprint 自己 stopPropagation（5109）所以没事，可一旦去右侧属性面板改参数
    //（点下拉/输入框/按钮），事件正常冒泡到 stage，面板就被隐藏，看起来“高亮消失”了。
    //
    // 这里把“仍在编辑该组件”的语义补上：记住最近选中的元素，在画布外点击之后、以及属性变更之后
    // 重新显示它的面板（与 hiprint 的 triggerResize 同法）。
    var currentSelectedElement = null;

    // 表格元素用的是 noContainer（hiprint.bundle.js:3813），天生没有 div[panelindex]，
    // 所以它的“选中标记”加在左上角红色方块（.hiprint-printElement-table-handle）上。
    function clearTableHandleMark() {
        global.jQuery('.hiprint-printElement-table-handle').each(function () {
            this.style.removeProperty('outline');
            this.style.removeProperty('outline-offset');
        });
    }

    function reshowSelectPanel() {
        clearTableHandleMark();

        if (!currentSelectedElement || !currentSelectedElement.designTarget
            || !currentSelectedElement.designTarget.length) {
            return;
        }

        // 普通元素：显示 hiprint 原生的 .resize-panel（与点击元素时一致）
        currentSelectedElement.designTarget.siblings().children('div[panelindex]').css('display', 'none');
        currentSelectedElement.designTarget.children('div[panelindex]').css('display', 'block');

        // 表格（没有 panel）：在左上角红方块上加描边，作为选中标记
        var handle = currentSelectedElement.designTarget.find('.hiprint-printElement-table-handle');
        if (handle.length > 0) {
            handle[0].style.setProperty('outline', '2px solid #337ab7', 'important');
            handle[0].style.setProperty('outline-offset', '1px', 'important');
        }
    }

    function bindSelectionKeepAlive() {
        if (bindSelectionKeepAlive.bound) {
            return;
        }

        var hinnn = global.hinnn;
        if (!printTemplate || !hinnn || !hinnn.event) {
            return;
        }

        bindSelectionKeepAlive.bound = true;

        // 记住选中的元素（鼠标点画布元素、点表格方块、点列头都会触发），并立即重画选中标记
        // —— 表格没有 panel，点击时 hiprint 不会给出任何选中视觉，靠这一步补上
        hinnn.event.on(printTemplate.getPrintElementSelectEventKey(), function (data) {
            currentSelectedElement = (data && data.printElement) || null;

            // 供 ea-print-hiprint-config.js 的「删除分组」定位所属表格
            //（列属性弹窗里第二个参数是列对象、拿不到 printElement，只能靠这里记录的当前选中元素）
            global.eaPrintDesignState = { element: currentSelectedElement };

            reshowSelectPanel();
        });

        // 改属性会触发数据变化（bundle:1166）：面板被重建/隐藏后立刻恢复
        hinnn.event.on('hiprintTemplateDataChanged_' + printTemplate.id, reshowSelectPanel);

        // 点分组表头 → 打开「分组-列属性」（自己接管）。
        //
        // 为什么要接管：hiprint 靠表头单元格上的 column-id 反查列对象（setColumnsOptions，bundle:3850-3876），
        // 而该 id 来自列的 columnId；分组列没有 field 兜底（加载时 columnId = e.columnId || e.field，
        // bundle:1548），保存后那个值会丢 ⇒ 点分组表头只会选中表格。这里按“表头单元格 → 累加 colspan
        // 求出第一层下标”定位逻辑列，若是分组列就用与 hiprint 相同的入口打开列属性。
        document.addEventListener('click', function (event) {
            var target = event.target;
            var td = target && target.closest ? target.closest('thead td') : null;
            if (!td) {
                return;
            }

            var state = global.eaPrintDesignState;
            var element = state && state.element;
            var layers = element && element.options && element.options.columns;
            if (!Array.isArray(layers) || layers.length === 0) {
                return;
            }

            // 只有第一行（第一层）的 <td> 与 layers[0].columns 一一对应：
            // createTableHead 按层逐个列输出 <td>（bundle:1578-1586），分组列即使 colspan=3 也只占
            // 1 个 <td>；第二行是被分组下去的列（layers[1].columns），它们自带 columnId（= field，
            // bundle:1548），交给 hiprint 原生处理即可 —— 不能拿第一层的下标去查第二行的格子。
            if (global.jQuery(td).closest('tr').index() > 0) {
                return;
            }

            var first = layers[0].columns || [];
            var index = global.jQuery(td).index();
            var column = first[index];
            if (!column || Number(column.colspan) <= 1) {
                // 普通列：交给 hiprint 自己的处理（它的列属性入口）
                return;
            }

            // 分组列：阻止 hiprint 的默认处理，自己打开列属性面板
            event.stopPropagation();

            if (!global.hinnn || !global.hinnn.event
                || typeof element.getPrintElementOptionItemsByName !== 'function') {
                console.warn('[ea-print] 无法打开分组列属性。');
                return;
            }

            var items = element.getPrintElementOptionItemsByName('tableColumn');

            global.hinnn.event.trigger(element.getPrintElementSelectEventKey(), {
                printElement: element,
                customOptionsInput: [{
                    title: (column.title || '分组') + '-列属性',
                    optionItems: items,
                    options: column,
                    // 与 hiprint 自身的写法一致（bundle:3865-3870）：遍历项取当前值写回列对象
                    callback: function () {
                        items.forEach(function (item) {
                            column[item.name] = item.getValue();
                        });

                        if (typeof element.updateDesignViewFromOptions === 'function') {
                            element.updateDesignViewFromOptions();
                        }
                    }
                }]
            });
        }, true);

        // 点击位置分三种，保证“画布选中标记”与“右侧属性面板”始终一致：
        //   ① 元素上：交给 hiprint 的选中逻辑 / 选中事件；
        //   ② 画布内的空白处：右侧属性此时已切回“页面属性” ⇒ 同步取消选中；
        //   ③ 画布以外（右侧属性面板、工具栏）：仍在编辑该组件 ⇒ 保持选中标记。
        // 用冒泡阶段 + setTimeout(0)，确保在 hiprint 的 stage click 隐藏之后再恢复。
        document.addEventListener('click', function (event) {
            var target = event.target;
            if (!target || !target.closest) {
                return;
            }

            if (target.closest('.hiprint-printElement')) {
                return;
            }

            var canvas = global.document.getElementById(CANVAS_ID);
            if (canvas && canvas.contains(target)) {
                currentSelectedElement = null;
                global.jQuery('div[panelindex]').css('display', 'none');
                clearTableHandleMark();
                return;
            }

            global.setTimeout(reshowSelectPanel, 0);
        }, false);
    }

    // ===== 「选择组件」下拉（放在分页栏右侧）=====
    //
    // 画布上元素多时不好找（左侧面板只按类型分组）；这个下拉按画布顺序列出全部元素
    //（序号. 类型 - 标题/字段名），选中即跳转：复用 hiprint 的元素选中事件（与点元素、
    // 点表格方块同一入口），右侧随即显示属性，并触发已有的 reshowSelectPanel() 在画布上高亮。
    //
    // 位置：分页栏 .ea-print-pagination 内靠右。注意 hiprint 的 buildPagination 每次都会
    // html("") 重建该容器（bundle:7238），所以下拉不能用静态 HTML —— 这里动态创建，
    // 并用 MutationObserver 在容器被重建后补回（幂等）。
    var ELEMENT_PICKER_ID = 'ea-print-design-element-picker';

    // 画布上所有元素（按面板顺序）
    function collectPrintElements() {
        var list = [];

        if (printTemplate && printTemplate.printPanels) {
            printTemplate.printPanels.forEach(function (panel) {
                if (panel && Array.isArray(panel.printElements)) {
                    panel.printElements.forEach(function (element) {
                        list.push(element);
                    });
                }
            });
        }

        return list;
    }

    // 下拉里一项的显示文本：序号. 类型 - 标题/字段名
    function elementPickerLabel(element, index) {
        var type = (element.printElementType
            && (element.printElementType.title || element.printElementType.text)) || element.tid || '元素';
        var name = (element.options && (element.options.field || element.options.title)) || '';

        return (index + 1) + '. ' + type + (name ? ' - ' + name : '');
    }

    function ensureElementPicker() {
        var host = global.jQuery(PAGINATION_SELECTOR);
        if (host.length === 0) {
            return null;
        }

        var picker = host.find('#' + ELEMENT_PICKER_ID);
        if (picker.length > 0) {
            return picker;
        }

        picker = global.jQuery('<select id="' + ELEMENT_PICKER_ID + '" class="form-control input-sm"'
            + ' title="选择模板中的组件"></select>');
        host.append(picker);

        picker.on('focus', refreshElementPickerOptions);
        picker.on('change', function () {
            var value = picker.val();
            if (value === '') {
                return;
            }

            var element = collectPrintElements()[Number(value)];
            if (!element) {
                return;
            }

            if (!global.hinnn || !global.hinnn.event) {
                console.warn('[ea-print] hinnn.event不可用，无法选中元素。');
                return;
            }

            global.hinnn.event.trigger(element.getPrintElementSelectEventKey(), {
                printElement: element
            });
        });

        return picker;
    }

    function refreshElementPickerOptions() {
        var picker = ensureElementPicker();
        if (!picker) {
            return;
        }

        var elements = collectPrintElements();
        picker.html('');

        if (elements.length === 0) {
            picker.append('<option value="">（无元素）</option>');
            return;
        }

        picker.append('<option value="">— 选择组件（共 ' + elements.length + ' 个）—</option>');
        elements.forEach(function (element, index) {
            picker.append(global.jQuery('<option></option>')
                .attr('value', String(index))
                .text(elementPickerLabel(element, index)));
        });
    }

    function bindElementPicker() {
        if (bindElementPicker.bound) {
            return;
        }

        // DOM 未就绪时先不设标志，留待 buildDesigner 再次调用
        if (!ensureElementPicker()) {
            return;
        }

        bindElementPicker.bound = true;

        // 元素增删/改属性会触发数据变化（bundle:1166）：刷新选项
        if (global.hinnn && global.hinnn.event) {
            global.hinnn.event.on('hiprintTemplateDataChanged_' + printTemplate.id, refreshElementPickerOptions);
        }

        // 分页栏被 hiprint 重建（buildPagination 里 html("")）之后把下拉补回
        var host = global.jQuery(PAGINATION_SELECTOR)[0];
        if (host && global.MutationObserver) {
            new global.MutationObserver(function () {
                ensureElementPicker();
            }).observe(host, { childList: true });
        }

        refreshElementPickerOptions();
    }

    // ===== 拖入元素后立即按“规范渲染”重绘一次 =====
    //
    // hiprint 拖入元素时只做“元素类型文本”的预览（getProxyTarget → createTarget(printElementType
    // .getText(true))，bundle:6088-6092），不会走 updateDesignViewFromOptions（bundle:6093，那是点
    // 确定/保存后的重绘路径）。于是绑定了字段的文本元素会先显示“日期”、点确定后才变成“日期：”
    //（updateTargetText 会给字段标题加上冒号，bundle:6120）。这里在拖放结束时补一次重绘，
    // 让拖入的显示与确定后完全一致。
    function bindDropRepaint() {
        if (bindDropRepaint.bound) {
            return;
        }

        if (!printTemplate) {
            return;
        }

        bindDropRepaint.bound = true;

        // 记下当前元素集合（用它判断增删，并识别“新增”的那个元素）
        var lastElements = collectElements();

        // 元素增删（刚拖入 / 刚删除）时：给新元素补 field、规范重绘，并**自动选中**它
        function repaintIfCountChanged() {
            var elements = collectElements();
            if (elements.length === lastElements.length) {
                return;
            }

            // 新增的元素（删除元素不会产生“新增” ⇒ 不会误选中）
            var added = elements.filter(function (element) {
                return lastElements.indexOf(element) < 0;
            });

            lastElements = elements;

            if (!printTemplate || !printTemplate.printPanels) {
                return;
            }

            elements.forEach(function (element) {
                if (!element || !element.options || typeof element.submitOption !== 'function') {
                    return;
                }

                try {
                    // 刚拖入的元素 options.field 还是空的（元素类型故意不带 field），于是 hiprint 的
                    // updateTargetText 会走“非字段元素”分支，不显示“标题：”。这里直接把字段名写进
                    // options.field（**不能调 submitOption()** —— hiprint 的选项项是全局单例，
                    // this.target 只在“当前选中元素”的属性面板渲染时才有值，对未选中的元素调用会抛
                    // “Cannot read properties of undefined (reading 'find')”）。
                    if (!element.options.field) {
                        var type = element.printElementType;
                        var field = (type && type.tid && global.EaPrintElementTypes
                            && typeof global.EaPrintElementTypes.resolveFieldByTid === 'function')
                            ? (global.EaPrintElementTypes.resolveFieldByTid(type.tid) || '')
                            : '';

                        if (field) {
                            element.options.field = field;
                        }
                    }

                    element.updateDesignViewFromOptions();
                }
                catch (error) {
                    // 单个元素失败不影响其它元素
                    console.warn('[ea-print] 拖入后重绘失败：', error);
                }
            });

            reportLastTextContent(elements.length);

            // 拖入后自动选中新元素：与点画布元素、点表格红方块、分页栏下拉同一入口
            //（hiprint 的落点处理 hidroppable.onDrop 只 append + design，bundle:6968-6972，不触发选中）。
            // 触发后右侧立即显示该元素属性，画布上也会高亮（选中事件会走
            // bindSelectionKeepAlive 里注册的处理 → reshowSelectPanel）。
            if (added.length > 0 && global.hinnn && global.hinnn.event) {
                var target = added[added.length - 1];

                try {
                    global.hinnn.event.trigger(target.getPrintElementSelectEventKey(), {
                        printElement: target
                    });
                }
                catch (error) {
                    console.warn('[ea-print] 拖入后选中失败：', error);
                }
            }

            // 元素增删后同步「选择组件」下拉的选项：拖入/删除都不会触发 hiprint 的数据变化事件
            //（droppablePaper 的 onDrop 只 append + design，bundle:6968-6972），这里主动刷新。
            refreshElementPickerOptions();
        }

        // 画布上所有元素（按面板顺序）
        function collectElements() {
            var list = [];

            if (printTemplate && printTemplate.printPanels) {
                printTemplate.printPanels.forEach(function (panel) {
                    if (panel && Array.isArray(panel.printElements)) {
                        panel.printElements.forEach(function (element) {
                            list.push(element);
                        });
                    }
                });
            }

            return list;
        }

        // 诊断：打印最后一个文本元素的显示内容（新拖入的元素在末尾）
        function reportLastTextContent(count) {
            var elements = collectElements();
            var html = '';
            var field = '';

            for (var i = elements.length - 1; i >= 0; i--) {
                var element = elements[i];
                if (!element || !element.designTarget || !element.designTarget.length) {
                    continue;
                }

                var content = element.designTarget.find('.hiprint-printElement-text-content');
                if (content.length > 0) {
                    html = content.html();
                    field = (element.options && element.options.field) || '';
                    break;
                }
            }

            console.log('[ea-print] 拖入重绘：元素数=' + count + '，末尾文本元素field=[' + field + ']，内容=[' + html + ']');
        }

        // hiprint 的拖放落地在 hidroppable.onDrop（bundle:6966）里，它会在我们的捕获监听之后
        // 才把元素 push 进 printElements ⇒ 延后一拍再判断数量变化。
        document.addEventListener('mouseup', function () {
            global.setTimeout(repaintIfCountChanged, 0);
        }, true);
    }

    // 只有点在表格左上角方块（21pt 红色，print-lock.css:189-195）上时才选中表格
    function onTableHandleClick(event) {
        var target = event.target;
        var handle = target && target.closest
            ? target.closest('.hiprint-printElement-table-handle')
            : null;

        // 只认左上角方块：点数据单元格、表格空白处都不动（点列头仍由 hiprint 打开「XX-列属性」）
        if (!handle) {
            return;
        }

        var element = findPrintElementByHandle(handle);
        if (!element) {
            console.warn('[ea-print] 未找到表格方块对应的元素，无法选中表格。');
            return;
        }

        if (!global.hinnn || !global.hinnn.event) {
            console.warn('[ea-print] hinnn.event不可用，无法触发表格选中。');
            return;
        }

        global.hinnn.event.trigger(element.getPrintElementSelectEventKey(), {
            printElement: element
        });
    }

    // 由方块反查所属的表格元素：先沿 DOM 找到表格外层（.hiprint-printElement-table），
    // 与元素的 designTarget 严格比对；再用“包含”兜底（防止某些版本重排过 DOM）。
    function findPrintElementByHandle(handle) {
        if (!printTemplate || !printTemplate.printPanels || !handle) {
            return null;
        }

        var tableNode = global.jQuery(handle).closest('.hiprint-printElement-table')[0] || null;
        var elements = [];

        printTemplate.printPanels.forEach(function (panel) {
            if (panel && Array.isArray(panel.printElements)) {
                elements = elements.concat(panel.printElements);
            }
        });

        var found = null;
        elements.forEach(function (element) {
            if (found || !element || !element.designTarget || !element.designTarget.length) {
                return;
            }

            var target = element.designTarget[0];
            if ((tableNode && target === tableNode) || global.jQuery.contains(target, handle)) {
                found = element;
            }
        });

        return found;
    }

    // 脚本加载即绑定：即使 buildDesigner 因异常没跑到那一步，表格方块也能用
    bindTableSelectByHandle();

    // 遍历设计器里的所有元素，对「位置固定 = 是」的应用锁定（只禁用拖动，不影响选中与改尺寸）
    function applyPositionFixedToElements() {
        var types = global.EaPrintElementTypes;
        if (!printTemplate || !printTemplate.printPanels || !types
            || typeof types.applyPositionFixedByOptions !== 'function') {
            return;
        }

        printTemplate.printPanels.forEach(function (panel) {
            if (!panel || !Array.isArray(panel.printElements)) {
                return;
            }

            panel.printElements.forEach(function (element) {
                try {
                    types.applyPositionFixedByOptions(element);
                }
                catch (error) {
                    // 单个元素失败不影响其它元素（不同 hiprint 版本的元素结构可能有差异）
                    console.warn('[ea-print] 应用「位置固定」失败：', error);
                }
            });
        });
    }

    function init(fields, template, details) {
        debug.fields = fields;
        debug.details = details;
        debug.template = template;

        // 元素类型（含字段元素与明细表格）由共享定义提供：设计页与打印页必须一致，
        // 模板 JSON 里元素只保存 tid，全靠这套注册表还原
        global.hiprint.init({ providers: [global.EaPrintElementTypes.createProvider(fields, details)] });
        global.hiprint.PrintElementTypeManager.build('#' + FIELD_PANEL_ID, global.EaPrintElementTypes.MODULE_NAME);

        var fixed = 0;
        if (template && template.panels) {
            // 载入前先规范位置/尺寸类型、再拉回纸张内（见文件头说明：不做这两步 hiprint 会渲染崩溃）
            global.EaPrint.normalizeTemplate(template);
            fixed = clampElementPositions(template);
        }

        try {
            buildDesigner(template);
        }
        catch (error) {
            // 兜底：布局数据不可救时，按紧凑排布重新打开，至少让用户能继续编辑
            console.error('[ea-print] 设计器渲染失败，改为按紧凑排布重新打开：', error);

            var compacted = template && template.panels ? compactElementPositions(template) : 0;
            buildDesigner(template);
            // 阻塞式提示：降级会改动元素位置，不能让用户不知情地保存回去
            global.alert('模板的布局数据异常（hiprint无法按原位置渲染），已按紧凑排布打开：'
                + compacted + ' 个元素的位置被重置。请重新调整布局后再保存。');
            fixed = 0;
        }

        bindToolbarButtons();

        if (fixed > 0) {
            global.EaPrint.message('模板里有 ' + fixed + ' 个元素的位置被修正（底部超出纸张，已上移），保存后即生效。');
        }
    }

    // 顶部标题的容器：工具栏第一个 li 里的 a（见 design.html），文本形如「操作全名：模板名称」
    var TITLE_ID = 'ea-print-design-title';

    // 顶部标题：数据来自取模板 JSON 的接口（name = 模板名称，operationName = 操作全名）。
    // 两个名字都拿不到时把整个 li 收起，避免只显示一个孤零零的冒号。
    function showTitle(payload) {
        var element = global.document.getElementById(TITLE_ID);
        if (!element) {
            return;
        }

        var operationName = (payload && payload.operationName) || '';
        var templateName = (payload && payload.name) || '';
        if (!operationName && !templateName) {
            // 一个名字都拿不到（例如接口还没升级）：保留页面上的占位文本，不要清空
            return;
        }

        // 两个都有才用「操作全名：模板名称」（即页面上的格式）；只有一个时只显示那一个，
        // 避免出现「操作名：」或「：模板名」这种带孤立冒号的文本
        var text = operationName && templateName
            ? operationName + '：' + templateName
            : (operationName || templateName);
        element.textContent = text;
        // 名字可能很长（工具栏上用省略号截断），悬停给出全名
        element.title = text;
    }

    function start() {
        if (started) {
            return;
        }
        started = true;

        if (!global.hiprint) {
            global.EaPrint.error('hiprint未加载，请检查前端资源（/hiprint/*）是否可访问。');
            return;
        }
        if (!global.EaPrintElementTypes) {
            global.EaPrint.error('打印元素类型未加载，请检查前端资源（/print/ea-print-hiprint-fields.js）是否可访问。');
            return;
        }

        var ctx = global.EaPrint.params();
        if (!ctx.fieldsUrl || !ctx.templateUrl) {
            global.EaPrint.error('没有配置模板接口（页面参数fieldsUrl / templateUrl缺失）。');
            return;
        }

        global.Promise.all([
            global.EaPrint.get(ctx.fieldsUrl),
            global.EaPrint.get(ctx.templateUrl)
        ]).then(function (results) {
            var fields = (results[0] && results[0].fields) || [];
            var details = (results[0] && results[0].details) || [];
            var template = (results[1] && results[1].template) || {};

            // 顶部标题：操作全名：模板名称（接口没给名字时保留页面上的占位文本）
            showTitle(results[1]);

            init(fields, template, details);
        }).catch(function (error) {
            // 出错时把原始异常留在控制台，页面上给一行可操作的提示
            console.error('[ea-print] 模板载入失败：', error);

            var message = error && error.message ? error.message : String(error);
            if (/reading 'click'/.test(message)) {
                message = '模板里有元素超出了纸张范围，设计器无法渲染。请在控制台执行eaPrintDesign.debug.template查看模板数据，或删除该模板后重新设计。';
            }

            global.EaPrint.error('模板载入失败：' + message);
        });
    }

    if (global.document.readyState === 'loading') {
        global.document.addEventListener('DOMContentLoaded', start);
    }
    else {
        start();
    }

    global.eaPrintDesign = {
        start: start,
        save: save,
        getJson: getJson,
        debug: debug
    };
})(window);
