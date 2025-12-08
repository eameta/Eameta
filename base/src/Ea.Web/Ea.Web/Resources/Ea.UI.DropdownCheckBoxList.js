/**
弹出式复选框列表编辑控件
@namespace Ea
@class Ea.UI.PopCheckBoxList
@constructor
@param options {Object} 选项
       valueInput {String} 隐藏值元素
       displayInput {String} 显示元素
       trigger {String} 触发元素
       checkBoxName {String} 复选框名称
       dataItems {Array} 可选数据项
       initials {Object} 初始值
       selectedOrder {Boolean} 采用选择顺序（先选中的排前面）
       postBackOnChanged {Boolean} 内容改变时回发
**/
Ea.UI.DropdownCheckBoxList = function (options) {
    var valueInput = $('#' + options.valueInput),
        displayInput = $('#' + options.displayInput),
        trigger = $('#' + options.trigger);

    var valueMap = {}, values = JSON.parse(valueInput.val() || '[]'), displayMap = {}, lastValues = valueInput.val() || '[]';
    $.each(values, function (i, item) { valueMap[item] = true; });
    $.each(options.dataItems, function (i, dataItem) { displayMap[dataItem[1]] = dataItem[0]; });

    // 选中或取消选择指定项
    this.checkItem = function (itemValue, checked) {
        if (options.enableSelectedOrder) {
            // 采用选择顺序
            if (checked) {
                values.push(itemValue);
                values = $.uniqueSort(values);
            }
            else {
                values = $.grep(values, function (value) { return itemValue === value; }, true);
            }
            valueInput.val(JSON.stringify(values));
            displayInput.val($.map(values, function (value) { return displayMap[value] || value; }).join(', '));
        } else {
            // 采用选项顺序
            valueMap[itemValue] = checked;
            valueInput.val(JSON.stringify($.map(options.dataItems, function (dataItem) { return valueMap[dataItem[1]] ? dataItem[1] : null; })));
            displayInput.val($.map(options.dataItems, function (dataItem) { return valueMap[dataItem[1]] ? dataItem[0] : null; }).join(', '));
        }
    };

    var itemContainer = $('#' + options.dropdownMenu);
    Ea.UI.DropdownCheckBoxList.DropdownMenu(valueInput, displayInput, itemContainer, options.checkBoxName, options.dataItems, valueMap, this);

    // 是否有变化
    function hasChange() {
        return valueInput.val() !== lastValues;
    }

    trigger.parent().on({
        'mouseenter': function (event) {
            $(event.currentTarget).data('mouseover', true);
        },
        'mouseleave': function (event) {
            $(event.currentTarget).data('mouseover', false);
        },
        'hide.bs.dropdown': function (event) {
            return !$(event.currentTarget).data('mouseover');
        },
        'hidden.bs.dropdown': function (event) {
            if (options.postBackOnChanged && hasChange()) Ea.pb(valueInput.get(0));
        }
    });
};


Ea.UI.DropdownCheckBoxList.DropdownMenu = function (valueInput, displayInput, menu, checkBoxName, dataItems, initials, checkBoxList) {

    $.each(dataItems, function () {
        var dataItem = this,
            dataValue = dataItem[1];

        var checkbox = $('<input/>', {
            id: Ea.uniqueId(),
            type: 'checkbox',
            'class': 'form-check-input',
            name: checkBoxName,
            value: dataValue,
            checked: initials[dataValue],
            click: function () {
                checkBoxList.checkItem($(this).val(), this.checked);
            }
        });

        $('<div class="form-check form-check-inline"/>')
            .append(checkbox)
            .append($('<label/>', {
                "class": "form-check-label",
                "for": checkbox.attr('id'),
            }).text(dataItem[0]))
            .appendTo(menu);

    });
}
