(function (jQuery) {
    /**
     * 树形表，支持切换
     * @param {any} options
     */
    jQuery.fn.tableTree = function (options) {

        var settings = $.extend({
            //
        }, options);

        var table = this, tbody = table.find('tbody'), pidMap = {}, tidMap = {};
        tbody.find('tr').each(function (i, el) {
            var tr = jQuery(el), tid = tr.attr('tid'), pid = tr.attr('pid');
            tidMap[tid] = tr;
            var children = pidMap[pid];
            if (!children) {
                pidMap[pid] = (children = []);
            }
            children.push(tr);
        });

        // 开启或关闭
        tbody.find('.branch .indent .toggler').on('click', function (e) {
            e.stopPropagation();
            var tr = jQuery(this).parents('tr.branch');
            if (tr.hasClass('open')) {
                // 关闭
                tr.removeClass('open');
                tr.addClass('close');
                // 隐藏所有子级
                collapseChildren(tr.attr('tid'));
            } else {
                // 开启
                tr.removeClass('close');
                tr.addClass('open');
                // 显示所有子级
                showChildren(tr.attr('tid'));
            }
        });

        // 显示指定id的所有子级，递归显示所有父级为开启状态的
        function showChildren(pid) {
            var children = pidMap[pid];
            if (!children) return;

            $.each(children, function (i, child) {
                child.addClass('show').removeClass('collapse');
                if (child.hasClass('open')) {
                    showChildren(child.attr('tid'));
                }
            });
        }

        // 隐藏指定id的所有子级，递归隐藏全部
        function collapseChildren(pid) {
            var children = pidMap[pid];
            if (!children) return;

            $.each(children, function (i, child) {
                child.addClass('collapse').removeClass('show');
                collapseChildren(child.attr('tid'));
            });
        }

        return {
            /**
             * 开启小于等于指定层次的所有节点
             * @param {any} level
             */
            openAll: function (level) {

            },

            /**
             * 关闭大于指定层次的所有节点
             * @param {any} level
             */
            closeAll: function (level) {

            }
        };
    };
})(jQuery);
