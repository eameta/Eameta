
/**
无序列表型树形控件
@class $.ulTreeView
*/
(function ($) {
    $.fn.ulTreeView = function (options) {
        options = options || {};
        var root = this,
            dirLists = root.find('li.dir');

        // 关闭全部
        function hideAll() {
            dirContainers.each(function () {
                $(this).hide();
            });
        }

        // 关闭除自己之外的其它项
        function closeOthers(mine) {
            var excludes = mine.parents('li.dir').addBack();
            //console.log(excludes);
            dirLists.each(function () {
                if (excludes.is($(this))) return;
                close($(this), false);
            });
        }

        // 关闭指定项
        function close(li, animate) {
            li.removeClass('active');
            var ul = li.children('ul');
            if (animate) ul.slideUp('fast');
            else ul.hide();
        }

        // 打开指定项
        function open(list) {
            list.addClass('active');
            list.children('ul').slideDown('fast');
            window.setTimeout(function () { closeOthers(list); }, 0);
        }

        // 侦听鼠标单击事件，采用事件上提的方式
        root.find('li.dir > a').click(function (event) {
            var li = $(event.target);
            if (event.target.tagName !== 'LI') li = $(li.parents('li.dir')[0]);

            var ul = li.children('ul');

            if (ul.is(':visible')) {
                // 隐藏自身
                close(li, true);
            } else {
                // 显示自身，关闭其它
                open(li);
            }
        });

        return root;
    };
})(jQuery);
