/**
可排序的Ul控件
@class $.eaOneDimCellPanel
*/
(function ($) {

    $.fn.eaOneDimCellPanel = function () {

        return this.each(function () {

            var panel = $(this);

            panel.find('.cell-title').each(function (i) {
                var el = this, cell = $(el);
                if (el.clientWidth < el.scrollWidth) {
                    cell.attr('title', cell.text());
                }
            });

        });
    };

})(jQuery);
