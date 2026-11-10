/**
链接右键菜单，提供在对话框、新标签、新窗口中打开链接的能力
@class Ea.LinkMenu
@static
**/
Ea.LinkMenu = (function () {

    // 打开方式
    const DIALOG = 'dialog';
    const MDI = 'mdi';
    const BLANK = 'blank';

    // 链接的预设目标（对应服务端 AnchorTarget 输出的 a-xxx 样式类）
    const TARGET_SELF = 'self';
    const TARGET_MODAL = 'modal';
    const TARGET_MDI = 'mdi';
    const TARGET_BLANK = 'blank';

    // 各类预设目标可升级到的打开方式（由轻到重）
    const UPGRADES = {
        self: [DIALOG, MDI, BLANK],
        modal: [MDI, BLANK],
        mdi: [BLANK],
        blank: []
    };

    // 模态窗口标记参数（见服务端 Control.SYS_PARAM_MODAL_FLAG）
    const MODAL_FLAG_PARAM = 'Modal.Flag';

    // 平台内部的局部刷新参数（见服务端 WebUtil.QUERY_PARAM_PPCI、WebUtil.QUERY_PARAM_PAGE_LEVEL）
    // 带上它们直接打开地址时，服务端只返回片段并以脚本/纯文本方式输出，页面会显示成一堆源码
    const INTERNAL_PARAM_NAMES = ['_ppci_', '_ppl_'];

    // 服务端生成的打开脚本：Ea.modal('url', 'ExtraLarge', {...})、Ea.Pages.openMdi('url')
    const ONCLICK_URL_PATTERN = /Ea\.(?:Pages\.)?(?:modal|openMdi)\(\s*(['"])((?:[^'"\\]|\\.)*)\1/;

    // 打开方式定义
    const OPENERS = {
        // 对话框，与链接控件的模态窗口预设保持一致
        dialog: {
            text: '在对话框中打开',
            open: function (url) { Ea.modal(toModalUrl(url), 'ExtraLarge'); }
        },
        // 多文档窗口的新标签
        mdi: {
            text: '在新标签中打开',
            open: function (url) { Ea.Pages.openMdi(toTagUrl(url)); }
        },
        // 浏览器新窗口：等同点击 <a href="xxx" target="_blank"> 链接
        blank: {
            text: '在新窗口中打开',
            open: function (url) {
                const a = document.createElement('a');
                a.href = toTagUrl(url);
                a.target = '_blank';
                a.style.display = 'none';
                document.body.appendChild(a);
                a.click();
                a.remove();
            }
        }
    };

    // 全局开关：是否启用本功能，以及允许使用哪些打开方式（页面脚本中可随时修改）
    const config = $.extend({
        enabled: true,
        dialog: true,
        mdi: true,
        blank: true
    }, (window.$Ea && window.$Ea.linkMenu) || {});

    // 菜单容器，所有链接共用一个
    let menuEl = null;
    // 是否已绑定隐藏菜单的全局事件
    let globalBinded = false;

    /**
     * 创建（或获取）菜单容器
     */
    function ensureMenu() {
        if (menuEl) return menuEl;

        menuEl = $('<ul/>', { 'class': 'dropdown-menu', 'role': 'menu' })
            .css({
                position: 'fixed',
                'z-index': 2000,
                display: 'none',
                'white-space': 'nowrap'
            })
            .appendTo(document.body);
        return menuEl;
    }

    /**
     * 隐藏菜单
     */
    function hide() {
        if (menuEl) menuEl.css('display', 'none');
    }

    /**
     * 绑定隐藏菜单的全局事件（只绑一次）
     */
    function bindGlobal() {
        if (globalBinded) return;
        globalBinded = true;

        // 点击菜单以外的地方
        $(document).on('mousedown.earlinkmenu', function (event) {
            if (menuEl && !$(event.target).closest('.dropdown-menu').length) hide();
        });
        // 按 Esc
        $(document).on('keydown.earlinkmenu', function (event) {
            if (event.key === 'Escape') hide();
        });
        // 滚动、改变窗口大小、窗口失去焦点
        $(window).on('scroll.earlinkmenu resize.earlinkmenu blur.earlinkmenu', hide);
    }

    /**
     * 显示菜单
     * @param {Number} x 鼠标横坐标
     * @param {Number} y 鼠标纵坐标
     * @param {Array} kinds 打开方式集合
     * @param {String} url 链接的目标地址
     */
    function show(x, y, kinds, url) {
        const el = ensureMenu();
        el.empty();

        for (let i = 0; i < kinds.length; i++) {
            const kind = kinds[i];
            $('<li/>').append($('<a/>', {
                'class': 'dropdown-item',
                'href': 'javascript:void(0);',
                'role': 'menuitem',
                'text': OPENERS[kind].text,
                'click': function () {
                    hide();
                    OPENERS[kind].open(url);
                }
            })).appendTo(el);
        }

        // 先在鼠标位置显示，再收敛到视口内
        el.css({ left: x, top: y, display: 'block' });
        const width = el.outerWidth(), height = el.outerHeight();
        el.css({
            left: Math.max(4, Math.min(x, $(window).width() - width - 4)),
            top: Math.max(4, Math.min(y, $(window).height() - height - 4))
        });
    }

    /**
     * 解析地址（相对地址按当前页面补全）
     * @param {String} url
     * @returns {Object} URL 对象，无法解析时返回 null
     */
    function toUrlObject(url) {
        try {
            return new URL(url, window.location.href);
        }
        catch (e) {
            return null;
        }
    }

    /**
     * 去掉平台内部的局部刷新参数（保留其它参数不动）
     * @param {URL} u 地址对象
     * @returns {Boolean} 是否删除过参数
     */
    function removeInternalParams(u) {
        let removed = false;
        for (let i = 0; i < INTERNAL_PARAM_NAMES.length; i++) {
            const name = INTERNAL_PARAM_NAMES[i];
            if (!u.searchParams.has(name)) continue;
            u.searchParams.delete(name);
            removed = true;
        }
        return removed;
    }

    /**
     * 取得以模态对话方式打开时的地址（补上模态窗口标记）
     * @param {String} url
     */
    function toModalUrl(url) {
        const u = toUrlObject(url);
        if (!u) return url;
        // 对话框按完整页面加载，不能带局部刷新参数
        removeInternalParams(u);
        u.searchParams.set(MODAL_FLAG_PARAM, 'true');
        return u.href;
    }

    /**
     * 取得以新标签、新窗口方式打开时的地址（去掉模态窗口标记和局部刷新参数）
     * @param {String} url
     */
    function toTagUrl(url) {
        const u = toUrlObject(url);
        if (!u) return url;
        const removed = removeInternalParams(u);
        const hasModalFlag = u.searchParams.has(MODAL_FLAG_PARAM);
        // 没有需要去掉的参数时保持原地址不变
        if (!removed && !hasModalFlag) return url;
        u.searchParams.delete(MODAL_FLAG_PARAM);
        return u.href;
    }

    /**
     * 是否为可交给右键菜单处理的地址（排除脚本、锚点、外部站点）
     * @param {String} url
     */
    function isNavigableUrl(url) {
        if (!url) return false;
        const lower = url.toLowerCase();
        if (lower.startsWith('javascript:') || lower.charAt(0) === '#') return false;
        if (lower.startsWith('http://') || lower.startsWith('https://')) {
            const u = toUrlObject(url);
            return !!u && u.origin === window.location.origin;
        }
        return true;
    }

    /**
     * 反转义服务端脚本中的字符串（见服务端 JsUtil.Escape）
     * @param {String} text
     */
    function unescapeJsString(text) {
        return text.replace(/\\(x[0-9a-fA-F]{2}|u[0-9a-fA-F]{4}|.)/g, function (all, ch) {
            const tag = ch.charAt(0);
            if (tag === 'x' || tag === 'u') return String.fromCharCode(parseInt(ch.slice(1), 16));
            switch (tag) {
                case 'n': return '\n';
                case 'r': return '\r';
                case 't': return '\t';
                case 'b': return '\b';
                case 'f': return '\f';
                // 其余情况（包括 \' \" \\ \/）都是字符本身
                default: return ch;
            }
        });
    }

    /**
     * 判断链接的预设目标
     * @param {Object} a jQuery 链接对象
     * @returns {String} 预设目标，不处理时返回 null
     */
    function detectTarget(a) {
        if (a.hasClass('a-modal')) return TARGET_MODAL;
        if (a.hasClass('a-mdi')) return TARGET_MDI;
        if (a.hasClass('a-blank')) return TARGET_BLANK;
        // 指定了目标（如父窗口、根窗口）的链接不做处理
        if (a.attr('target')) return null;
        return TARGET_SELF;
    }

    /**
     * 取得链接的目标地址
     * @param {Object} a jQuery 链接对象
     * @param {String} target 链接的预设目标
     */
    function resolveUrl(a, target) {
        // 普通链接的地址就在 href 中
        if (target === TARGET_SELF) {
            const href = a.attr('href') || '';
            return isNavigableUrl(href) ? href : null;
        }

        // 对话框、新标签链接的地址在 onclick 脚本中
        const onclick = a.attr('onclick') || '';
        const match = ONCLICK_URL_PATTERN.exec(onclick);
        return match ? unescapeJsString(match[2]) : null;
    }

    /**
     * 生成本次右键的菜单数据
     * @param {Object} a jQuery 链接对象
     * @returns {Object} 菜单数据 { url, kinds }，不需要菜单时返回 null
     */
    function buildMenu(a) {
        const target = detectTarget(a);
        if (!target) return null;

        const upgrades = UPGRADES[target];
        if (!upgrades || upgrades.length === 0) return null;

        const url = resolveUrl(a, target);
        if (!url) return null;

        // 按全局开关过滤打开方式
        const kinds = [];
        for (let i = 0; i < upgrades.length; i++) {
            if (config[upgrades[i]]) kinds.push(upgrades[i]);
        }
        if (kinds.length === 0) return null;

        return { url: url, kinds: kinds };
    }

    /**
     * 为链接绑定右键菜单
     * @param {Object} links jQuery 链接集合
     */
    function bind(links) {
        links.on('contextmenu', function (event) {
            if (!config.enabled) return;

            const menu = buildMenu($(event.currentTarget));
            // 没有可用的打开方式时，保持浏览器原生的右键菜单
            if (!menu) return;

            event.preventDefault();
            bindGlobal();
            show(event.clientX, event.clientY, menu.kinds, menu.url);
        });
    }

    /**
     * 设置全局开关
     * @param {Object} partial 部分配置，如 { blank: false }
     */
    function setConfig(partial) {
        if (partial) $.extend(config, partial);
        return config;
    }

    /**
     * 判断某种打开方式是否可用（受全局开关控制）
     * @param {String} kind 打开方式：dialog、mdi、blank
     */
    function isEnabled(kind) {
        return !!(config.enabled && config[kind] && OPENERS[kind]);
    }

    /**
     * 取得打开方式的显示文字
     * @param {String} kind 打开方式：dialog、mdi、blank
     */
    function getText(kind) {
        return OPENERS[kind] ? OPENERS[kind].text : '';
    }

    /**
     * 以指定的打开方式打开地址
     * @param {String} kind 打开方式：dialog、mdi、blank
     * @param {String} url 目标地址
     * @returns {Boolean} 是否执行了打开动作
     */
    function open(kind, url) {
        if (!url || !isEnabled(kind)) return false;
        OPENERS[kind].open(url);
        return true;
    }

    return {
        /**
         * 全局开关（enabled、dialog、mdi、blank）
         */
        config,
        /**
         * 设置全局开关
         */
        setConfig,
        /**
         * 判断某种打开方式是否可用
         */
        isEnabled,
        /**
         * 取得打开方式的显示文字
         */
        getText,
        /**
         * 以指定的打开方式打开地址
         */
        open,
        /**
         * 为链接绑定右键菜单
         */
        bind
    };
})();
