/**
数据Id编辑
@class $.DataIdInput
*/
(function ($) {

    $.fn.DataIdInput = function (options) {

        var settings = $.extend({
            //
        }, options);


        return this.each(function () {

            var island = Ea.Island,
                $this = $(this),
                hostEntitySn = $this.attr('data-entity'),
                hostDataId = $this.attr('data-id'),
                hostFieldValue = $this.attr('data-value'),
                hostToken = $this.val(),
                popupUrl = $this.attr('data-popup'),
                targetEntitySn = $this.attr('data-target-entity'),
                targetOperation = $this.attr('data-target-operation'),
                // 只读
                isReadOnly = $this.attr('readonly') != null,
                // 查询项
                queryItem = $this.attr('data-query-item'),
                // 目标表筛选条件
                targetCondition = $this.attr('data-target-condition'),
                pickerHandlerName = Ea.uniqueId();

            // 切换样式
            function toggleInput(value) {
                if (value === Ea.Data.COMB_EMPTY) {
                    $this.addClass('ea-cite-null');
                } else {
                    $this.removeClass('ea-cite-null');
                }
            }
            toggleInput(hostFieldValue);

            // 插入IdInput隐藏输入框
            var idInput = $('<input type="hidden" />')
                .attr({
                    'name': Ea.buildUniqueId($this.attr('name'), 'a'),
                    'value': hostFieldValue
                })
                .insertAfter($this);

            var unselectButton = $('<button type="button" class="btn btn-form-control" tabindex="-1" />')
                .append($('<svg viewBox="0 0 12 16" version="1.1" width="9" height="12" fill="currentColor" aria-hidden="true"><path fill-rule="evenodd" d="M7.48 8l3.75 3.75-1.48 1.48L6 9.48l-3.75 3.75-1.48-1.48L4.52 8 .77 4.25l1.48-1.48L6 6.52l3.75-3.75 1.48 1.48L7.48 8z"></path></svg>'))
                .click(function () {
                    // 清空数据
                    $this.val('');
                    idInput.val(Ea.Data.COMB_EMPTY).change();
                    toggleButton(false);
                    toggleInput(idInput.val());
                })
                .insertAfter(idInput);

            // 选择按钮
            var selectButton = $('<button/>',
                {
                    type: 'button',
                    'class': 'btn btn-form-control',
                    'tabindex': '-1',
                    'html': '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32" width="10" height="10" fill="none" stroke="currentcolor" stroke-linecap="round" stroke-linejoin="round" stroke-width="2"><circle cx="7" cy="16" r="2"></circle><circle cx="16" cy="16" r="2"></circle><circle cx="25" cy="16" r="2"></circle></svg>'
                })
                .click(function () {
                    if (!popupUrl) return;
                    var params = { 'picker': pickerHandlerName };
                    if (hostEntitySn) params['host_entity'] = hostEntitySn;
                    if (hostDataId) params['host_data_id'] = hostDataId;
                    if (targetEntitySn) params['target_entity'] = targetEntitySn;
                    if (queryItem) params['query_item'] = queryItem;
                    if (targetCondition) params['tc'] = targetCondition;
                    var url = popupUrl + '?' + $.param(params);
                    Ea.modal(url, 'ExtraLarge');
                })
                .insertAfter(unselectButton);


            if ($this.prop("readonly")) {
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

            // 设置当前值与标志
            function setValue(value, token) {
                idInput.val(value).change();
                $this.val(token);
                toggleButton(value != Ea.Data.COMB_EMPTY);
                toggleInput(value);
            }

            // 弹出窗口回调函数
            window[pickerHandlerName] = {
                // 获取当前值（由弹出页面获取数据时调用）
                get: function () {
                    return idInput.val();
                },
                // 设置当前值（由弹出页面选中数据时调用）
                set: function (value, token) {
                    setValue(value, token);
                }
            };

            // 绑定观察者，观察控件的值变化并应用到数据岛
            toggleButton(hostFieldValue != Ea.Data.COMB_EMPTY);
        });
    };

})(jQuery);
