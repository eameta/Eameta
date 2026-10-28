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

        // 收起：参照 Bootstrap hide()
        function close(li) {
            let ul = li.children('ul');
            if (!ul.length || ul.hasClass('collapsing') || li.hasClass('close')) return;
            li.removeClass('open').addClass('close');
            // 无 collapse 类时直接隐藏（兜底）
            if (!ul.hasClass('collapse')) {
                ul.hide();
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
