// Markdown 字段编辑器的按需加载脚本。
//
// 背景：最简模式只渲染 textarea + “切换为高级模式”按钮，页面加载时不引入 editormd
//（editormd.min.js 与 editormd.css 都比较大）。点击按钮后才动态加载并在 holder 上初始化。
// 高级模式（simpleMode=false）也走同一加载器，页面加载后立即初始化。
//
// 服务端契约（Ea.Web.UI.MarkdownEditor 渲染）：
//   simpleMode    : 是否最简模式
//   toolbarId     : 顶菜单容器 id（最简模式存在）
//   holderId      : 承载 textarea 的容器 id，editormd 在此初始化
//   cssUrl        : editormd.css 地址
//   jsUrl         : editormd.min.js 地址
//   switchText    : 切换按钮文案
//   editorOptions : 传给 editormd 的选项（path/height/imageUpload 等）
(function (window, document) {
    'use strict';

    // 已定义则直接返回：同一页面可能多次引入本脚本（每个 Markdown 控件都会注册一次）
    window.Ea = window.Ea || {};
    window.Ea.UI = window.Ea.UI || {};
    if (window.Ea.UI.MarkdownEditor) {
        return;
    }

    var INITIALIZED_ATTRIBUTE = 'data-ea-markdown-initialized';
    var CSS_ATTRIBUTE = 'data-ea-markdown-css';
    var SWITCH_ATTRIBUTE = 'data-ea-markdown-switch';
    var DEFAULT_SWITCH_TEXT = '切换为高级模式';

    // 资源加载中的共享 Promise：同一页面多个控件只加载一次
    var pendingAssets = null;

    // 动态插入样式（幂等）
    function ensureCss(cssUrl) {
        if (!cssUrl || document.querySelector('link[' + CSS_ATTRIBUTE + ']')) {
            return;
        }

        var link = document.createElement('link');
        link.rel = 'stylesheet';
        link.href = cssUrl;
        link.setAttribute(CSS_ATTRIBUTE, '1');
        document.head.appendChild(link);
    }

    // 动态加载 editormd 主脚本；css 与 js 一起等待
    function ensureAssets(cssUrl, jsUrl) {
        ensureCss(cssUrl);

        if (window.editormd) {
            return Promise.resolve();
        }
        if (pendingAssets) {
            return pendingAssets;
        }

        pendingAssets = new Promise(function (resolve, reject) {
            var script = document.createElement('script');
            script.src = jsUrl;
            script.onload = function () {
                resolve();
            };
            script.onerror = function () {
                pendingAssets = null;
                reject(new Error('Failed to load ' + jsUrl));
            };
            document.head.appendChild(script);
        });
        return pendingAssets;
    }

    // 初始化单个控件
    function init(options) {
        if (!options || !options.holderId) {
            return;
        }

        var holder = document.getElementById(options.holderId);
        if (!holder || holder.getAttribute(INITIALIZED_ATTRIBUTE) === '1') {
            return;
        }

        var toolbar = options.toolbarId ? document.getElementById(options.toolbarId) : null;
        var button = toolbar ? toolbar.querySelector('[' + SWITCH_ATTRIBUTE + ']') : null;
        var switchText = options.switchText || DEFAULT_SWITCH_TEXT;
        var starting = false;
        var editor = null;

        function start() {
            if (editor || starting) {
                return;
            }
            starting = true;

            if (button) {
                button.disabled = true;
                button.textContent = '正在加载…';
            }

            ensureAssets(options.cssUrl, options.jsUrl).then(function () {
                editor = window.editormd(options.holderId, options.editorOptions || {});
                holder.setAttribute(INITIALIZED_ATTRIBUTE, '1');
                if (toolbar) {
                    // 顶菜单带 Bootstrap 的 d-flex（display:flex !important），
                    // 普通内联 display:none 会被 !important 覆盖，必须同时声明 important
                    toolbar.style.setProperty('display', 'none', 'important');
                }
            }).catch(function (error) {
                starting = false;
                if (button) {
                    button.disabled = false;
                    button.textContent = switchText;
                }
                if (window.console && window.console.error) {
                    window.console.error(error);
                }
                if (window.Ea && typeof window.Ea.alert === 'function') {
                    window.Ea.alert('Markdown 编辑器加载失败，请检查网络后重试。');
                }
                else {
                    window.alert('Markdown 编辑器加载失败，请检查网络后重试。');
                }
            });
        }

        if (options.simpleMode === false) {
            if (document.readyState === 'loading') {
                document.addEventListener('DOMContentLoaded', start);
            }
            else {
                start();
            }
        }
        else if (button) {
            button.addEventListener('click', start);
        }
    }

    window.Ea.UI.MarkdownEditor = {
        init: init
    };
})(window, document);
