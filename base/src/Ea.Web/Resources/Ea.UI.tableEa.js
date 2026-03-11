/**
 * 表格控件，处理高亮、双击响应、折叠等
 */
(function ($) {
    $.fn.tableEa = function (options) {
        let table = this;
        // 特殊处理空表格
        if (table.find('tbody').hasClass('empty')) {
            return table;
        }
        let previous = null;
        let ownerId = table.attr('id');
        //debugger;
        let activeIndex = Ea.Pages.getHistoryRunStat(ownerId, 'active');
        table.find('tbody>tr')
            .each(function (i, el) {
                // 恢复当前高亮
                $(el).data('active', i);
                if (i === activeIndex) {
                    $(previous = el).addClass('table-active');
                    Ea.Pages.setRunStat(ownerId, 'active', i);
                }
            })
            .click(function () {
                // 单击高亮
                if (previous) $(previous).removeClass('table-active');
                $(previous = this).addClass('table-active');
                Ea.Pages.setRunStat(ownerId, 'active', $(this).data('active'));
            })
            .dblclick(function () {
                // 行中寻找链接，并点击
                let a = $(this).find("a[ea-dblclick-invoke]").first()[0];
                if (a) a.click();
                else {
                    a = $(this).find("a[href!='javascript:void(0);']").first()[0];
                    if (a) a.click();
                }
            });
        // 折叠
        table.find('a.collapse-toggler')
            .each(function (i, ele) {
                let el = $(ele),
                    target = el.attr('data-bs-target'),
                    targetEl = $(target);
                if (targetEl.hasClass('show')) el.removeClass('collapsed');
                else el.addClass('collapsed');
            });

        // 批量选择
        if (options.BatchChoice) {
            // 页面完成时执行，因为input控件是页面后呈现，一般在table呈现之后呈现
            $(function () {
                let input = $("#" + options.BatchChoice.InputClientId);
                let form = input.parentsUntil('form');
                let selectedArray = input.val() ? JSON.parse(input.val()) : [];
                let selectedMap = {};
                $.each(selectedArray, function () { selectedMap[this] = true; });

                // 处理表体每行的选择控件
                let checkboxes = [];
                table.find('tbody>tr').each(function () {
                    let tr = $(this);
                    let dataId = tr.attr('data-id');
                    let td = tr.find('td.row-checkbox');
                    if (dataId && td.length > 0) {
                        let checkbox = $('<input type="checkbox"/>').attr({ 'value': dataId });
                        checkboxes.push(checkbox);
                        if (selectedMap[dataId]) {
                            checkbox.get(0).checked = true;
                        }
                        td.append(checkbox);
                        checkbox.on('click', function () {
                            if (this.checked) {
                                selectedMap[this.value] = true;
                            } else {
                                delete selectedMap[this.value];
                            }

                            input.val(JSON.stringify(Object.keys(selectedMap)));
                            form.trigger('ea:batch-choice-change', selectedMap);
                            setAllCheckbox();
                        });
                    }
                });

                // 处理表头的全选
                let headTd = table.find('thead>tr>td.row-checkbox');
                if (headTd.length > 0) {
                    let allCheckbox = $('<input type="checkbox"/>');
                    let allCheckboxEl = allCheckbox.get(0);
                    headTd.append(allCheckbox);

                    // 设置全选控件的状态
                    function setAllCheckbox() {
                        // 全选状态
                        const allChecked = checkboxes.every(cb => cb.get(0).checked);
                        allCheckboxEl.checked = allChecked;
                        // 半选状态
                        allCheckboxEl.indeterminate = !allChecked && checkboxes.some(cb => cb.get(0).checked);
                    }

                    // 
                    allCheckbox.on('click', function () {
                        if (allCheckboxEl.checked) {
                            // 全选
                            $.each(checkboxes, function () {
                                this.get(0).checked = true;
                                selectedMap[this.val()] = true;
                            });
                        } else {
                            // 全不选
                            $.each(checkboxes, function () {
                                this.get(0).checked = false;
                                delete selectedMap[this.val()];
                            });
                        }

                        input.val(JSON.stringify(Object.keys(selectedMap)));
                        form.trigger('ea:batch-choice-change', selectedMap);
                        setAllCheckbox();
                    });
                }

                // 启动时触发一次
                form.trigger('ea:batch-choice-change', selectedMap);
            });
        }

        return table;
    };
})(jQuery);
