/**
 * 表格个性化设置入口
 * 表头第一个单元格左上角为热区，点击打开表格个性化设置对话框
 */
(function ($) {
    var RANGE = 8;

    $.fn.tableIndividuality = function () {
        var table = this;
        var url = table.attr('ea-individuality');
        if (!url) return table;

        var firstCell = table.children('thead').children('tr').first().children('td').first();
        if (!firstCell.length) return table;

        var cell = firstCell.get(0);
        var originalTitle = cell.title || '';

        function isInRange(e) {
            var rect = cell.getBoundingClientRect();
            return e.clientX - rect.left < RANGE && e.clientY - rect.top < RANGE;
        }

        function clearHover() {
            cell.title = originalTitle;
            table.removeClass('ea-individuality-hover');
        }

        firstCell.on('mousemove.tableIndividuality', function (e) {
            if (isInRange(e)) {
                cell.title = '点击进入表格个性化设置';
                table.addClass('ea-individuality-hover');
            } else {
                clearHover();
            }
        });

        firstCell.on('mouseleave.tableIndividuality', clearHover);

        firstCell.on('click.tableIndividuality', function (e) {
            if (!isInRange(e)) return;

            // 避免触发表头点击、排序等原有行为
            e.preventDefault();
            e.stopPropagation();
            clearHover();

            Ea.modal(url, 'Large', { title: '表格个性化设置', onReturn: 'RefreshOpener' });
        });

        return table;
    };
})(jQuery);
