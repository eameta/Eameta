/**
输入建议，用datalist来实现。
@class Suggest
@namespace Ea.Data
*/
Ea.Data.Suggest = function (input) {
    input = $(input);

    var datalistId = Ea.uniqueId();
    input.attr('list', datalistId);

    var datalist = $('<datalist/>', { id: datalistId });
    input.after(datalist);

    var previousVal = '';
    function getSuggests() {
        var val = input.val();
        if (val === '') {
            // 清空建议
            datalist.empty();
            return;
        }

        if (previousVal === val) {
            // 无变化，直接返回
            return;
        }

        // 获取建议
        Ea.api({
            url: input.attr('suggest-url') + '&' + $.param({ value: val }),
            apiSuccess: function (suggests) {
                datalist.empty();
                $.each(suggests, function (i, suggest) {
                    $('<option/>', { value: suggest }).appendTo(datalist);
                });
                // 再赋值一次，用于修正safari的bug
                input.attr('list', datalistId);
            }
        });
    }

    input.on('input', $.debounce(500, getSuggests));
};
