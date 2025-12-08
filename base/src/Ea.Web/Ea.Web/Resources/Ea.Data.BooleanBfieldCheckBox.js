/**
布尔字段CheckBox编辑
@class $.BooleanBfieldCheckBox
*/
(function ($) {

    $.fn.BooleanBfieldCheckBox = function (options) {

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
            hiddenInput = $('#' + control.attr('data-hidden')),
            callback = function (edata) {
                var checked = edata.get(field);
                control.get(0).checked = checked;
                hiddenInput.val(checked ? '1' : '0');
            },
            dynamicEditingCallback = function (editable) {
                if (editable) {
                    $this.prop("disabled", false);
                } else {
                    $this.prop("disabled", true);
                }
            },
            beforeUpdate = function (checked) { hiddenInput.val(checked ? '1' : '0'); };

        return this.each(function () {
            // 绑定观察者，观察控件的值变化并应用到数据岛
            island.observe(this, dataEntitySn, dataId, field, { beforeUpdate: beforeUpdate });
            island.listen(dataEntitySn, dataId, field, callback);
            island.listenDynamicEditing(dataEntitySn, dataId, bfield, dynamicEditingCallback);
        });
    };

})(jQuery);
