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

            var island = Ea.Island,
                $this = $(this),
                hostEntitySn = $this.attr('data-entity'),
                hostBfield = $this.attr('data-bfield'),
                hostDataId = $this.attr('data-id'),
                hostField = $this.attr('data-field'),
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

            // 快捷选取区类
            function DropdownMenu(container) {
                container.addClass('cite-dropdown')
                    .on('click', function (event) {
                        if (event.target.tagName === 'LI') {
                            let li = $(event.target);
                            setValue(li.attr('data-id'), li.text());
                        }
                    });

                let current = -1;
                let count = 0;
                function toCurrent() {
                    if (current === -1) {
                        // 指向本身
                        return;
                    } else {
                        let lis = container.find('li');
                        let li = lis.get(current);
                        lis.each(function () { $(this).removeClass('hover'); });
                        $(li).addClass('hover');
                    }
                }

                return {
                    empty: function (text) {
                        container.empty();
                        text = text || '<没有匹配的数据>';
                        $('<h6/>', {
                            'class': 'dropdown-header',
                            text: text
                        }).appendTo($('<li/>').appendTo(container));
                    },
                    update: function (data) {
                        if (data.Count > 0) {
                            container.empty();
                            $.each(data.Items, function () {
                                let liOptions = {
                                    'class': 'dropdown-item' + (this.Id === hostFieldValue ? ' actived' : ''),
                                    'data-id': this.Id,
                                    'data-token': this.Token
                                }
                                if (this.TokenHtml) liOptions.html = this.TokenHtml;
                                else liOptions.text = this.Token;

                                $('<li/>', liOptions).appendTo(container);
                            });
                        } else {
                            this.empty(data.Comment);
                        }
                        count = data.Count;
                        current = -1;
                    },

                    down: function () {
                        if (count === 0) {
                            current = -1;
                        } else {
                            current++;
                            if (current >= count) {
                                current = 0;
                            }
                        }
                        toCurrent();
                    },

                    up: function () {
                        if (count === 0) {
                            current = -1;
                        } else {
                            current--;
                            if (current < 0) {
                                current = count - 1;
                            }
                        }
                        toCurrent();
                    },

                    selectIt: function () {
                        if (count === 0) {
                            return false;
                        } else {
                            let li = container.children('li').get(current);
                            if (li) {
                                setValue($(li).attr('data-id'), $(li).attr('data-token'));
                                return true;
                            }
                        }
                        return false;
                    }
                };
            }

            // 快捷选取区
            let dropdownMenu;
            if (!isReadOnly) {
                dropdownMenu = new DropdownMenu(dropdownMenuEl);
                $this.attr('data-bs-toggle', 'dropdown');
                const dropdownObj = new bootstrap.Dropdown($this.get(0));
                $this.on('input', $.debounce(500, function () {
                    if (!dropdownMenuEl.hasClass('show')) dropdownObj.show();
                    showDropdown();
                }));
                $this.on('keydown', function (event) {
                    if (event.which === 38) {
                        // 上
                        dropdownMenu.up();
                    } else if (event.which === 40) {
                        // 下
                        if (!dropdownMenuEl.hasClass('show')) dropdownObj.show();
                        dropdownMenu.down();
                    } else if (event.which === 13) {
                        // 回车选中
                        if (dropdownMenu.selectIt()) {
                            setTimeout(function () { dropdownObj.hide(); }, 100);
                        }
                    }
                });
                $this.on('blur', function () {
                    if (idInput.val() != Ea.Data.COMB_EMPTY) {
                        // 没做任何改变时，恢复原来的Token
                        $this.val(hostToken);
                    }
                });
                $this.parent().get(0).addEventListener('show.bs.dropdown', function () {
                    showDropdown();
                });
            }

            const inquiryParams = {
                op: targetOperation,
                bf: hostBfield,
                hos: hostEntitySn
            };
            // 作为查询控件时没有主数据
            if (hostDataId) inquiryParams.hosi = hostDataId;
            const inquiry = new Ea.Data.SiciteInquiry($Ea.getIdTokensUrl, inquiryParams, function (data, isChanged) {
                if (isChanged) dropdownMenu.update(data);
                else if (data.Count === 0) dropdownMenu.empty(data.Comment);
            });

            let previousToken = null;
            // 显示下拉
            function showDropdown() {
                //debugger;
                let currentToken = $this.val();
                if (currentToken === previousToken) {
                    // 关键词无变化
                    return;
                }

                dropdownMenu.empty('加载中 ...');
                previousToken = currentToken;
                inquiry.query(currentToken);
            }

            // 切换样式
            function toggleInput(value) {
                if (value === Ea.Data.COMB_EMPTY) {
                    $this.addClass('cite-null');
                } else {
                    $this.removeClass('cite-null');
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
 * 引用单表查询器
 */
Ea.Data.SiciteInquiry = function (url, params, callback) {

    let cache = {};
    let emptyResult = null, emptyCache = {};
    let previousResult = null;

    // 查询
    function query(keyword) {
        keyword = keyword || '';

        // 使用已有查询，不重复查
        let result = cache[keyword];
        if (result) {
            let isChanged = !(previousResult === result);
            previousResult = result;
            callback(result, isChanged);
            return;
        }

        // 避免重复空查询
        if (emptyResult) {
            let existed = false, isEq = false;
            if (emptyCache[keyword]) {
                // 关键词相同
                existed = true;
                isEq = true;
            } else {
                // 关键词包含
                $.each(emptyCache, function (key, value) {
                    if (keyword.indexOf(key) >= 0) {
                        existed = true;
                        return false;
                    }
                });
            }
            
            if (existed) {
                if (!isEq) emptyCache[keyword] = true;
                let isChanged = !(previousResult === emptyResult);
                previousResult = emptyResult;
                callback(emptyResult, isChanged);
                return;
            }
        }

        params.k = keyword;

        Ea.api({
            url: url + '?' + $.param(params),
            apiSuccess: function (data) {
                cache[keyword] = data;
                if (data.Count === 0) {
                    if(emptyResult === null) emptyResult = data;
                    emptyCache[keyword] = true;
                }
                previousResult = data;
                callback(data, true);
            }
        });
    }

    return {
        /**
         * 用关键词查询
         */
        query: query
    };
};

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