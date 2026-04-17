/**
 * 表格列调整，虽然是jQuery插件，但归类到Ea.UI下是因为依赖关系
 */
(function ($) {
    $.fn.tableAdjustment = function (options) {
        const RANGE = 5;
        let table = this;
        let url = table.attr('ea-widths-adjustment');
        // 不支持列宽调整
        if (!url) return table;

        let initialColWidths = {};
        const cols = table.find('thead>tr>td');
        cols.each(function () { enableAdjusting(this); });
        var currentColWidthsJson = JSON.stringify(initialColWidths);

        // 保存列宽设置
        var saveWidths = $.throttle(100, function () {
            let widths = {};
            cols.each(function () {
                let colDesignId = $(this).attr('ea-col-design-id');
                if (colDesignId) {
                    widths[colDesignId] = this.offsetWidth;
                }
            });

            let colWidthsJson = JSON.stringify(widths);
            if (colWidthsJson === currentColWidthsJson) {
                return;
            }

            currentColWidthsJson = colWidthsJson;
            Ea.api({
                url: url,
                type: 'POST',
                data: colWidthsJson
            });
        });

        return table;

        // 使格子支持宽度调节
        function enableAdjusting(td) {
            let el = $(td);
            // 修正0宽度
            if (td.offsetWidth === 0) {
                if (el.attr('ea-width')) el.css({ width: el.attr('ea-width') + 'px' });
                else el.css({ width: '10px' });
            }
            initialColWidths[el.attr('ea-col-design-id')] = td.offsetWidth;
            var offsetWidth, initX, dragable = false;
            var relativeContainer = (document.documentElement || document.body.parentNode || document.body);

            td.addEventListener("mousedown", function (e) {
                offsetWidth = td.offsetWidth;
                initX = e.clientX;
                //console.debug([td.getBoundingClientRect().right - e.clientX, RANGE + relativeContainer.scrollLeft]);
                if (td.getBoundingClientRect().right - e.clientX < RANGE + relativeContainer.scrollLeft) {
                    dragable = true;
                    //console.debug('dragable = true');
                    el.css('user-select', 'none');
                } else {
                    el.css('user-select', 'auto');
                };
            }, false);

            document.addEventListener("mousedown", function (e) { dragable = false; }, true);

            td.addEventListener("mousemove", function (e) {
                if (td.getBoundingClientRect().right - e.clientX < RANGE + relativeContainer.scrollLeft) {
                    //console.debug({ "td.getBoundingClientRect().right": td.getBoundingClientRect().right, "e.clientX": e.clientX, "relativeContainer.scrollLeft": relativeContainer.scrollLeft });
                    el.css('cursor', 'col-resize');
                } else {
                    el.css('cursor','default');
                }
            }, true);

            document.addEventListener("mousemove", function (e) {
                if (dragable === true) {
                    var nowX = e.clientX,
                        disX = nowX - initX,
                        widthPx = (offsetWidth + disX) + 'px';
                    el.css({ width: widthPx, 'min-width': widthPx });
                }
            });

            // 拖动结束
            document.addEventListener("mouseup", function (e) {
                if (dragable) {
                    dragable = false;
                    // 触发保存宽度设置
                    saveWidths();
                }
            }, false);
        }
    }
})(jQuery);