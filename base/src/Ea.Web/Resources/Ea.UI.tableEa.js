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
                    const tr = $(this);
                    const dataKey = tr.attr('data-key');
                    const td = tr.find('td.row-checkbox');
                    if (dataKey && td.length > 0) {
                        const checkbox = td.find('input[type="checkbox"]');
                        checkboxes.push(checkbox);
                        if (selectedMap[dataKey]) {
                            checkbox.get(0).checked = true;
                        }
                        checkbox.on('click', function () {
                            if (this.checked) {
                                selectedMap[dataKey] = true;
                            } else {
                                delete selectedMap[dataKey];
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
                        const checked = allCheckboxEl.checked;
                        $.each(checkboxes, function () {
                            const cb = this.get(0);
                            cb.checked = checked;
                            if (checked) {
                                // 全选
                                selectedMap[this.closest('tr').attr('data-key')] = true;
                            } else {
                                // 全不选
                                delete selectedMap[this.closest('tr').attr('data-key')];
                            }
                            // 通知行级监听（如多选选择器），使其与单行勾选走同一条回调链路
                            $(cb).trigger('change');
                        });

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
