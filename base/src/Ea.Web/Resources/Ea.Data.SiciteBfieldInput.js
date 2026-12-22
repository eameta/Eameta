/**
引用表字段编辑
@class $.SiciteBfieldInput
*/
(function ($) {

    $.fn.SiciteBfieldInput = function (options) {

        var settings = $.extend({
            //
        }, options);


        return this.each(function () {

            var $this = $(this),
                hostEntitySn = $this.attr('data-entity'),
                hostBfield = $this.attr('data-bfield'),
                hostDataId = $this.attr('data-id'),
                // 仅有宿主数据行时才属于数据岛；查询控件没有 data-id，
                // 不能沿用页面上残留的 Ea.Island（页面级切换后可能仍是上一页的数据岛）
                island = hostDataId ? Ea.Island : null,
                hostField = $this.attr('data-field'),
                hostFieldValue = $this.attr('data-value'),
                hostToken = $this.val(),
                popupUrl = $this.attr('data-popup'),
                targetEntitySn = $this.attr('data-target-entity'),
                targetOperation = $this.attr('data-target-operation'),
                // 选项模版（服务端已压缩，原样传给查询接口）
                itemTemplate = $this.attr('data-item-template'),
                // 只读
                isReadOnly = $this.attr('readonly') != null,
                // 查询项
                queryItem = $this.attr('data-query-item'),
                // 目标表筛选条件
                targetCondition = $this.attr('data-target-condition'),
                // 侦听引用单表值变化，加载Token
                listenCallback = function (edata) {
                    var dataId = edata.get(hostField);
                    idInput.val(dataId);
                    if (dataId === Ea.Data.COMB_EMPTY) {
                        $this.val('');
                    } else {
                        $this.val(island.dataTokenPool.get(targetEntitySn, dataId));
                    }
                    hostFieldValue = dataId;
                    hostToken = $this.val();
                    toggleInput(dataId);
                },
                pickerHandlerName = Ea.uniqueId(),
                dropdownMenuEl = $this.next('.dropdown-menu');

            // 快捷选取区（引用表快捷下拉）
            let dropdown = null;

            const inquiryParams = {
                op: targetOperation,
                bf: hostBfield,
                hos: hostEntitySn
            };
            // 作为查询控件时没有主数据
            if (hostDataId) inquiryParams.hosi = hostDataId;
            if (island) inquiryParams[$Ea.islandParamName] = island.id;
            // 选项模版（服务端已压缩，原样传给查询接口）
            if (itemTemplate) inquiryParams.it = itemTemplate;
            const inquiry = new Ea.Data.SiciteInquiry($Ea.getIdTokensUrl, inquiryParams, function (data, isChanged) {
                if (dropdown) dropdown.applyResult(data, isChanged);
            });

            // 只读时不处理快捷下拉
            if (!isReadOnly) {
                dropdown = new Ea.Data.CiteDropdown(dropdownMenuEl, {
                    // 快捷项选中
                    onSelect: function (value, token) {
                        setValue(value, token);
                    },
                    // 当前关键词
                    keywordGetter: function () {
                        return $this.val();
                    },
                    // 展开时的关键词：已选中值时不再按选中项文本筛选
                    expandKeywordGetter: function () {
                        var currentId = idInput.val();
                        if (currentId && currentId !== Ea.Data.COMB_EMPTY) {
                            return '';
                        }
                        return $this.val() || '';
                    },
                    // 当前选中数据Id
                    currentIdGetter: function () {
                        return idInput.val();
                    },
                    // 关键词查询（offset 为已加载条数，用于下拉翻页）
                    query: function (keyword, offset) {
                        inquiry.query(keyword, offset);
                    }
                });
                dropdown.bind($this, {
                    // 失焦时，没做任何改变则恢复原来的Token
                    onBlur: function () {
                        if (idInput.val() != Ea.Data.COMB_EMPTY) {
                            $this.val(hostToken);
                        }
                    }
                });
            }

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
                .insertAfter(dropdownMenuEl);

            var unselectButton = $('<button type="button" class="btn btn-form-control" tabindex="-1" />')
                .append($('<svg viewBox="0 0 12 16" version="1.1" width="9" height="12" fill="currentColor" aria-hidden="true"><path fill-rule="evenodd" d="M7.48 8l3.75 3.75-1.48 1.48L6 9.48l-3.75 3.75-1.48-1.48L4.52 8 .77 4.25l1.48-1.48L6 6.52l3.75-3.75 1.48 1.48L7.48 8z"></path></svg>'))
                .click(function () {
                    // 清空数据
                    $this.val('');
                    idInput.val(Ea.Data.COMB_EMPTY).change();
                    toggleButton(false);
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
                    if (hostBfield) params['host_bfield'] = hostBfield;
                    if (hostDataId) params['host_data_id'] = hostDataId;
                    if (island) params[Ea.$['islandParamName']] = island.id;
                    if (targetEntitySn) params['target_entity'] = targetEntitySn;
                    if (queryItem) params['query_item'] = queryItem;
                    if (targetCondition) params['tc'] = targetCondition;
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

            // 设置当前值与标志
            function setValue(value, token) {
                if (island) island.dataTokenPool.set(Ea.Data.toDataKey(targetEntitySn, value), token);
                idInput.val(value).change();
                // 适用于查询控件的情况
                if (!island) {
                    $this.val(token);
                    toggleInput(value);
                }
                toggleButton(value != Ea.Data.COMB_EMPTY);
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
            if (hostDataId) {
                island.observe(idInput, hostEntitySn, hostDataId, hostField);
                island.listen(hostEntitySn, hostDataId, hostField, listenCallback);
                island.listenDynamicEditing(hostEntitySn, hostDataId, hostBfield, dynamicEditingCallback);
            }
            toggleButton(hostFieldValue != Ea.Data.COMB_EMPTY);
        });
    };

})(jQuery);

/**
引用单表选择器，用于弹出页面中选择数据的控制
@class Ea.Data.SiciteSelector
@constructor
@param pickerName {string} 选取器全局名称，供选择器回调使用
@param arg {string} 参数，回调时作为参数传给回调函数
@param radioName {string} Radio输入控件名称
@param values {Array} 本页可选择数据集合
@param tokens {Array} 本页数据标志
*/
Ea.Data.SiciteSelector = function (pickerName, arg, radioName, values, tokens) {
    let lastIndex = values.length - 1,
        picker = Ea.getOpener()[pickerName];

    /**
    选中指定索引的数据
    @method select
    @param index {Number} 索引
    */
    let select = this.select = function(index) {
        picker.set(values[index], tokens[index], arg);
        Ea.closeModal();
    };

    /**
    清空选择结果
    @method clear
    */
    this.clear = function () {
        picker.set(values[lastIndex], tokens[lastIndex], arg);
        Ea.closeModal();
    };

    $(function () {
        let current = picker.get(arg);
        let currentIndex = -1;
        $.each(values, function (i, value) {
            if (i < lastIndex && value === current) {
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