/**
枚举字段下拉选择
@class $.EnumBfieldSelect
*/
(function ($) {

    $.fn.EnumBfieldSelect = function (options) {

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
                multiple = $this.prop('multiple');

            // 当前控件的值：位枚举多选按选中项求和（与服务端 CollectControl 的 result += value 一致）
            function currentValue() {
                if (!multiple) {
                    return $this.val();
                }
                let value = 0;
                $.each($this.val() || [], function () {
                    value += parseInt(this, 10) || 0;
                });
                return value;
            }

            // 数据变化后处理
            function listenCallback(edata) {
                let value = edata.get(field);
                if (!multiple) {
                    $this.val(value);
                    return;
                }
                let intValue = parseInt(value, 10) || 0;
                $this.find('option').each(function () {
                    let optionValue = parseInt(this.value, 10) || 0;
                    // 0 值单独判断，避免把所有项都选中
                    let selected = optionValue === 0 ? intValue === 0 : (intValue & optionValue) === optionValue;
                    $(this).prop('selected', selected);
                });
            }

            // 动态可编辑值变化
            function dynamicEditingCallback(editable) {
                $this.prop('disabled', !editable);
            }

            // 绑定观察者，观察控件的值变化并应用到数据岛
            if (dataId) {
                $this.on('change', function () {
                    island.updateEdataByClient(dataEntitySn, dataId, field, currentValue());
                });
                island.listen(dataEntitySn, dataId, field, listenCallback);
                island.listenDynamicEditing(dataEntitySn, dataId, bfield, dynamicEditingCallback);
            }
        });
    };

})(jQuery);
