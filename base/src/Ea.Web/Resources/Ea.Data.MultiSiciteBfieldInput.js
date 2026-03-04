/**
多选引用单表字段编辑
@class $.MultiBiciteBfieldInput
*/
(function ($) {

    $.fn.MultiSiciteBfieldInput = function (options) {

        var settings = $.extend({
            //
        }, options);


        return this.each(function () {

            var island = Ea.Island,
                $this = $(this),
                //dataKeyObject = $this.attr('ea-data-id') ? $this : $this.parent('[ea-data-id]'),
                hostEntitySn = $this.attr('data-entity'),
                hostBfield = $this.attr('data-bfield'),
                hostDataId = $this.attr('data-id'),
                childSiciteIdField = $this.attr('data-child-field'),
                popupUrl = $this.attr('data-popup'),
                pickerHandlerName = Ea.uniqueId();

            let view = $this.find('div.form-control');
            // 呈现显示内容
            function renderView(json) {
                view.empty();
                //console.debug(json);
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
                        text: json['$']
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
            function getSiciteId(jsonValue) {
                return jsonValue[childSiciteIdField];
            }
            /**
             * 加入值，排除重复
             * @param {any} jsonValue
             */
            function addItem(jsonValue) {
                //debugger;
                let addingSiciteId = getSiciteId(jsonValue);
                let existed = false;
                $.each(jsonValues, function () {
                    if (addingSiciteId === getSiciteId(this)) {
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
                let removingSiciteId = getSiciteId(jsonValue);
                let index = -1;
                $.each(jsonValues, function (i) {
                    if (removingSiciteId === getSiciteId(this)) {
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
                    if (!popupUrl) {
                        Ea.toast('未设置弹出选择页面地址！');
                        return;
                    }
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
                // 设置当前值（由弹出页面选中数据时调用）
                set: function (json) {
                    //Ea.log(json);
                    addItem(json);
                    // 刷新
                    renderView(jsonValues);
                },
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
引用单表选择器，用于弹出页面中选择数据的控制
@class Ea.Data.SiciteBfieldSelector
@constructor
@param pickerName {string} 选取器全局名称，供选择器回调使用
@param arg {string} 参数，回调时作为参数传给回调函数
@param checkboxName {string} CheckBox输入控件名称
@param siciteLocalIdFieldName {string} 引用单表的Id实体项名
@param values {Array} 本页可选择数据集合
*/
Ea.Data.MultiSiciteBfieldSelector = function (pickerName, arg, checkboxName, siciteLocalIdFieldName, values) {
    var picker = Ea.getOpener()[pickerName];

    /**
    选中指定索引的数据
    @method select
    @param index {Number} 索引
    */
    this.s = this.select = function (index) {
        if (checkboxes.get(index).checked) {
            picker.set(values[index], arg);
        } else {
            picker.unset(values[index], arg);
        }
    };

    let checkboxes;
    $(function () {
        let siciteId2Index = {};
        $.each(values, function (index) {
            let siciteId = this[siciteLocalIdFieldName];
            siciteId2Index[siciteId] = index;
        });

        let currentJsons = picker.get(arg);
        checkboxes = $(':checkbox[name=\'' + checkboxName + '\']');
        $.each(currentJsons, function () {
            let siciteId = this[siciteLocalIdFieldName];
            let index = siciteId2Index[siciteId];
            if (index >= 0) {
                let checkbox = checkboxes.get(index);
                checkbox.checked = true;
                $(checkbox).parent('td').addClass('selected').parent('tr').addClass('selected');
            }
        });
    });
};