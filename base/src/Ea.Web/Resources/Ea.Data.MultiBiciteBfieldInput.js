/**
多选引用多表字段编辑
@class $.MultiBiciteBfieldInput
*/
(function ($) {

    $.fn.MultiBiciteBfieldInput = function (options) {

        var settings = $.extend({
            //
        }, options);


        return this.each(function () {

            var island = Ea.Island,
                $this = $(this),
                //dataKeyObject = $this.attr('ea-data-id') ? $this : $this.parent('[ea-data-id]'),
                hostEntitySn = $this.attr('data-entity'),
                hostBfield = $this.attr('data-bfield'),
                childBiciteIdField = $this.attr('data-child-field'),
                childBiciteTargetField = $this.attr('data-child-field2'),
                hostDataId = $this.attr('data-id'),

                popupUrl = $this.attr('data-popup'),
                pickerHandlerName = Ea.uniqueId();

            let view = $this.find('div.form-control');
            // 呈现显示内容
            function renderView(json) {
                view.empty();
                //console.debug(json);
                //debugger;
                $.each(json, function (index) { renderViewItem(this, index); });
            }

            // 呈现一项
            function renderViewItem(json, index) {
                //console.debug(json);
                let badge = $('<span/>', { 'class': 'item'})
                    .appendTo(view);

                $('<span/>',
                    {
                        'class': 'text',
                        text: json[1]
                    }).appendTo(badge);

                $('<button/>',
                    {
                        type: 'button',
                        'class': 'btn-close'
                    })
                    .click(function () {
                        jsonValues.splice(index, 1);
                        valueInput.val(JSON.stringify(jsonValues));
                        badge.remove();
                    })
                    .appendTo(badge);
            }

            // 插入valueInput隐藏输入框
            let valueInput = $this.find('input[type=hidden]');
            let jsonValues = JSON.parse(valueInput.val());
            function getBiciteKey(jsonValue) {
                return jsonValue[childBiciteTargetField] + '.' + jsonValue[childBiciteIdField];
            }
            /**
             * 加入值，排除重复
             * @param {any} jsonValue
             */
            function addItem(jsonValue) {
                //debugger;
                const key = jsonValue[0];
                let existed = false;
                $.each(jsonValues, function () {
                    if (key === this[0]) {
                        existed = true;
                        return false;
                    }
                });
                if (!existed) {
                    jsonValues.push(jsonValue);
                    valueInput.val(JSON.stringify(jsonValues));
                }
            }
            /**
             * 去掉指定值
             * @param {any} jsonValue
             */
            function removeItem(jsonValue) {
                //debugger;
                let key = jsonValue[0];
                let index = -1;
                $.each(jsonValues, function (i) {
                    if (key === this[0]) {
                        index = i;
                        return false;
                    }
                });
                if (index >= 0) {
                    jsonValues.splice(index, 1);
                    valueInput.val(JSON.stringify(jsonValues));
                }
            }

            // 选择按钮
            let selectButton = $this.find('button')
                .append($('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32" width="10" height="10" fill="none" stroke="currentcolor" stroke-linecap="round" stroke-linejoin="round" stroke-width="2"><circle cx="7" cy="16" r="2"></circle><circle cx="16" cy="16" r="2"></circle><circle cx="25" cy="16" r="2"></circle></svg>'))
                .click(function () {
                    if (!popupUrl) return;
                    var params = { 'picker': pickerHandlerName };
                    if (hostEntitySn) params['host_entity'] = hostEntitySn;
                    if (hostBfield) params['host_bfield'] = hostBfield;
                    if (hostDataId) params['host_data_id'] = hostDataId;
                    if (island) params[Ea.$['islandParamName']] = island.id;
                    var url = popupUrl + '?' + $.param(params);
                    Ea.modal(url, 'ExtraLarge');
                })
                .insertAfter(valueInput);

            // 动态可编辑值变化
            function dynamicEditingCallback(editable) {
                if (editable) {
                    // 可编辑
                    $this.prop("readonly", false);
                    selectButton.prop("disabled", false);
                    unselectButton.prop("disabled", false);
                } else {
                    // 不可编辑
                    $this.prop("readonly", true);
                    selectButton.prop("disabled", true);
                    unselectButton.prop("disabled", true);
                }
            }

            // 弹出窗口回调函数
            window[pickerHandlerName] = {
                // 获取当前值（由弹出页面获取数据时调用）
                get: function () {
                    return jsonValues;
                },
                // 选中值（由弹出页面选中数据时调用）
                set: function (json) {
                    //log.debug(json);
                    addItem(json);
                    // 刷新
                    renderView(jsonValues);
                },
                // 取消选中值（由弹出页面选中数据时调用）
                unset: function (json) {
                    removeItem(json);
                    renderView(jsonValues);
                }
            };

            renderView(jsonValues);
        });
    };

})(jQuery);

/**
引用多表选择器，用于弹出页面中选择数据的控制
@class Ea.Data.BiciteBfieldSelector
@constructor
@param pickerName {string} 选取器全局名称，供选择器回调使用
@param arg {string} 参数，回调时作为参数传给回调函数
*/
Ea.Data.MultiBiciteBfieldSelector = function (pickerName, arg) {
    const picker = Ea.getOpener()[pickerName];

    // 设置选中样式
    function setCss(checkbox) {
        $(checkbox).closest('tr').addClass('table-active');
    }

    // 取消设置选中样式
    function unsetCss(checkbox) {
        $(checkbox).closest('tr').removeClass('table-active');
    }

    // 初始化
    function init() {
        const initialValues = picker.get();

        // 设置初始值
        $.each(initialValues, function () {
            const checkbox = $('tbody>tr[data-key="' + this[0] + '"]>td.row-checkbox>input[type="checkbox"]');
            if (checkbox.length) {
                checkbox.get(0).checked = true;
                setCss(checkbox);
            }
        });

        // 绑定事件
        $('tbody>tr>td.row-checkbox>input[type="checkbox"]').on('change', function () {
            const tr = $(this).closest('tr');
            const values = [tr.attr('data-key'),tr.attr('data-token')];
            if (this.checked) {
                picker.set(values, arg);
                setCss(this);
            } else {
                picker.unset(values, arg);
                unsetCss(this);
            }
        });
    }

    $(function () {
        init();
    });
};