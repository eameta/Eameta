/**
 * 表格筛选器，客户端根据关键字筛选隐藏掉不符合的列
 */
(function ($) {
    $.fn.tableFilter = function (options) {
        let input = this;
        let table = null, rows = null;
        let span = input.next('span');
        let previousBtn = span.next('button');
        let nextBtn = previousBtn.next('button');
        let matchedRows = [];
        let currentIndex = 0;

        // 前一个
        previousBtn.click(function () {
            currentIndex--;
            if (currentIndex < 0) {
                currentIndex = matchedRows.length - 1;
            }
            scrollTo(currentIndex);
        });

        // 后一个
        nextBtn.click(function () {
            currentIndex++;
            if (currentIndex > matchedRows.length) {
                currentIndex = 0;
            }
            scrollTo(currentIndex);
        });

        // 切换到目标位置
        function scrollTo(targetIndex) {
            if (targetIndex >= 0 && targetIndex < matchedRows.length) {
                currentIndex = targetIndex;
                span.text(`${currentIndex+1}/${matchedRows.length}`);
                matchedRows[targetIndex].scrollIntoView({ behavior: 'smooth', block: 'nearest' });
            }
        }

        // 确保已初始化
        function ensureInitialized() {
            if (table != null && table.length === 0) {
                return false;
            }

            if (options && options.table) {
                table = $('#' + options.table);
            } else {
                table = $('table');
            }

            rows = table.find('tbody>tr');
            return table.length > 0;
        }

        function filter() {
            if (!ensureInitialized()) {
                return;
            }

            const keyword = input.val().toLowerCase();
            matchedRows = [];
            for (let i = 0; i < rows.length; i++) {
                const cells = rows[i].getElementsByTagName('td');
                let shouldShow = false;
                for (let j = 0; j < cells.length; j++) {
                    const cellText = cells[j].textContent || cells[j].innerText;
                    if (cellText.toLowerCase().indexOf(keyword) > -1) {
                        shouldShow = true;
                        break;
                    }
                }

                const row = rows[i];
                if (shouldShow) {
                    $(row).removeClass('subtle');
                    if (keyword) matchedRows.push(row);
                } else {
                    $(row).addClass('subtle');
                }
            }

            Ea.Pages.form(input.attr('name'), keyword);
            // 触发表大小变化事件
            // table.trigger('eatableresize');
            //debugger;

            // 显示筛选结果
            if (matchedRows.length > 0) {
                // 有匹配结果
                span.show();
                previousBtn.show();
                nextBtn.show();
                scrollTo(0);

            } else {
                // 没有匹配结果
                span.hide();
                previousBtn.hide();
                nextBtn.hide();
            }
        }

        // 初始化
        if (input.val()) {
            $(filter);
        }

        input.on('input', $.debounce(300, filter));
        return input;
    };
})(jQuery);
