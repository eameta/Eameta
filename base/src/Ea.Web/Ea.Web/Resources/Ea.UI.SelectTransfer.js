/**
采用Select控件实现的穿梭框
@class Ea.UI.SelectTransfer
*/
Ea.UI.SelectTransfer = function (el_id, options) {
    var container = $('#' + el_id),
        candidating = container.find('.candidating select'),
        selected = container.find('.selected select'),
        selectBtn = container.find('.btn-select'),
        selectAllBtn = container.find('.btn-select-all'),
        unselectBtn = container.find('.btn-unselect'),
        unselectAllBtn = container.find('.btn-unselect-all'),
        upBtn = container.find('.btn-up'),
        downBtn = container.find('.btn-down'),
        input = container.find('input');

    // 选中项存储到input
    function save() {
        var values = [];
        $.each(selected.get(0).options, function (i, option) { values.push(option.value); });
        input.val(JSON.stringify(values));
    }

    // 穿梭：移动select1中的选中项到select2
    function transfer(select1, select2) {
        Ea.Select.transfer(select1, select2);
        save();
    }

    // 全选中
    selectAllBtn.click(function () {
        $.each(candidating.get(0).options, function () { this.selected = true; });
        transfer(candidating, selected);
    });
    // 选中
    selectBtn.click(function () { transfer(candidating, selected); });
    candidating.dblclick(function () { transfer(candidating, selected); });
    // 反选中
    unselectBtn.click(function () { transfer(selected, candidating); });
    selected.dblclick(function () { transfer(selected, candidating); });
    // 全反选中
    unselectAllBtn.click(function () {
        $.each(selected.get(0).options, function () { this.selected = true; });
        transfer(selected, candidating);
    });

    // 向上
    upBtn.click(function () {
        Ea.Select.move(selected, true);
        save();
    });
    // 向下
    downBtn.click(function () {
        Ea.Select.move(selected, false);
        save();
    });

    // 初始化
    save();
};