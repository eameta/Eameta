/**
 * 区域列表项筛选器，客户端根据关键字筛选隐藏掉无任何符合的列表项的区域
 */
(function ($) {
    $.fn.fieldsetListFilter = function () {
        let input = this;
        let fieldset = null, lists = null;

        // 确保已初始化
        function ensureInitialized() {
            if (fieldset != null && fieldset.length === 0) {
                return false;
            }

            fieldset = $('fieldset');
            lists = fieldset.find('ul');
            return fieldset.length > 0;
        }

        function filter() {
            if (!ensureInitialized()) {
                return;
            }

            const keyword = input.val().toLowerCase();
            for (let i = 0; i < lists.length; i++) {
                const list = $(lists[i]);
                const items = list.find('li');
                let matchedCount = 0;
                for (let j = 0; j < items.length; j++) {
                    const item = $(items[j]);
                    const itemText = item.text();
                    if (itemText.toLowerCase().indexOf(keyword) > -1) {
                        matchedCount++;
                        item.show();
                    } else {
                        item.hide();
                    }
                }
                if (matchedCount > 0) {
                    $(list).closest('fieldset').show();
                } else {
                    $(list).closest('fieldset').hide();
                }
            }

            Ea.Pages.form(input.attr('name'), keyword);
        }

        // 初始化
        if (input.val()) {
            $(filter);
        }

        input.on('input', $.debounce(300, filter));
        return input;
    };
})(jQuery);
