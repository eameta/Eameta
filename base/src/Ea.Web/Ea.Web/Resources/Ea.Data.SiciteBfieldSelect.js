/**
引用表字段下拉选择
@class $.SiciteBfieldSelect
*/
(function ($) {

    $.fn.SiciteBfieldSelect = function (options) {

        var settings = $.extend({
            //
        }, options);


        return this.each(function () {

            let island = Ea.Island,
                $this = $(this),
                dataEntitySn = parseInt($this.attr('data-entity'), 10),
                bfield = $this.attr('data-bfield'),
                dataId = $this.attr('data-id'),
                field = $this.attr('data-field'),
                targetOperation = $this.attr('data-target-operation'),
                getUrl = $this.attr('data-url'),
                dependentFields = null;
            if ($this.attr('data-dependent-fields')) {
                dependentFields = JSON.parse($this.attr('data-dependent-fields'));
            }

            // 数据变化后处理
            function listenCallback(edata) {
                //debugger;
                $this.val(edata.get(field));
            }

            // 动态可编辑值变化
            //var idInput = null;
            function dynamicEditingCallback(editable) {
                if (editable) {
                    // 可编辑
                    /*
                    if (idInput) {
                        idInput.remove();
                        idInput = null;
                    }*/
                    $this.prop("disabled", false);
                } else {
                    // 不可编辑
                    //createIdInput();
                    $this.prop("disabled", true);
                }
            }

            // 创建Id输入框，取代被disabled的select来响应POST
            /*
            function createIdInput() {
                idInput = $('<input type="hidden" />')
                    .attr({
                        'name': $this.attr('name'),
                        'value': $this.val()
                    })
                    .insertAfter($this.parent()).end();
            }*/

            /*
            if ($this.prop("disabled")) {
                createIdInput();
            }*/

            // 刷新下拉选项
            function refreshOptions() {
                Ea.api({
                    url: getUrl,
                    apiSuccess: function (data) {
                        var value = $this.val();
                        $this.empty();
                        $this.selectpicker('destroy');
                        $.each(data.Items, function () {
                            Ea.Select.add($this, this.Token, this.Id);
                        });
                        $this.val(value);
                        $this.selectpicker();
                    }
                });
            }

            // 绑定观察者，观察控件的值变化并应用到数据岛
            if (dataId) {
                //debugger;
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
