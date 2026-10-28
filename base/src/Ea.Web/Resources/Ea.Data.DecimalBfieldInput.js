/**
高精度字段编辑
@class $.DecimalBfieldInput
*/
(function ($) {

    $.fn.DecimalBfieldInput = function (options) {

        var settings = $.extend({
            //
        }, options);

        var island = Ea.Island,
            control = this,
            dataKeyObject = control.attr('data-id') ? control : control.parent('[data-id]'),
            dataEntitySn = parseInt(dataKeyObject.attr('data-entity'), 10),
            dataId = dataKeyObject.attr('data-id'),
            bfield = control.attr('data-bfield'),
            field = control.attr('data-field'),
            callback = function (edata) {
                control.val(edata.get(field));
            },
            dynamicEditingCallback = function (editable) {
                if (editable) {
                    control.prop("readonly", false);
                } else {
                    control.prop("readonly", true);
                }
            };

        return this.each(function () {
            // 绑定观察者，观察控件的值变化并应用到数据岛
            island.observe(this, dataEntitySn, dataId, field);
            island.listen(dataEntitySn, dataId, field, callback);
            island.listenDynamicEditing(dataEntitySn, dataId, bfield, dynamicEditingCallback);
        });
    };

})(jQuery);

