/**
 * 列表控件，处理激活
 */
(function ($) {
    $.fn.listActive = function () {
        var list = this;
        var previous = list.children('li.active');
        var ownerId = list.attr('id');
        //debugger;
        var activeIndex = Ea.Pages.getHistoryRunStat(ownerId, 'active');
        list.children('li').not('.ea-active-ignore')
            .each(function (i, el) {
                // 恢复当前高亮
                $(el).data('active', i);
                if (i === activeIndex) {
                    $(previous = el).addClass('active');
                    Ea.Pages.setRunStat(ownerId, 'active', i);
                }
            })
            .click(function () {
                // 单击高亮
                if (previous) $(previous).removeClass('active');
                $(previous = this).addClass('active');
                Ea.Pages.setRunStat(ownerId, 'active', $(this).data('active'));
            });

        return list;
    };
})(jQuery);
