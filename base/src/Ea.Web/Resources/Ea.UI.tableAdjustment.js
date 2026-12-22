/**
 * 表格列调整，虽然是jQuery插件，但归类到Ea.UI下是因为依赖关系
 */
(function ($) {
    $.fn.tableAdjustment = function (options) {
        const RANGE = 5;
        // 行号、单选、多选列由表格自动生成，宽度由样式固定，不参与列宽调整
        const IGNORED_CLASSES = ['row-counter', 'row-radio', 'row-checkbox'];
        let table = this;
        let url = table.attr('ea-widths-adjustment');
        // 不支持列宽调整
        if (!url) return table;

        // 可调整列：必须有列设计标识，且排除行号/单选/多选等固定窄列
        const cols = table.find('thead>tr>td').filter(function () {
            if (!this.getAttribute('ea-col-design-id')) return false;
            return !IGNORED_CLASSES.some(function (className) {
                return this.classList.contains(className);
            }, this);
        });

        // 按列设计标识归并：多行表头时同一列会对应多个 td
        const designIds = [];
        const columnTds = {};
        cols.each(function () {
            const designId = this.getAttribute('ea-col-design-id');
            if (!columnTds[designId]) {
                columnTds[designId] = [];
                designIds.push(designId);
            }
            columnTds[designId].push(this);
        });

        // 服务端只对宽度大于 0 的列输出内联宽度，因此没有内联宽度的列即自动宽度列
        const fixedDesignIds = {};
        designIds.forEach(function (designId) {
            fixedDesignIds[designId] = columnTds[designId].some(function (td) { return !!td.style.width; });
        });

        // 记录自动宽度列（多个时取最后一个）
        let autoDesignId = null;
        for (let i = designIds.length - 1; i >= 0; i--) {
            if (!fixedDesignIds[designIds[i]]) {
                autoDesignId = designIds[i];
                break;
            }
        }

        // 本次拖动中宽度真正发生变化的列
        const dirtyDesignIds = {};
        let lastSavedJson = '{}';

        cols.each(function () { enableAdjusting(this); });

        // 保存列宽设置：只提交被拖动过的列，并始终保留一列自动宽度
        var saveWidths = $.throttle(100, function () {
            const dirtyIds = designIds.filter(function (designId) { return dirtyDesignIds[designId]; });
            if (!dirtyIds.length) {
                return;
            }

            // 确定自动宽度列：优先沿用原自动列；原自动列被拖动或不存在时，选未被拖动的最后一列
            let autoId = autoDesignId;
            if (!autoId || designIds.indexOf(autoId) < 0 || dirtyDesignIds[autoId]) {
                const candidates = designIds.filter(function (designId) { return !dirtyDesignIds[designId]; });
                const pool = candidates.length ? candidates : designIds;
                autoId = pool.length ? pool[pool.length - 1] : null;
            }

            const widths = {};
            dirtyIds.forEach(function (designId) {
                // 自动列不设宽度，由表格自动分配剩余空间
                if (designId !== autoId) {
                    widths[designId] = currentWidth(designId);
                }
            });

            // 自动列历史上有固定宽度时，显式提交 0 清除，避免所有列都被设置宽度
            if (autoId && fixedDesignIds[autoId]) {
                widths[autoId] = 0;
            }

            autoDesignId = autoId;
            dirtyIds.forEach(function (designId) { delete dirtyDesignIds[designId]; });
            dirtyIds.forEach(function (designId) { fixedDesignIds[designId] = designId !== autoId; });
            if (autoId) {
                fixedDesignIds[autoId] = false;
            }

            let widthsJson = JSON.stringify(widths);
            if (widthsJson === lastSavedJson) {
                return;
            }

            lastSavedJson = widthsJson;
            Ea.api({
                url: url,
                type: 'POST',
                data: widthsJson
            });
        });

        return table;

        // 获取列当前宽度（多行表头时同一列的 td 宽度一致，取首个有宽度的）
        function currentWidth(designId) {
            const tds = columnTds[designId] || [];
            for (let i = 0; i < tds.length; i++) {
                if (tds[i].offsetWidth) {
                    return tds[i].offsetWidth;
                }
            }
            return tds.length ? tds[0].offsetWidth : 0;
        }

        // 使格子支持宽度调节
        function enableAdjusting(td) {
            const designId = td.getAttribute('ea-col-design-id');
            // 多行表头时同一列的多个 td 一起调整宽度
            const cells = $(columnTds[designId]);
            // 修正0宽度
            if (td.offsetWidth === 0) {
                if (cells.attr('ea-width')) cells.css({ width: cells.attr('ea-width') + 'px' });
                else cells.css({ width: '10px' });
            }
            var offsetWidth, initX, dragable = false;
            var relativeContainer = (document.documentElement || document.body.parentNode || document.body);

            td.addEventListener("mousedown", function (e) {
                offsetWidth = td.offsetWidth;
                initX = e.clientX;
                //console.debug([td.getBoundingClientRect().right - e.clientX, RANGE + relativeContainer.scrollLeft]);
                if (td.getBoundingClientRect().right - e.clientX < RANGE + relativeContainer.scrollLeft) {
                    dragable = true;
                    //console.debug('dragable = true');
                    cells.css('user-select', 'none');
                } else {
                    cells.css('user-select', 'auto');
                };
            }, false);

            document.addEventListener("mousedown", function (e) { dragable = false; }, true);

            td.addEventListener("mousemove", function (e) {
                if (td.getBoundingClientRect().right - e.clientX < RANGE + relativeContainer.scrollLeft) {
                    //console.debug({ "td.getBoundingClientRect().right": td.getBoundingClientRect().right, "e.clientX": e.clientX, "relativeContainer.scrollLeft": relativeContainer.scrollLeft });
                    cells.css('cursor', 'col-resize');
                } else {
                    cells.css('cursor','default');
                }
            }, true);

            document.addEventListener("mousemove", function (e) {
                if (dragable === true) {
                    var nowX = e.clientX,
                        disX = nowX - initX,
                        widthPx = (offsetWidth + disX) + 'px';
                    // 只有真正发生位移才算调整过该列
                    if (disX !== 0) {
                        dirtyDesignIds[designId] = true;
                    }
                    cells.css({ width: widthPx, 'min-width': widthPx });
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
