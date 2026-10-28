/**
引用多表字段编辑
@class $.BiciteBfieldInput
*/
(function ($) {

    $.fn.BiciteBfieldInput = function (options) {

        var settings = $.extend({
            //
        }, options);


        return this.each(function () {

            var island = Ea.Island,
                $this = $(this),
                //dataKeyObject = $this.attr('ea-data-id') ? $this : $this.parent('[ea-data-id]'),
                hostEntitySn = $this.attr('data-entity'),
                hostBfield = $this.attr('data-bfield'),
                hostField = $this.attr('data-field'),
                hostField2 = $this.attr('data-field2'),

                hostDataId = $this.attr('data-id'),
                hostBfieldValue = $this.attr('data-value'),
                hostBfieldValueSegments = hostBfieldValue.split('.'),
                hostFieldValue = hostBfieldValueSegments[1],
                hostField2Value = hostBfieldValueSegments[0],
                hostField2ValueDisplay = $this.attr('data-field2-value-display') || '',
                // 只读
                isReadOnly = $this.attr('readonly') != null,

                popupUrl = $this.attr('data-popup'),

                listenCallback = function (edata) {
                    idInput.val(edata.get(hostField));
                    targetInput.val(edata.get(hostField2));
                },
                pickerHandlerName = Ea.uniqueId();

            // 插入前置的引用表显示名
            var entityDisplayNameView = $('<span class="input-group-text"/>').text(hostField2ValueDisplay).insertBefore($this);

            // 插入IdInput隐藏输入框
            var idInput = $('<input type="hidden" />')
                .attr({
                    'name': Ea.buildUniqueId($this.attr('name'), 'id'),
                    'value': hostFieldValue
                })
                .insertAfter($this);

            // 插入targetInput隐藏输入框
            var targetInput = $('<input type="hidden" />')
                .attr({
                    'name': Ea.buildUniqueId($this.attr('name'), 'target'),
                    'value': hostField2Value
                })
                .insertAfter(idInput);

            var unselectButton = $('<button type="button" class="btn btn-form-control" />')
                .append($('<svg viewBox="0 0 12 16" version="1.1" width="12" height="16" style="fill:currentColor;" aria-hidden="true"><path fill-rule="evenodd" d="M7.48 8l3.75 3.75-1.48 1.48L6 9.48l-3.75 3.75-1.48-1.48L4.52 8 .77 4.25l1.48-1.48L6 6.52l3.75-3.75 1.48 1.48L7.48 8z"></path></svg>'))
                .click(function () {
                    // 清空数据
                    $this.val('');
                    entityDisplayNameView.text('');
                    idInput.val(Ea.Data.COMB_EMPTY);
                    targetInput.val('0');

                    idInput.change();
                    targetInput.change();

                    toggleButton(false);
                })
                .insertAfter(targetInput);

            // 选择按钮
            var selectButton = $('<button type="button" class="btn btn-form-control" />')
                .append($('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32" width="16" height="16" fill="none" stroke="currentcolor" stroke-linecap="round" stroke-linejoin="round" stroke-width="2"><path d="M4 8 L28 8 M4 16 L28 16 M4 24 L28 24"></path></svg>'))
                .click(function () {
                    if (!popupUrl) return;
                    var params = { 'picker': pickerHandlerName };
                    if (hostEntitySn) params['host_entity'] = hostEntitySn;
                    if (hostBfield) params['host_bfield'] = hostBfield;
                    if (hostDataId) params['host_data_id'] = hostDataId;
                    if (island) params[Ea.$['islandParamName']] = island.id;
                    if (targetInput.val() !== '0') {
                        params['initial_target'] = targetInput.val();
                    }
                    var url = popupUrl + '?' + $.param(params);
                    Ea.modal(url, 'ExtraLarge');
                })
                .insertAfter(unselectButton);

            if (isReadOnly) {
                unselectButton.get(0).disabled = true;
                toggleButton(idInput.val() === Ea.Data.COMB_EMPTY);
                selectButton.get(0).disabled = true;
            }

            // 切换按钮
            function toggleButton(enableUnselect) {
                if (enableUnselect) {
                    unselectButton.show();
                } else {
                    unselectButton.hide();
                }
            }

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
                    return [idInput.val(), targetInput.val()];
                },
                // 设置当前值（由弹出页面选中数据时调用）
                set: function (idValue, idToken, targetValue, targetToken) {
                    //log.debug(idValue, idToken, targetValue, targetToken);
                    idInput.val(idValue);
                    targetInput.val(targetValue);

                    $this.val(idToken);
                    entityDisplayNameView.text(targetToken);

                    idInput.change();
                    targetInput.change();
                    toggleButton(idValue != Ea.Data.COMB_EMPTY);
                }
            };

            // 绑定观察者，观察控件的值变化并应用到数据岛
            if (island && hostDataId) {
                island.observe(idInput, hostEntitySn, hostDataId, hostField);
                island.observe(targetInput, hostEntitySn, hostDataId, hostField2);
                island.listen(hostEntitySn, hostDataId, hostField, listenCallback);
                island.listen(hostEntitySn, hostDataId, hostField2, listenCallback);
                island.listenDynamicEditing(hostEntitySn, hostDataId, hostBfield, dynamicEditingCallback);
            }

            toggleButton(hostFieldValue != Ea.Data.COMB_EMPTY);
        });
    };

})(jQuery);

/**
引用多表选择器，用于弹出页面中选择数据的控制
@class Ea.Data.BiciteBfieldSelector
@constructor
@param pickerName {string} 选取器全局名称，供选择器回调使用
@param arg {string} 参数，回调时作为参数传给回调函数
@param radioName {string} Radio输入控件名称
@param entitySn {string} 目标表的序号
@param entityDisplayName {string} 目标表显示名
@param values {Array} 本页可选择数据集合
@param tokens {Array} 本页数据标志
*/
Ea.Data.BiciteBfieldSelector = function (pickerName, arg, radioName, entitySn, entityDisplayName, values, tokens) {
    let lastIndex = values.length - 1,
        picker = Ea.getOpener()[pickerName];

    /**
    选中指定索引的数据
    @method select
    @param index {Number} 索引
    */
    let select = this.select = function (index) {
        picker.set(values[index], tokens[index], entitySn, entityDisplayName, arg);
        Ea.closeModal();
    };

    /**
    清空选择结果
    @method clear
    */
    this.clear = function () {
        picker.set(values[lastIndex], tokens[lastIndex], '0', '', arg);
        Ea.closeModal();
    };

    $(function () {
        let current = picker.get(arg),
            currentId = current[0],
            currentTarget = current[1];

        let currentIndex = -1;
        $.each(values, function (i, value) {
            if (value === currentId) {
                currentIndex = i;
                return false;
            }
        });

        // values和tokens最后一个是空值，用于清空数据
        let radioSelector = ":radio[name='" + radioName + "']";
        let radios = $(radioSelector);
        if (currentIndex >= 0 && currentIndex < values.length - 1) {
            let radio = radios.get(currentIndex);
            radio.checked = true;
            $(radio).parent('td').addClass('selected').parent('tr').addClass('selected active');
        }

        // 绑定事件
        radios.each(function (i) {
            let index = i;
            $(this).on('click', function () { select(index); })
        });

        // 点击行等同于选中
        radios.parent('td').parent('tr').on('click', function () {
            $(this).find(radioSelector).get(0).click();
        });
    });
};