/**
 * 表格冻结 
 */
(function ($) {
    $.fn.tableFrozen = function (options) {
        var table = this;
        if (!options) {
            options = {};
            options.leftColCount = Number.parseInt(table.attr('ea-frozen-left')||'0', 10);
            options.rightColCount = Number.parseInt(table.attr('ea-frozen-right') || '0', 10);
        }
        var container = table.parent('.table-responsive');
        var hasContainer = false;
        if (container && container.length > 0) hasContainer = true;
        var leftColCount = options.leftColCount,
            rightColCount = options.rightColCount;
        if ($.isMobile) {
            // 手机显示面积小，不适合冻结任何列
            leftColCount = 0;
            rightColCount = 0;
            // 不在容器内冻结
            hasContainer = false;
        }

        var thead = table.children('thead');
        // container.prop('scrollHeight') - table.height() 是table底边距
        var containerScrollHeight = container.prop('scrollHeight') - (container.prop('scrollHeight') - table.height());
        // container.prop('scrollWidth') - table.width() 是table右边距
        var containerScrollWidth = container.prop('scrollWidth') - (container.prop('scrollWidth') - table.width());
        var tfoot = table.children('tfoot');
        // var tbody = table.children('tbody');
        //debugger;

        var leftColCells = [];
        var rightColCells = [];
        if (leftColCount > 0 || rightColCount > 0) {
            table.children('thead,tbody,tfoot').children('tr').each(function () {
                var cells = $(this).children('td,th');
                cells.each(function (index, cell) {
                    if (index < leftColCount) leftColCells.push(cell);
                    if (index >= cells.length - rightColCount) rightColCells.push(cell);
                });
            })
        }

        var lastOffset = {};
        function scrollHandler(force) {
            let offset = hasContainer
                ? { left: container.scrollLeft(), top: container.scrollTop() }
                : { left: $(document).scrollLeft(), top: $(document).scrollTop() };
            // 起点，有容器时为0，无容器时为表格的起始坐标
            let start = hasContainer
                ? { left: 0, top: 0 }
                : table.position();

            if (offset.top !== lastOffset.top)
                if (offset.top > start.top) {
                    head_frozen(thead, offset.top - start.top);
                    if (hasContainer) foot_frozen(tfoot, offset.top, container, containerScrollHeight);
                } else {
                    head_frozen(thead, 0);
                    if (hasContainer) foot_frozen(tfoot, 0, container, containerScrollHeight);
                }

            if ((leftColCount > 0 || rightColCount > 0) && (offset.left !== lastOffset.left || force))
                //console.log('left');
                if (offset.left > start.left) {
                    if (leftColCount > 0) leftCols_frozen(leftColCells, offset.left - start.left);
                    if (rightColCount > 0) rightCols_frozen(rightColCells, offset.left, container, containerScrollWidth);
                } else {
                    if (leftColCount > 0) leftCols_frozen(leftColCells, 0);
                    if (rightColCount > 0) rightCols_frozen(rightColCells, 0, container, containerScrollWidth);
                }

            lastOffset = offset;
        }

        // 滚动
        (hasContainer ? container : $(window)).on('scroll', scrollHandler);
        // 调整页面大小
        $(window).on('resize', function () { scrollHandler(true); });

        // 表脚和右冻结需要先调用一次
        function init() {
            if (tfoot.length > 0 || rightColCount > 0) {
                $(function () {
                    if (tfoot.length > 0) foot_frozen(tfoot, 0, container, containerScrollHeight);
                    if (rightColCount > 0) rightCols_frozen(rightColCells, 0, container, containerScrollWidth);
                });
            }
        }
        init();

        // 表大小变化事件
        table.on('eatableresize', function () {
            containerScrollHeight = container.prop('scrollHeight') - (container.prop('scrollHeight') - table.height());
            containerScrollWidth = container.prop('scrollWidth') - (container.prop('scrollWidth') - table.width());
            init();
        });

        return table;
    };

    // 表头冻结
    function head_frozen(thead, translateTop) {
        //console.log('translateTop = ' + translateTop);
        if (translateTop > 0) {
            var translateCss = 'translate(0,' + translateTop + 'px)';
            thead.css({
                'transform': translateCss,
                '-webkit-transform': translateCss
            });
            thead.addClass('frozing');
        } else {
            thead.css({
                'transform': 'none',
                '-webkit-transform': 'none'
            });
            thead.removeClass('frozing');
        }
    }

    // 表脚冻结
    function foot_frozen(tfoot, translateTop, container, containerScrollHeight) {
        //console.log('scrollHeight = ' + containerScrollHeight + ',height = ' + container.height());
        
        var translateX = (container.height() - containerScrollHeight) + translateTop;
        if (translateX > 0) translateX = 0;
        var translateCss = 'translate(0,' + translateX + 'px)';
        tfoot.css({
            'transform': translateCss,
            '-webkit-transform': translateCss
        });
        if (translateX === 0) tfoot.removeClass('frozing');
        else tfoot.addClass('frozing');
    }

    // 冻结左列
    function leftCols_frozen(cells, translateLeft) {
        if (translateLeft > 0) {
            var translateCss = 'translate(' + translateLeft + 'px,0)';
            var styles = {
                'transform': translateCss,
                '-webkit-transform': translateCss
            };
            $.each(cells, function () {
                $(this).css(styles).addClass('frozing');
            });
        } else {
            $.each(cells,function () {
                $(this).css({
                    'transform': 'none',
                    '-webkit-transform': 'none'
                }).removeClass('frozing');
            });
        }
    }

    /**
     * 冻结右列
     * @param {any} cells
     * @param {any} translateLeft
     * @param {any} container
     * @param {any} containerScrollWidth
     */
    function rightCols_frozen(cells, translateLeft, container, containerScrollWidth) {
        let translateY;
        if (container.length > 0) {
            translateY = (container.width() - containerScrollWidth) + translateLeft;
        } else {
            translateY = $(window).width() - $(document).width() + translateLeft;
        }
        let translateCss = 'translate(' + translateY + 'px,0)';
        let styles = {
            'transform': translateCss,
            '-webkit-transform': translateCss
        };
        if (translateY < 0) {
            $.each(cells, function () {
                $(this).css(styles).addClass('frozing');
            });
        } else {
            $.each(cells, function () {
                $(this).css({
                    'transform': 'none',
                    '-webkit-transform': 'none'
                }).removeClass('frozing');
            });
        }
    }

})(jQuery);