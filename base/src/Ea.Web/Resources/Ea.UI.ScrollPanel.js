/**
自动滚动面板，用于大屏展示，支持table、ul和ol
@class $.eaScrollPanel
*/
(function ($) {

    $.fn.eaScrollPanel = function () {

        return this.each(function () {

            let container = $(this),
                interval = Number.parseInt(container.attr('ea-interval'));

            const clientHeight = this.getBoundingClientRect().height;
            const scrollHeight = this.scrollHeight;
            // +1避免误差
            if (scrollHeight <= (clientHeight + 1)) return;
            let scroller = null;

            const table = container.find('table');
            if (table.length > 0) {
                // 表格方式
                table.css({ position: 'absolute', transform: "translateZ(0)", "will-change": "top" });
                const tbody = table.find('tbody');
                // 复制内容，让滚动更连续
                tbody.append(tbody.html());
                const trs = tbody.find('tr');
                scroller = new Scroller(table, function (index) {
                    return trs.get(index).getBoundingClientRect().height;
                });
            } else {
                // 列表方式
                const list = container.find('ol,ul');
                if (list.length > 0) {
                    list.css({ position: 'absolute', transform: "translateZ(0)", "will-change": "top" });
                    // 复制内容，让滚动更连续
                    list.append(list.html());
                    const lis = list.children('li');
                    scroller = new Scroller(list, function (index) {
                        return lis.get(index).getBoundingClientRect().height;
                    });
                }
            }

            if (scroller) {
                scroller.start(); // 启动滚动

                // 鼠标进入暂停，离开恢复
                container.on('mouseenter', function () {
                    scroller.pause();
                }).on('mouseleave', function () {
                    scroller.resume();
                });
            } else {
                console.debug("滚动面板内没有表格或列表！");
            }

            /**
             * 滚动器
             * @param {any} target
             * @param {any} stepHandler
             */
            function Scroller(target, stepHandler) {
                let index = 0, top = 0;
                let timeoutId = null;
                let isPaused = false;

                // 滚动一次
                function one() {
                    const height = stepHandler(index);

                    if (index === 0) {
                        // 先重置位置（无过渡）
                        target.css({ top: '0', transition: 'none' });
                        // 下一帧再启用过渡并开始滚动
                        requestAnimationFrame(() => {
                            requestAnimationFrame(() => {
                                target.css({ transition: 'top 0.5s ease' });
                                top = height;
                                //console.debug({time: new Date(), top: top});
                                target.css({ top: `-${top}px` });
                                index = 1;
                                timeoutId = setTimeout(one, interval);
                            });
                        });
                        return;
                    }

                    // 非首次滚动：正常处理
                    top += height;
                    //console.debug({ time: new Date(), top: top });
                    target.css({ top: `-${top}px` });
                    index++;

                    if (top >= scrollHeight) {
                        //console.debug(`${index}: ${top} >= ${scrollHeight}`);
                        // 滚到底部，重置
                        index = 0;
                        top = 0;
                        // 无过渡跳回顶部（为下一轮做准备）
                        target.css({ top: '0', transition: 'none' });
                    }

                    timeoutId = setTimeout(one, interval);
                }

                // 启动
                this.start = function () {
                    timeoutId = setTimeout(one, interval);
                };

                // 暂停滚动
                this.pause = function () {
                    isPaused = true;
                    if (timeoutId) {
                        clearTimeout(timeoutId);
                        timeoutId = null;
                    }
                };

                // 恢复滚动
                this.resume = function () {
                    if (!isPaused) return;
                    isPaused = false;
                    if (!timeoutId) {
                        timeoutId = setTimeout(one, interval);
                    }
                };
            }

        });
    };

})(jQuery);
