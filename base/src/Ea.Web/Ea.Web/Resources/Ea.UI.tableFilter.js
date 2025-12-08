/**
 * 表格筛选器，客户端根据关键字筛选隐藏掉不符合的列
 */
(function ($) {
    $.fn.tableFilter = function (options) {
        let input = this;
        let table = null, rows = null;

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
                if (shouldShow) {
                    rows[i].style.display = '';
                } else {
                    rows[i].style.display = 'none';
                }
            }

            Ea.Pages.form(input.attr('name'), keyword);
            // 触发表大小变化事件
            table.trigger('eatableresize');
        }

        // 初始化
        if (input.val()) {
            $(filter);
        }

        input.on('input', $.debounce(300, filter));
        return input;
    };
})(jQuery);
