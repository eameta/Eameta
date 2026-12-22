/**
主题切换控件（浅色 / 深色 / 自动）
- 固定使用 localStorage 的 theme 键；
- 支持页面内多个实例、系统偏好变化、同源 iframe 同步；
- 脚本可重复加载，初始化幂等。
@class Ea.ThemeSwitch
*/
(function () {
    'use strict';

    // 存储键固定为官方使用的 theme，不对外暴露
    var STORAGE_KEY = 'theme';
    var THEME_ATTRIBUTE = 'data-bs-theme';
    var VALUE_ATTRIBUTE = 'data-bs-theme-value';
    var SWITCH_SELECTOR = '[data-ea-theme-switch]';
    var VALUE_SELECTOR = '[' + VALUE_ATTRIBUTE + ']';
    var ICON_ATTRIBUTE = 'data-ea-theme-icon';
    var LABEL_ATTRIBUTE = 'data-ea-theme-label';
    var FRAME_ATTRIBUTE = 'data-ea-theme-frame';

    var THEME_LIGHT = 'light';
    var THEME_DARK = 'dark';
    var THEME_AUTO = 'auto';

    var api = window.EaThemeSwitch;

    if (!api) {
        api = window.EaThemeSwitch = createApi();
    }

    // 加载时立即应用一次，尽量避免首屏闪烁
    api.apply();

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', api.init);
    } else {
        api.init();
    }

    function createApi() {
        var bound = false;
        var media = window.matchMedia ? window.matchMedia('(prefers-color-scheme: dark)') : null;
        var watchedDocuments = [];

        return {
            apply: apply,
            init: init,
            getStoredTheme: getStoredTheme,
            getPreferredTheme: getPreferredTheme
        };

        function isTheme(value) {
            return value === THEME_LIGHT || value === THEME_DARK || value === THEME_AUTO;
        }

        // 读取已保存的主题偏好
        function getStoredTheme() {
            try {
                var value = window.localStorage.getItem(STORAGE_KEY);
                return isTheme(value) ? value : null;
            } catch (e) {
                return null;
            }
        }

        // 保存主题偏好
        function setStoredTheme(theme) {
            if (!isTheme(theme)) {
                return;
            }
            try {
                window.localStorage.setItem(STORAGE_KEY, theme);
            } catch (e) {
                // 隐私模式或存储被禁用时忽略
            }
        }

        // 未保存过偏好时按“自动”处理
        function getPreferredTheme() {
            return getStoredTheme() || THEME_AUTO;
        }

        function getSystemTheme() {
            return media && media.matches ? THEME_DARK : THEME_LIGHT;
        }

        // 把偏好解析成实际生效的 light / dark
        function resolveTheme(theme) {
            if (theme === THEME_AUTO) {
                return getSystemTheme();
            }
            return theme === THEME_DARK ? THEME_DARK : THEME_LIGHT;
        }

        function applyToDocument(targetDocument, theme) {
            if (targetDocument && targetDocument.documentElement) {
                targetDocument.documentElement.setAttribute(THEME_ATTRIBUTE, theme);
            }
        }

        // 跨域 iframe 取不到 contentDocument，静默返回 null
        function getFrameDocument(frame) {
            try {
                return frame.contentDocument || null;
            } catch (e) {
                return null;
            }
        }

        // 监听 iframe 加载，加载完成后重新应用主题
        function bindFrame(frame) {
            if (frame.getAttribute(FRAME_ATTRIBUTE)) {
                return;
            }
            frame.setAttribute(FRAME_ATTRIBUTE, '1');
            frame.addEventListener('load', function () {
                applyToFrame(frame, resolveTheme(getPreferredTheme()));
            });
        }

        // 观察文档中新增的 iframe（MDI 等运行时打开的窗口），并捕获嵌套 iframe 的 load
        function watchDocument(targetDocument) {
            if (!targetDocument || !targetDocument.documentElement) {
                return;
            }
            if (watchedDocuments.indexOf(targetDocument) >= 0) {
                return;
            }
            watchedDocuments.push(targetDocument);

            // load 事件不冒泡，但可以在捕获阶段监听到 iframe 的加载
            targetDocument.addEventListener('load', function (event) {
                var frame = event.target;
                if (frame && frame.tagName === 'IFRAME') {
                    applyToFrame(frame, resolveTheme(getPreferredTheme()));
                }
            }, true);

            if (!window.MutationObserver) {
                return;
            }

            var observer = new MutationObserver(function (mutations) {
                var theme = resolveTheme(getPreferredTheme());

                for (var i = 0; i < mutations.length; i++) {
                    var addedNodes = mutations[i].addedNodes;

                    for (var j = 0; j < addedNodes.length; j++) {
                        var node = addedNodes[j];
                        if (!node || node.nodeType !== 1) {
                            continue;
                        }

                        if (node.tagName === 'IFRAME') {
                            applyToFrame(node, theme);
                            continue;
                        }

                        if (node.querySelectorAll) {
                            var frames = node.querySelectorAll('iframe');
                            for (var k = 0; k < frames.length; k++) {
                                applyToFrame(frames[k], theme);
                            }
                        }
                    }
                }
            });
            observer.observe(targetDocument.documentElement, { childList: true, subtree: true });
        }

        function applyToFrame(frame, theme) {
            bindFrame(frame);

            var childDocument = getFrameDocument(frame);
            if (!childDocument) {
                return;
            }

            applyToDocument(childDocument, theme);
            watchDocument(childDocument);
            applyToFrames(childDocument, theme);
        }

        // 同步同源 iframe（含嵌套 iframe）；跨域访问失败时静默跳过
        function applyToFrames(targetDocument, theme) {
            var frames = targetDocument.querySelectorAll('iframe');

            for (var i = 0; i < frames.length; i++) {
                applyToFrame(frames[i], theme);
            }
        }

        function apply() {
            var theme = resolveTheme(getPreferredTheme());
            applyToDocument(document, theme);
            applyToFrames(document, theme);
        }

        function syncSwitch(element, preference, focus) {
            var items = element.querySelectorAll(VALUE_SELECTOR);
            var activeItem = null;

            for (var i = 0; i < items.length; i++) {
                var item = items[i];
                var active = item.getAttribute(VALUE_ATTRIBUTE) === preference;

                if (active) {
                    item.classList.add('active');
                    item.setAttribute('aria-pressed', 'true');
                    activeItem = item;
                } else {
                    item.classList.remove('active');
                    item.setAttribute('aria-pressed', 'false');
                }
            }

            var button = element.querySelector('button');
            if (!button) {
                return;
            }

            var icons = button.querySelectorAll('[' + ICON_ATTRIBUTE + ']');
            for (var j = 0; j < icons.length; j++) {
                var icon = icons[j];
                icon.style.display = icon.getAttribute(ICON_ATTRIBUTE) === preference ? '' : 'none';
            }

            var label = button.getAttribute(LABEL_ATTRIBUTE);
            if (label && activeItem) {
                button.setAttribute('aria-label',
                    label + ' (' + activeItem.textContent.replace(/\s+/g, ' ').trim() + ')');
            }

            if (focus) {
                button.focus();
            }
        }

        function syncAll(preference, focus) {
            var switches = document.querySelectorAll(SWITCH_SELECTOR);

            for (var i = 0; i < switches.length; i++) {
                syncSwitch(switches[i], preference, focus);
            }
        }

        function onClick(event) {
            var target = event.target;
            if (!target || !target.closest) {
                return;
            }

            var item = target.closest(VALUE_SELECTOR);
            if (!item) {
                return;
            }

            var element = item.closest(SWITCH_SELECTOR);
            if (!element) {
                return;
            }

            var theme = item.getAttribute(VALUE_ATTRIBUTE);
            if (!isTheme(theme)) {
                return;
            }

            setStoredTheme(theme);
            apply();
            syncAll(theme, true);
        }

        function onSystemThemeChanged() {
            var stored = getStoredTheme();
            if (stored === THEME_LIGHT || stored === THEME_DARK) {
                return;
            }

            apply();
            syncAll(getPreferredTheme());
        }

        function onStorageChanged(event) {
            if (event && event.key && event.key !== STORAGE_KEY) {
                return;
            }

            apply();
            syncAll(getPreferredTheme());
        }

        function init() {
            if (!bound) {
                bound = true;

                document.addEventListener('click', onClick);
                watchDocument(document);

                if (media) {
                    if (media.addEventListener) {
                        media.addEventListener('change', onSystemThemeChanged);
                    } else if (media.addListener) {
                        media.addListener(onSystemThemeChanged);
                    }
                }

                window.addEventListener('storage', onStorageChanged);
            }

            syncAll(getPreferredTheme());
            apply();
        }
    }
})();
