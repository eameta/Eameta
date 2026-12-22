/**
日期时间字段滚动编辑
@class $.DateTimeBfieldRollInput
*/
(function ($) {

    $.fn.DateTimeBfieldRollInput = function (options) {

        const settings = $.extend({
            //
        }, options);

        return this.each(function () {

            let island = Ea.Island,
                $this = $(this),
                dataKeyObject = $this.attr('data-id') ? $this : $this.parent('[data-id]'),
                dataEntitySn = parseInt(dataKeyObject.attr('data-entity'), 10),
                dataId = dataKeyObject.attr('data-id'),
                bfield = $this.attr('data-bfield'),
                field = $this.attr('data-field');

            // 数据变化后处理
            function listenCallback(edata) {
                $this.val(edata.get(field));
            }

            // 动态可编辑值变化
            function dynamicEditingCallback(editable) {
                $this.prop('disabled', !editable);
            }

            // 只绑定数据岛联动，控件本身由 Rolldate 初始化
            if (dataId) {
                island.observe($this, dataEntitySn, dataId, field);
                island.listen(dataEntitySn, dataId, field, listenCallback);
                island.listenDynamicEditing(dataEntitySn, dataId, bfield, dynamicEditingCallback);
            }
        });
    };

})(jQuery);
