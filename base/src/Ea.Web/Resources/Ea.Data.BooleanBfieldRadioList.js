/**
布尔字段单选框编辑
@class $.BooleanBfieldRadioList
*/
(function ($) {

    $.fn.BooleanBfieldRadioList = function (options) {

        const settings = $.extend({
            //
        }, options);

        return this.each(function () {

            let island = Ea.Island,
                $this = $(this),
                dataEntitySn = parseInt($this.attr('data-entity'), 10),
                dataId = $this.attr('data-id'),
                bfield = $this.attr('data-bfield'),
                field = $this.attr('data-field'),
                radioName = $this.attr('name'),
                radios = $('input[type="radio"]').filter(function () {
                    return this.name === radioName;
                });

            // 数据变化后处理
            function listenCallback(edata) {
                let value = edata.get(field);
                radios.prop('checked', false);
                radios.filter(function () {
                    return String($(this).val()) === String(value);
                }).prop('checked', true);
            }

            // 动态可编辑值变化
            function dynamicEditingCallback(editable) {
                radios.prop('disabled', !editable);
            }

            // 绑定观察者，观察控件的值变化并应用到数据岛
            if (dataId) {
                radios.on('change', function () {
                    island.updateEdataByClient(dataEntitySn, dataId, field, $(this).val() === 'true');
                });
                island.listen(dataEntitySn, dataId, field, listenCallback);
                island.listenDynamicEditing(dataEntitySn, dataId, bfield, dynamicEditingCallback);
            }
        });
    };

})(jQuery);
