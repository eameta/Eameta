/**
 * 表数据选取收集器
 * @param {any} options
 */
Ea.Data.EdataChoiceCollector = function (options) {
    // 全选或取消全选
    var selectAllCheckBox = $('#' + options.selectAllCheckBox),
        // 隐藏input容器控件
        resultsContainer = $('#' + options.resultsContainer),
        // 每行的CheckBox
        checkBoxName = options.checkBoxName,
        // 隐藏input的Name
        resultName = options.resultName,
        // 当前选中值
        results = options.results;

    var valueCheckBoxMap = {};
    $(function () {
        $.each(results, function () {
            $('<input/>', {
                type: 'hidden',
                name: resultName,
                value: this
            }).appendTo(resultsContainer);
        });

        var checkBoxes = $("input[name='" + checkBoxName + "']");
        checkBoxes.each(function () {
            valueCheckBoxMap[this.value] = this;
            this.checked = ($.inArray(this.value, results) >= 0);
        });
        checkBoxes.click(function () {
            toggle(this.value, this.checked);
        });
    });

    selectAllCheckBox.click(function () {
        var checked = this.checked;
        $.each(valueCheckBoxMap, function (value, checkBox) {
            checkBox.checked = checked;
            toggle(value, checked);
        });
    });

    function toggle(dataId, checked) {
        var exist = resultsContainer.find('input[value=' + dataId + ']');
        if (checked) {
            // 选中
            if (exist.length === 0) {
                $('<input/>', {
                    type: 'hidden',
                    name: resultName,
                    value: dataId
                }).appendTo(resultsContainer);
            }
        } else {
            // 取消选中
            exist.remove();
        }
    }
};
