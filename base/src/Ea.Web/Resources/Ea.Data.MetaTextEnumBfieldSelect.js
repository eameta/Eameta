/**
文本元枚举字段下拉选择
@class $.MetaTextEnumBfieldSelect
*/
(function ($) {

    $.fn.MetaTextEnumBfieldSelect = function (options) {

        const settings = $.extend({
            //
        }, options);

        return this.each(function () {

            let island = Ea.Island,
                $this = $(this),
                dataEntitySn = parseInt($this.attr('data-entity'), 10),
                bfield = $this.attr('data-bfield'),
                dataId = $this.attr('data-id'),
                field = $this.attr('data-field');

            // 数据变化后处理
            function listenCallback(edata) {
                $this.val(edata.get(field));
            }

            // 动态可编辑值变化
            function dynamicEditingCallback(editable) {
                if (editable) {
                    // 可编辑
                    $this.prop("disabled", false);
                } else {
                    // 不可编辑
                    $this.prop("disabled", true);
                }
            }

            // 绑定观察者，观察控件的值变化并应用到数据岛
            if (dataId) {
                island.observe($this, dataEntitySn, dataId, field);
                island.listen(dataEntitySn, dataId, field, listenCallback);
                island.listenDynamicEditing(dataEntitySn, dataId, bfield, dynamicEditingCallback);
            }
        });
    };

})(jQuery);
