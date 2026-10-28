// 打印入口的适配脚本：把入口元素上的地址变成实际动作。
//
// 需要本脚本的原因有两个：
//   1) 勾选状态与当前页行只存在于浏览器端，服务端渲染入口时并不知道要处理哪些数据，
//      因此由本脚本在点击时收集，作为打印页的 keys 参数交给平台（服务端再逐条校验数据范围）；
//   2) 「直接打印」「导出 PDF」要留在当前页面完成（不跳页、不新开标签页）：本脚本建一个隐藏 iframe
//      加载打印页，让打印页在 iframe 里弹打印对话框 / 触发 PDF 下载，完成后再把 iframe 移除。
//      「打印预览」仍在新页面打开（用户要看整页、还要能切换该操作的其它模板）。
//
// 页面元素上的契约（由 Ea.Web.Mold.Printing 的打印入口控件渲染，见 AbstractPrintOperationHyperlink）：
//   ea-print-url   : 打印页地址（不含数据标识；动作等必要参数已由服务端拼在地址里）
//   ea-print-scope : 批量范围（Selected / CurrentPage / All，见 Ea.Data.Printing.PrintBatchScope）
//   ea-print-input : 勾选状态的隐藏域 id（列表页的 BatchChoice.InputClientId）
//   ea-print-mode  : 动作（preview / print / pdf）—— 与地址里的 mode 一致，脚本以地址为准
(function ($) {
    'use strict';

    // 页内执行的动作：直接打印、导出 PDF
    var IN_PLACE_MODES = { print: true, pdf: true };

    // 打印预览：在平台模态框里弹出打印页（见 openPreviewModal）
    var PREVIEW_MODE = 'preview';

    // iframe 清理延时（毫秒）：
    //   print —— 等 hiprint 把版式与图片复制进它自己创建的打印窗口再移除；
    //   pdf   —— html2canvas 是异步渲染、之后才触发下载，过早移除会打断下载。
    var CLEANUP_DELAY = { print: 3000, pdf: 15000 };

    // 兜底清理：打印页一直没回执（例如用户长时间停在打印对话框里）时也要收尾
    var FRAME_TIMEOUT = 180000;

    var FRAME_ID_PREFIX = 'ea-print-inplace-frame';

    // 当前页内执行的 iframe（同时只保留一个）
    var pendingFrame = null;

    // 上一次触发的时间戳与防重复间隔：一次点击只发起一个动作
    var triggeredAt = 0;
    var TRIGGER_GUARD = 1500;

    // 当前页行：平台列表的每行都带 data-key（见 Ea.Web.UI.Table 的行渲染）
    function collectPageKeys() {
        var keys = [];
        $('tr[data-key]').each(function () {
            var key = $(this).attr('data-key');
            if (key) {
                keys.push(key);
            }
        });
        return keys;
    }

    // 勾选行：平台列表把选中的 DataKey 以 JSON 数组写在隐藏域里（见 Ea.UI.tableEa.js）
    function collectSelectedKeys(inputId) {
        var input = inputId ? document.getElementById(inputId) : null;
        if (!input || !input.value) {
            return [];
        }

        try {
            return JSON.parse(input.value) || [];
        }
        catch (e) {
            return [];
        }
    }

    // 按范围收集数据标识（返回 null 表示不带标识，由服务端按查询条件取数）
    function collectKeys(scope, inputId) {
        if (!scope || scope === 'All') {
            return null;
        }
        if (scope === 'Selected') {
            return collectSelectedKeys(inputId);
        }
        return collectPageKeys();
    }

    // 把数据标识拼到地址上（地址可能已经带查询串，例如动作参数 mode）
    function withKeys(url, keys) {
        if (!keys || keys.length === 0) {
            return url;
        }
        return url + (url.indexOf('?') >= 0 ? '&' : '?') + 'keys=' + encodeURIComponent(keys.join(','));
    }

    // 地址里的动作参数（服务端一定会拼 mode）
    function modeOf(url) {
        var match = /[?&]mode=([^&]*)/.exec(url || '');
        return match ? decodeURIComponent(match[1]).toLowerCase() : '';
    }

    // 移除页内执行的 iframe
    function removePendingFrame() {
        if (!pendingFrame) {
            return;
        }

        clearTimeout(pendingFrame.timer);

        var element = pendingFrame.element;
        if (element && element.parentNode) {
            element.parentNode.removeChild(element);
        }
        pendingFrame = null;
    }

    // 页内执行：用隐藏 iframe 加载打印页，由打印页自己弹打印对话框 / 导出下载
    function runInPlace(url, mode) {
        removePendingFrame();

        var frame = document.createElement('iframe');
        frame.id = FRAME_ID_PREFIX + '-' + Date.now();
        // 零尺寸但**不能**用 display:none —— 不可见的 frame 里打印/渲染在部分浏览器上会异常
        frame.setAttribute('style', 'position:absolute;width:0;height:0;border:0;opacity:0;visibility:hidden;');
        frame.setAttribute('title', '打印');
        frame.src = url;
        document.body.appendChild(frame);

        pendingFrame = {
            element: frame,
            delay: CLEANUP_DELAY[mode] || CLEANUP_DELAY.print,
            timer: setTimeout(removePendingFrame, FRAME_TIMEOUT)
        };
    }

    // 打印页的回执：完成 → 延时移除 iframe；失败/无数据 → 提示用户（错误藏在隐藏 iframe 里看不见）
    window.addEventListener('message', function (event) {
        if (!pendingFrame || event.source !== pendingFrame.element.contentWindow) {
            // 只处理当前页内执行的那个 iframe 发来的消息
            return;
        }

        var data = event.data || {};
        if (data.source !== 'ea-print') {
            return;
        }

        if (data.type === 'printed' || data.type === 'exported') {
            var frame = pendingFrame;
            setTimeout(function () {
                if (pendingFrame && pendingFrame.element === frame.element) {
                    removePendingFrame();
                }
            }, frame.delay);
            return;
        }

        if (data.type === 'error') {
            window.alert('打印失败：' + (data.message || '未知错误'));
        }
        else if (data.type === 'empty') {
            window.alert('没有取到可打印的数据（可能超出数据范围，或查询条件没有匹配的数据）。');
        }

        removePendingFrame();
    });

    // 打印预览：用平台的模态框在当前页面弹出打印页
    // （Ea.modal 内部就是 iframe 加载 URL，关闭时自动清空 iframe 并移除模态框，见 Ea.Web/Resources/Ea.Modal.js；
    //   预览页里可以切换该操作的其它模板，也能直接打印或导出 PDF）
    function openPreviewModal(url) {
        if (window.Ea && typeof window.Ea.modal === 'function') {
            window.Ea.modal(url, 'ExtraLarge', { title: '打印预览' });
            return;
        }

        // 平台模态框不可用（例如页面不在平台框架里）：退回新窗口打开
        window.open(url, '_blank');
    }

    // 给一个打印入口绑定点击
    function bind(element) {
        var $element = $(element);
        var url = $element.attr('ea-print-url');
        if (!url) {
            // 不是打印入口（或服务端未装配、设计态占位）
            return;
        }

        if ($element.data('ea-print-bound')) {
            return;
        }
        $element.data('ea-print-bound', true);

        var scope = $element.attr('ea-print-scope');
        var inputId = $element.attr('ea-print-input');

        $element.on('click', function (event) {
            // 阻止浏览器默认行为（href 导航）：打印动作由脚本完成，
            // 否则会出现“页内 iframe 发起一次 + 跳转后的打印页再发起一次”这种重复执行
            event.preventDefault();

            // 同一入口短时间内重复触发（双击、重复绑定）只处理一次：一次点击只发起一个动作
            var now = Date.now();
            if (now - triggeredAt < TRIGGER_GUARD) {
                return false;
            }
            triggeredAt = now;

            var keys = collectKeys(scope, inputId);
            if (keys && keys.length === 0) {
                window.alert(scope === 'Selected' ? '请先勾选要打印的数据。' : '当前页没有可打印的数据。');
                return false;
            }

            var target = withKeys(url, keys);
            var mode = modeOf(target);
            if (IN_PLACE_MODES[mode]) {
                runInPlace(target, mode);
            }
            else if (mode === PREVIEW_MODE) {
                openPreviewModal(target);
            }
            else {
                window.open(target, '_blank');
            }
            return false;
        });
    }

    // 扫描页面上的打印入口并绑定（服务端把本函数注册进页面）
    window.eaPrintBatchButton = function (context) {
        var container = context ? $(context) : $(document);
        container.find('[ea-print-url]').each(function () {
            bind(this);
        });
    };

    // 兼容旧写法：$(selector).printBatchButton()
    $.fn.printBatchButton = function () {
        return this.each(function () {
            bind(this);
        });
    };
})(window.jQuery);
