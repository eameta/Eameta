/**
字典字段下拉选择
@class $.IntCiteBfieldSelect
*/
(function ($) {

    $.fn.IntCiteBfieldSelect = function (options) {

        var settings = $.extend({
            //
        }, options);

        return this.each(function () {

            var island = Ea.Island,
                $this = $(this),
                dataEntitySn = parseInt($this.attr('data-entity'), 10),
                bfield = $this.attr('data-bfield'),
                dataId = $this.attr('data-id'),
                field = $this.attr('data-field'),
                getOptionsUrl = $this.attr('data-get-options');
            if (getOptionsUrl && $this.attr('data-dependent-fields')) {
                var dependentFields = JSON.parse($this.attr('data-dependent-fields'));
            }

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
                    //createIdInput();
                    $this.prop("disabled", true);
                }
            }

            // 刷新下拉选项
            function refreshOptions() {
                Ea.api({
                    url: getOptionsUrl,
                    apiSuccess: function (data) {
                        var value = $this.val();
                        $this.empty();
                        $this.selectpicker('destroy');
                        $.each(data.Items, function () {
                            Ea.Select.add($this, this.Token, this.IntId);
                        });
                        $this.val(value);
                        $this.selectpicker();
                    }
                });
            }

            // 绑定观察者，观察控件的值变化并应用到数据岛
            if (dataId) {
                island.observe($this, dataEntitySn, dataId, field);
                island.listen(dataEntitySn, dataId, field, listenCallback);
                island.listenDynamicEditing(dataEntitySn, dataId, bfield, dynamicEditingCallback);
                // 侦听交互计算依赖字段，重新加载数据
                if (dependentFields) {
                    island.listen(dataEntitySn, dataId, dependentFields, refreshOptions);
                }
            }
        });
    };

})(jQuery);
