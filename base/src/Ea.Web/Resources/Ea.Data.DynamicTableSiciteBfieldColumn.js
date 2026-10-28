
/**
动态表格引用单表字段列基类
@namespace Ea
@class Ea.Data.DynamicTableSiciteBfieldColumn
@constructor
@param options {Object} 列参数
*/
Ea.Data.DynamicTableSiciteBfieldColumn = $.cls(Ea.Data.DynamicTableBfieldColumn, {

    /**
    初始化
    @method initialize
    */
    initialize: function () {
        // 拾取器名称
        var pickerName = Ea.uniqueId(),
            options = this.options,
            $this = this;

        // 拾取器
        window[pickerName] = {
            // 获取当前值（由弹出页面获取数据时调用）
            get: function (arg) {
                //debugger;
                var cell = $this.find(arg);
                return cell.find('input[type=\'hidden\']').val();
            },
            // 设置当前值（由弹出页面选中数据时调用）
            set: function (value, token, arg) {
                //log.debug(value, token);
                //debugger;
                var cell = $this.find(arg),
                    tokenInput = cell.find('input[type=\'text\']'),
                    unselectButton = cell.find('button.ea-unselect');
                cell.find('input[type=\'hidden\']').val(value);
                tokenInput.change();
                tokenInput.val(token).focus().select();
                if (value === Ea.Data.COMB_EMPTY) unselectButton.hide();
                else unselectButton.show();
            }
        };

        // 触发弹出窗口函数
        this.popupHandlerName = Ea.uniqueId();
        window[this.popupHandlerName] = function (island, dataId) {
            var params = {
                'picker': pickerName,
                'arg': dataId,
                'host_entity': options.hostEntitySn,
                'host_bfield': options.hostBfield,
                'host_data_id': dataId,
                'target_entity': options.targetEntitySn
            };
            params[Ea.$['islandParamName']] = island;
            var url = options.popupUrl + '?' + $.param(params);
            Ea.modal(url, 'ExtraLarge');
        };
    },

    /**
    */
    renderBodyContent: function (td, dataId, data) {
        // 记录各行的回车消费标记（供 processEnterKey 使用）
        this.$enterConsumed = this.$enterConsumed || {};

        var self = this,
            options = this.options,
            table = this.table,
            hostField = this.fields[0],
            hostBfield = options.hostBfield,
            hostDataId = data.id,
            hostEntitySn = data.entitySn,
            targetEntitySn = options.targetEntitySn,
            island = this.table.island;

        var siciteDataId = data.get(hostField);
        var popHandler = window[this.popupHandlerName];
        var tokenInput, idInput, selectButton, unselectButton, dropdownMenuEl;
        var hostToken;
        // position-static：不在格子里建立定位上下文，
        // 否则快捷下拉会被单元格（响应式表格的 overflow）裁剪，并撑出格子滚动条
        $('<div/>', { 'class': 'input-group position-static ea-cite-input flex-nowrap' })
            .appendTo(td)
            // 输入框
            .append(tokenInput = $('<input/>', {
                'type': 'text',
                'class': 'form-control'
            }))
            // 快捷下拉菜单（紧随输入框，供 bootstrap.Dropdown 定位）
            .append(dropdownMenuEl = $('<ul/>', { 'class': 'dropdown-menu' }))
            // 主键
            .append(idInput = $('<input/>', { 'type': 'hidden', 'value': siciteDataId }))
            // 取消选择图标
            .append(unselectButton = $('<button/>', {
                'type': 'button',
                'class': 'btn btn-form-control ea-unselect',
                'html': '<svg viewBox="0 0 12 16" version="1.1" width="12" height="16" style="fill:currentColor;" aria-hidden="true"><path fill-rule="evenodd" d="M7.48 8l3.75 3.75-1.48 1.48L6 9.48l-3.75 3.75-1.48-1.48L4.52 8 .77 4.25l1.48-1.48L6 6.52l3.75-3.75 1.48 1.48L7.48 8z"></path></svg>',
                'click': function () {
                    tokenInput.val('');
                    idInput.val(Ea.Data.COMB_EMPTY).change();
                    toggleButton(false);
                }
            }))
            // 弹出选择图标
            .append(selectButton = $('<button/>', {
                    'type': 'button',
                    'class': 'btn btn-form-control',
                'html': '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32" width="10" height="10" fill="none" stroke="currentcolor" stroke-linecap="round" stroke-linejoin="round" stroke-width="2"><circle cx="7" cy="16" r="2"></circle><circle cx="16" cy="16" r="2"></circle><circle cx="25" cy="16" r="2"></circle></svg>',
                    'click': function () {
                        popHandler(table.island.id, data.id);
                    }
                }));

        if (siciteDataId !== Ea.Data.COMB_EMPTY) {
            tokenInput.val(island.dataTokenPool.get(targetEntitySn, siciteDataId));
        }
        hostToken = tokenInput.val() || '';
        toggleButton(siciteDataId !== Ea.Data.COMB_EMPTY);
        toggleInput(siciteDataId);
        this.$renderInputEvents(tokenInput, dataId);

        // 快捷下拉选择（按关键词查询目标表数据）
        var inquiryParams = {
            op: options.targetOperation,
            bf: hostBfield,
            hos: hostEntitySn,
            hosi: hostDataId
        };
        if (island) inquiryParams[$Ea.islandParamName] = island.id;

        var dropdown = new Ea.Data.CiteDropdown(dropdownMenuEl, {
            // 快捷项选中
            onSelect: function (value, token) {
                setSelected(value, token);
            },
            // 当前关键词
            keywordGetter: function () {
                return tokenInput.val();
            },
            // 当前选中数据Id
            currentIdGetter: function () {
                return idInput.val();
            },
            // 关键词查询
            query: function (keyword) {
                inquiry.query(keyword);
            }
        });
        var inquiry = new Ea.Data.SiciteInquiry($Ea.getIdTokensUrl, inquiryParams, function (result, isChanged) {
            dropdown.applyResult(result, isChanged);
        });

        dropdown.bind(tokenInput, {
            // 回车已由下拉选中时，阻止表格的光标移动或新增行
            onEnter: function (selected) {
                if (selected) self.$enterConsumed[dataId] = true;
            },
            // 失焦时，没做任何改变则恢复原来的Token
            onBlur: function () {
                if (idInput.val() != Ea.Data.COMB_EMPTY) {
                    tokenInput.val(hostToken);
                }
            }
        });

        // 切换按钮
        function toggleButton(enableUnselect) {
            if (enableUnselect) {
                unselectButton.show();
            } else {
                unselectButton.hide();
            }
        }

        // 
        function listenCallback(edata) {
            var dataId = edata.get(hostField);
            idInput.val(dataId);
            if (dataId === Ea.Data.COMB_EMPTY) tokenInput.val('');
            else tokenInput.val(island.dataTokenPool.get(targetEntitySn, dataId));
            hostToken = tokenInput.val() || '';
            toggleButton(dataId !== Ea.Data.COMB_EMPTY);
            toggleInput(dataId);
        }

        // 设置当前选中值与标志
        function setSelected(value, token) {
            if (island) island.dataTokenPool.set(Ea.Data.toDataKey(targetEntitySn, value), token);
            idInput.val(value).change();
            tokenInput.val(token || '');
            hostToken = tokenInput.val();
            toggleButton(value !== Ea.Data.COMB_EMPTY);
            toggleInput(value);
        }

        // 切换空值样式
        function toggleInput(value) {
            if (value === Ea.Data.COMB_EMPTY) tokenInput.addClass('ea-cite-null');
            else tokenInput.removeClass('ea-cite-null');
        }

        // 切换可编辑性
        function toggleEditable(dataId, editable) {
            if (editable) {
                // 可编辑
                tokenInput.prop("readonly", false);
                selectButton.prop("disabled", false);
                unselectButton.prop("disabled", false);
            } else {
                // 不可编辑
                tokenInput.prop("readonly", true);
                selectButton.prop("disabled", true);
                unselectButton.prop("disabled", true);
            }
            dropdown.setEnabled(editable);
        }
        toggleEditable(dataId, options.dynamicEditable ? data.getEditable(hostBfield) : options.writable);

        if (hostDataId) {
            island.observe(idInput, hostEntitySn, hostDataId, hostField);
            island.listen(hostEntitySn, hostDataId, hostField, listenCallback);
            island.listenDynamicEditing(hostEntitySn, hostDataId, hostBfield, toggleEditable);
        }
    },

    /**
    获取指定格子的当前值
    */
    getValues: function (dataId) {
        var results = {};
        results[this.fields[0] + ''] = this.find(dataId, 'input[type=\'hidden\']').val();
        return results;
    },

    /**
    设置格子的当前值
    */
    setValues: function (dataId, data) {
        this.find(dataId, 'input[type=\'hidden\']').val(data.get(this.fields[0]));
    },

    /**
     * 
     * @param {any} dataId
     * @param {any} editable
     */
    setEditable: function (dataId, editable) {
        //
    },

    /**
    激活指定行的单元格
    @method active
    @param dataId {String} 数据Id
    */
    active: function (dataId) {
        this.find(dataId, 'input[type=\'text\']').select();
    },

    /**
    指定单元格是否可激活（显示值输入框存在且非只读）
    @method isActivable
    @param dataId {String} 数据Id
    @return {Boolean} 是否可激活
    */
    isActivable: function (dataId) {
        var input = this.find(dataId, 'input[type=\'text\']');
        return input.length > 0 && !input.prop('readonly');
    },

    /**
    处理回车键
    @method processEnterKey
    @param event {jQuery.Event} 事件对象
    @param dataId {String} 数据Id
    @return {Boolean} 是否已进行处理
    */
    processEnterKey: function (event, dataId) {
        // 回车已被快捷下拉消费，不再移动光标或新增行
        if (this.$enterConsumed && this.$enterConsumed[dataId]) {
            this.$enterConsumed[dataId] = false;
            return true;
        }
        if (this.find(dataId, 'input[type=\'hidden\']').val() !== Ea.Data.COMB_EMPTY) return false;
        event.preventDefault();
        window[this.popupHandlerName](this.table.island.id, dataId);
        return true;
    }
});
