/**
 * MDI 页头右侧按钮的窄屏收起
 *
 * 渐进增强：脚本未执行时右侧按钮保持原样平铺；脚本执行后由 CSS 在窄屏
 * （< 768px）折叠为竖向三点菜单，宽屏布局保持不变。
 */
(function ($) {
    'use strict';

    var NARROW_QUERY = '(max-width: 767.98px)';
    var ENHANCED_CLASS = 'ea-mdihead-actions-enhanced';
    var OPEN_CLASS = 'ea-mdihead-actions-open';
    var TOGGLE_CLASS = 'ea-mdihead-actions-toggle';
    var ENHANCED_ATTR = 'data-ea-mdihead-enhanced';
    var HEADS_SELECTOR = 'div.ea-mdihead';
    var OPEN_HEADS_SELECTOR = 'div.ea-mdihead.' + ENHANCED_CLASS + '.' + OPEN_CLASS;
    var RIGHT_CLASS = 'right';

    var media = window.matchMedia ? window.matchMedia(NARROW_QUERY) : null;

    function isNarrow() {
        return media ? media.matches : window.innerWidth <= 767;
    }

    /**
     * 取页头直接子级里的 toggle 按钮（不用 :scope，兼容更老的浏览器）
     */
    function getToggle(head) {
        var children = head.children;
        for (var i = 0; i < children.length; i++) {
            if (children[i].classList && children[i].classList.contains(TOGGLE_CLASS)) {
                return children[i];
            }
        }
        return null;
    }

    /**
     * 取页头直接子级里的右侧按钮容器
     */
    function getRight(head) {
        var children = head.children;
        for (var i = 0; i < children.length; i++) {
            if (children[i].classList && children[i].classList.contains(RIGHT_CLASS)) {
                return children[i];
            }
        }
        return null;
    }

    function setExpanded(head, expanded) {
        if (!head) {
            return;
        }

        if (expanded) {
            head.classList.add(OPEN_CLASS);
        } else {
            head.classList.remove(OPEN_CLASS);
        }

        var toggle = getToggle(head);
        if (toggle) {
            toggle.setAttribute('aria-expanded', expanded ? 'true' : 'false');
        }

        if (!expanded) {
            // 收起时一并清除 dropdown 的临时状态，避免下次展开残留
            var right = getRight(head);
            if (right) {
                right.classList.remove('ea-mdihead-actions-dropdown-open');
            }
        }
    }

    function closeAll() {
        var heads = document.querySelectorAll(OPEN_HEADS_SELECTOR);
        for (var i = 0; i < heads.length; i++) {
            setExpanded(heads[i], false);
        }
    }

    /**
     * 增强单个页头：右侧有内容且未增强过时，插入 toggle 按钮
     */
    function enhance(head) {
        if (!head || head.nodeType !== 1 || head.hasAttribute(ENHANCED_ATTR)) {
            return;
        }

        var right = getRight(head);
        // 只有一个按钮/链接时不收起，直接呈现；无内容时也不需要 toggle
        if (!right || right.children.length < 2 || !right.parentNode) {
            return;
        }

        var toggle = document.createElement('button');
        toggle.type = 'button';
        toggle.className = TOGGLE_CLASS;
        toggle.title = '更多操作';
        toggle.setAttribute('aria-label', '更多操作');
        toggle.setAttribute('aria-expanded', 'false');

        head.insertBefore(toggle, right);
        head.setAttribute(ENHANCED_ATTR, '1');
        head.classList.add(ENHANCED_CLASS);
    }

    /**
     * 增强指定根节点下的全部页头（幂等）
     */
    function enhanceAll(root) {
        var scope = root || document;

        if (scope.nodeType === 1 && scope.matches && scope.matches(HEADS_SELECTOR)) {
            enhance(scope);
        }

        if (!scope.querySelectorAll) {
            return;
        }

        var heads = scope.querySelectorAll(HEADS_SELECTOR);
        for (var i = 0; i < heads.length; i++) {
            enhance(heads[i]);
        }
    }

    // 点击 toggle 展开/收起；点击浮层外的区域关闭
    document.addEventListener('click', function (event) {
        var target = event.target;
        if (!target || target.nodeType !== 1) {
            return;
        }

        var toggle = target.closest ? target.closest('.' + TOGGLE_CLASS) : null;
        if (toggle && toggle.parentNode && toggle.parentNode.classList.contains(ENHANCED_CLASS)) {
            event.preventDefault();
            setExpanded(toggle.parentNode, !toggle.parentNode.classList.contains(OPEN_CLASS));
            return;
        }

        var openedHead = target.closest ? target.closest(OPEN_HEADS_SELECTOR) : null;
        if (!openedHead) {
            closeAll();
            return;
        }

        // 点击浮层内的链接/按钮后收起；输入框、下拉等控件保持展开，避免打断操作
        // dropdown 的切换按钮（data-bs-toggle="dropdown"）不收起，否则菜单刚展开就被隐藏
        var action = target.closest('a, button');
        if (action && !action.matches('[data-bs-toggle="dropdown"], .dropdown-toggle')) {
            var right = getRight(openedHead);
            if (right && right.contains(action)) {
                setExpanded(openedHead, false);
            }
        }
    }, true);

    // Esc 关闭并把焦点还给 toggle
    document.addEventListener('keydown', function (event) {
        if (event.key !== 'Escape' && event.keyCode !== 27) {
            return;
        }

        var heads = document.querySelectorAll(OPEN_HEADS_SELECTOR);
        if (heads.length === 0) {
            return;
        }

        var head = heads[heads.length - 1];
        setExpanded(head, false);

        var toggle = getToggle(head);
        if (toggle) {
            toggle.focus();
        }
    });

    /**
     * dropdown 展开时临时取消浮层的滚动裁剪，避免菜单被 overflow 裁掉或被迫向上翻转
     */
    function setDropdownOpen(target, open) {
        var head = target && target.closest
            ? target.closest('div.ea-mdihead.' + ENHANCED_CLASS + '.' + OPEN_CLASS)
            : null;
        if (!head) {
            return;
        }

        var right = getRight(head);
        if (!right) {
            return;
        }

        if (open) {
            right.classList.add('ea-mdihead-actions-dropdown-open');
        } else {
            right.classList.remove('ea-mdihead-actions-dropdown-open');
        }
    }

    document.addEventListener('show.bs.dropdown', function (event) {
        setDropdownOpen(event.target, true);
    });

    document.addEventListener('hidden.bs.dropdown', function (event) {
        setDropdownOpen(event.target, false);
    });

    // 切回宽屏时清掉展开状态（宽屏下 toggle 本身是隐藏的）
    function onMediaChange() {
        if (!isNarrow()) {
            closeAll();
        }
    }

    if (media) {
        if (media.addEventListener) {
            media.addEventListener('change', onMediaChange);
        } else if (media.addListener) {
            media.addListener(onMediaChange);
        }
    }

    /**
     * 监听动态创建的页头（SPA 局部替换、Ea.Mdi.Iframes.js 的窗口管理页头等）
     */
    function observe() {
        if (!window.MutationObserver || !document.documentElement) {
            return;
        }

        var pending = [];
        var scheduled = false;

        var observer = new MutationObserver(function (records) {
            for (var i = 0; i < records.length; i++) {
                var added = records[i].addedNodes;
                for (var j = 0; j < added.length; j++) {
                    if (added[j].nodeType === 1) {
                        pending.push(added[j]);
                    }
                }
            }

            if (scheduled) {
                return;
            }

            scheduled = true;
            window.requestAnimationFrame(function () {
                scheduled = false;
                var nodes = pending;
                pending = [];
                for (var k = 0; k < nodes.length; k++) {
                    enhanceAll(nodes[k]);
                }
            });
        });

        observer.observe(document.documentElement, { childList: true, subtree: true });
    }

    $(function () {
        enhanceAll(document);
        observe();
    });

    Ea.UI = Ea.UI || {};
    Ea.UI.mdiHead = {
        enhanceAll: enhanceAll,
        closeAll: closeAll
    };
})(jQuery);
