/**
 * 鼠标拖动滚动（画布平移）
 * - 按住鼠标左键拖动，按位移设置容器的 scrollLeft / scrollTop
 * - 位移超过阈值才判定为拖动，拖动结束后拦截一次 click，不影响内部链接点击
 * - 触摸设备保留浏览器原生滚动
 * @class $.enableDragScroll
 */
(function ($) {
    'use strict';

    function enableDragScroll(el, options) {
        if (!el || el.__eaDragScrollBound) {
            return;
        }
        el.__eaDragScrollBound = true;

        var threshold = (options && options.threshold) || 5;
        var down = false, moved = false, pointerId = null;
        var startX = 0, startY = 0, startLeft = 0, startTop = 0;
        var lastUserSelect = null;
        var lastCursor = null;

        // 按在滚动条上时不接管拖动（滚动条事件 target 是容器本身）
        function isScrollbarHit(e) {
            if (e.target !== el) {
                return false;
            }
            var rect = el.getBoundingClientRect();
            return e.clientX - rect.left >= el.clientWidth ||
                   e.clientY - rect.top >= el.clientHeight;
        }

        // 输入控件内不接管拖动，避免影响文本选择
        function isEditable(target) {
            if (!target || target.nodeType !== 1 || !target.closest) {
                return false;
            }
            return !!target.closest('input,textarea,select,[contenteditable="true"]');
        }

        function onPointerDown(e) {
            // 只处理鼠标左键/触控笔；触屏保留原生惯性滚动
            if (e.button !== 0 || e.pointerType === 'touch') {
                return;
            }
            if (isScrollbarHit(e) || isEditable(e.target)) {
                return;
            }
            down = true;
            moved = false;
            pointerId = e.pointerId;
            startX = e.clientX;
            startY = e.clientY;
            startLeft = el.scrollLeft;
            startTop = el.scrollTop;
            window.addEventListener('pointermove', onPointerMove);
            window.addEventListener('pointerup', finish);
            window.addEventListener('pointercancel', finish);
        }

        function onPointerMove(e) {
            if (!down || e.pointerId !== pointerId) {
                return;
            }
            var dx = e.clientX - startX;
            var dy = e.clientY - startY;
            if (!moved) {
                if (Math.sqrt(dx * dx + dy * dy) < threshold) {
                    return;
                }
                moved = true;
                el.classList.add('ea-dragging');
                lastUserSelect = el.style.userSelect;
                lastCursor = el.style.cursor;
                el.style.userSelect = 'none';
                el.style.cursor = 'grabbing';
                var selection = window.getSelection && window.getSelection();
                if (selection && selection.removeAllRanges) {
                    selection.removeAllRanges();
                }
            }
            el.scrollLeft = startLeft - dx;
            el.scrollTop = startTop - dy;
        }

        function swallowClick(e) {
            e.preventDefault();
            e.stopPropagation();
        }

        function finish(e) {
            if (!down || (e && e.pointerId !== pointerId)) {
                return;
            }
            down = false;
            window.removeEventListener('pointermove', onPointerMove);
            window.removeEventListener('pointerup', finish);
            window.removeEventListener('pointercancel', finish);
            if (moved) {
                el.classList.remove('ea-dragging');
                el.style.userSelect = lastUserSelect || '';
                el.style.cursor = lastCursor || '';
                // 拖动结束后拦截紧随其后的一次 click，避免误触内部链接
                window.addEventListener('click', swallowClick, true);
                setTimeout(function () {
                    window.removeEventListener('click', swallowClick, true);
                }, 0);
            }
            pointerId = null;
            moved = false;
        }

        // 防止按住链接/图片拖动时触发浏览器原生拖拽
        function onDragStart(e) {
            if (down) {
                e.preventDefault();
            }
        }

        el.addEventListener('pointerdown', onPointerDown);
        el.addEventListener('dragstart', onDragStart);
    }

    $.fn.enableDragScroll = function (options) {
        return this.each(function () {
            enableDragScroll(this, options);
        });
    };

    window.enableDragScroll = enableDragScroll;

})(jQuery);
