/**
无序列表型树形控件
@class $.ulTreeView
*/
(function ($) {
    $.fn.ulTreeView = function (options) {
        options = $.extend({
            exclusive: true,
            openLevel: 0
        }, options);

        let root = this;

        // 浮层与视口保持的最小间距
        const popupGap = 8;

        // 参照 Bootstrap collapse：过渡结束（transitionend）后回调，无过渡时同步回调
        function onTransitionEnd(ul, callback) {
            let duration = parseFloat(window.getComputedStyle(ul[0]).transitionDuration) || 0;
            if (duration <= 0) {
                callback();
                return;
            }
            let done = false;
            let finish = function () {
                if (done) return;
                done = true;
                ul.off('transitionend', handler);
                callback();
            };
            let handler = function (event) {
                if (event.target !== ul[0] || event.propertyName !== 'height') return;
                finish();
            };
            ul.on('transitionend', handler);
            setTimeout(finish, duration * 1000 + 50);
        }

        // 是否以浮层方式呈现（收缩布局下的一级菜单为绝对定位）
        function isPopup(ul) {
            return ul.length > 0 && window.getComputedStyle(ul[0]).position === 'absolute';
        }

        // 浮层本身或其最近的一级浮层
        function owningPopup(ul) {
            let node = ul;
            while (node.length > 0) {
                if (window.getComputedStyle(node[0]).position === 'absolute') return node;
                node = node.parent().closest('ul');
            }
            return $();
        }

        function clearFit(ul) {
            if (!ul.length) return;
            ul.css('max-height', '');
            ul[0].style.removeProperty('--ea-popup-shift');
        }

        // 浮层按视口自适应：内容超高时限高并在内部滚动，空间不足时整体上移
        function fitPopup(ul) {
            if (!isPopup(ul)) return;
            clearFit(ul);

            const vh = document.documentElement.clientHeight || window.innerHeight;
            const available = vh - popupGap * 2;
            let rect = ul[0].getBoundingClientRect();

            if (rect.height > available) {
                ul.css('max-height', available + 'px');
                rect = ul[0].getBoundingClientRect();
            }

            let shift = 0;
            if (rect.bottom > vh - popupGap) shift = rect.bottom - (vh - popupGap);
            if (rect.top - shift < popupGap) shift = rect.top - popupGap;
            if (shift !== 0) ul[0].style.setProperty('--ea-popup-shift', -shift + 'px');
        }

        // 浮层关闭后：自身是浮层则清理内联适配，否则重算外层浮层
        function refitAfterClose(ul) {
            let owner = owningPopup(ul);
            if (!owner.length || owner[0] === ul[0]) {
                clearFit(ul);
                return;
            }
            fitPopup(owner);
        }

        // 刷新当前打开的浮层（浮层内展开/收起子菜单后重新适配）
        function refitOpenPopups() {
            root.find('li.open > ul').each(function () {
                fitPopup(owningPopup($(this)));
            });
        }

        // 视口尺寸变化、菜单容器滚动时重新适配浮层
        function bindViewport() {
            if (root.data('ulTreeViewViewport')) return;
            root.data('ulTreeViewViewport', true);

            let pending = false;
            const refit = function () {
                if (pending) return;
                pending = true;
                (window.requestAnimationFrame || function (callback) { setTimeout(callback, 16); })(function () {
                    pending = false;
                    refitOpenPopups();
                });
            };

            $(window).on('resize', refit);
            root.parents().addBack().each(function () {
                let overflowY = window.getComputedStyle(this).overflowY;
                if (overflowY === 'auto' || overflowY === 'scroll') $(this).on('scroll', refit);
            });
        }

        // 收起：参照 Bootstrap hide()
        function close(li) {
            let ul = li.children('ul');
            if (!ul.length || ul.hasClass('collapsing') || li.hasClass('close')) return;
            li.removeClass('open').addClass('close');
            // 无 collapse 类时直接隐藏（兜底）
            if (!ul.hasClass('collapse')) {
                ul.hide();
                refitAfterClose(ul);
                return;
            }
            // 记录当前高度，强制重排，再切换到 collapsing 并收起到 0
            ul.css('height', ul.height() + 'px');
            void ul[0].offsetHeight;
            ul.removeClass('collapse show').addClass('collapsing');
            ul.css('height', '0px');
            onTransitionEnd(ul, function () {
                ul.removeClass('collapsing').addClass('collapse');
                ul.css('height', '');
                refitAfterClose(ul);
            });
        }

        // 展开：参照 Bootstrap show()
        function open(li) {
            let ul = li.children('ul');
            if (!ul.length || ul.hasClass('collapsing') || li.hasClass('open')) return;
            li.removeClass('close').addClass('open');
            // 无 collapse 类时直接显示（兜底）
            if (!ul.hasClass('collapse')) {
                ul.show();
                fitPopup(owningPopup(ul));
                return;
            }
            // 移除 collapse 以显示，切换到 collapsing，从 0 过渡到内容高度
            ul.removeClass('collapse').addClass('collapsing');
            ul.css('height', '0px');
            void ul[0].offsetHeight;
            let target = ul[0].scrollHeight;
            ul.css('height', target + 'px');
            onTransitionEnd(ul, function () {
                ul.removeClass('collapsing').addClass('collapse show');
                ul.css('height', '');
                fitPopup(owningPopup(ul));
            });
            if (options.exclusive) {
                setTimeout(function () { closeOthers(li); }, 0);
            }
        }

        function closeOthers(mine) {
            // 排除自身及其上级，避免开合祖先节点
            let excludes = mine.parents('li').addBack();
            root.find('li.open').each(function () {
                if (excludes.is(this)) return;
                close($(this));
            });
        }

        // 初始开合：li 下级有 ul 的即为目录，可以 open/close；
        // 根据 openLevel 为目录节点补上 open/close 样式，已有样式的节点（如服务端指定）保持不变
        (function () {
            root.find('li').each(function () {
                let $li = $(this);
                // 判断标准：下级有 ul 的即为目录
                if ($li.children('ul').length === 0) return;
                if ($li.hasClass('open') || $li.hasClass('close')) return;
                // 节点层级：根下的首层 li 为第 1 层
                let level = $li.parentsUntil(root, 'li').length + 1;
                if (level <= options.openLevel) {
                    $li.addClass('open');
                } else {
                    $li.addClass('close');
                }
            });
            // 为目录节点的子 ul 补上 collapse 基础样式
            root.find('li > ul').addClass('collapse');
            root.find('li.open > ul').addClass('show');

            // 确保a.active的li节点也为.active，且所有上级ul都为.open
            let activeA = root.find('a.active');
            if (activeA.length > 0) {
                activeA.closest('li').addClass('active');
                activeA.parentsUntil(root, 'ul').addClass('show').closest('li').addClass('open');
            }

        })();

        // 初始化后按视口适配已打开的浮层，并监听尺寸/滚动变化
        bindViewport();
        setTimeout(refitOpenPopups, 0);

        // 事件委托
        root.on('click', 'li > a', function (event) {
            event.preventDefault();

            let li = $(this).closest('li');

            root.find('li').removeClass('active');
            li.addClass('active');

            if (li.hasClass('open')) {
                close(li);
            } else if (li.hasClass('close')) {
                open(li);
            }
        });

        return root;
    };
})(jQuery);
