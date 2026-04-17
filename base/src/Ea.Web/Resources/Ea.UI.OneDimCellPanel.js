/**
一维单元格面板
@class $.eaOneDimCellPanel
*/
(function ($) {

    $.fn.eaOneDimCellPanel = function () {

        return this.each(function () {

            var panel = $(this);

            // 标题显示不全时，增加title显示
            panel.find('.cell-title').each(function (i) {
                var el = this, cell = $(el);
                if (el.clientWidth < el.scrollWidth) {
                    cell.attr('title', cell.text());
                }
            });

        });
    };

})(jQuery);
