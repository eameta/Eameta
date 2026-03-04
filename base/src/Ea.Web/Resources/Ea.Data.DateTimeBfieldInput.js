/**
日期时间字段编辑
@class $.DateTimeBfieldInput
*/
(function ($) {

    $.fn.DateTimeBfieldInput = function (options) {

        let settings = $.extend({
            //
        }, options);

        let island = Ea.Island,
            $this = this,
            dataKeyObject = $this.attr('data-id') ? $this : $this.parent('[data-id]'),
            dataEntitySn = parseInt(dataKeyObject.attr('data-entity'), 10),
            dataId = dataKeyObject.attr('data-id'),
            bfield = $this.attr('data-bfield'),
            field = $this.attr('data-field'),
            isReadOnly = $this.attr('readonly') != null,
            formatString = options.je.format,
            callback = function (edata) {
                $this.val(new moment(edata.get(field)).format(formatString));
            },
            dynamicEditingCallback = function (dataId, editable) {
                if (editable) {
                    $this.prop("disabled", null);
                } else {
                    $this.prop("disabled", "on");
                }
            };

        // 编辑控件
        if (!isReadOnly) {
            let jeOptions = $.extend({
                donefun: function () {
                    // 触发
                    $this.change();
                }
            }, options.je);
            jeDate($this.get(0), jeOptions);
        }

        return this.each(function () {
            // 绑定观察者，观察控件的值变化并应用到数据岛
            island.observe(this, dataEntitySn, dataId, field);
            island.listen(dataEntitySn, dataId, field, callback);
            island.listenDynamicEditing(dataEntitySn, dataId, bfield, dynamicEditingCallback);
        });
    };

})(jQuery);