/**
动态表格
@namespace Ea
@class Ea.Data.DynamicTable
@constructor
@param island {Ea.Data.Island} 数据岛
@param entitySn {String} 数据表编号
@param clientId {String} 表格元素客户端标识
@param valueInputName {String} 值隐藏输入框的名称
@param columns {Array} 列参数集合
@param DynamicTableOptions {Object} 动态表格参数
@param initialDataJsons {Array} 待编辑的数据Json集合
@param initialDataTokenJsons {Object} 标识键值集合（DataKey为键，标识为值）
@param createInitials {Object} 创建初始值键值对
*/
Ea.Data.DynamicTable = function (island, entitySn, clientId, valueInputName, columns, DynamicTableOptions, initialDataJsons, initialDataTokenJsons, createInitials) {

    this.island = island;
    this.entitySn = entitySn;
    this.columns = columns;

    // 
    DynamicTableOptions = DynamicTableOptions || {};
    var table = this,
        tableElement = $('#' + clientId),
        tbodyElement = tableElement.find('tbody'),
        modifyEvents = new Ea.Data.DynamicTableEvents(table, island, entitySn),
        cursors = new Ea.Data.DynamicTableCursors(table, tbodyElement),
        tbodyHasEmptyRow = false;

    // 注册初始数据到数据岛
    var initialDataIds = [];
    $.each(initialDataJsons, function (i, initialDataJson) {
        var initialData = new Ea.Data.Edata(initialDataJson);
        island.edataPool.set(initialData);
        initialDataIds.push(initialData.id);
    });

    // 注册初始标识到数据岛
    $.each(initialDataTokenJsons, function (dataKey, token) {
        island.dataTokenPool.set(dataKey, token);
    });

    // 初始化各列
    $.each(columns, function (index, column) {
        column.table = table;
        column.tableId = clientId;
        column.columnIndex = index;
        column.tbodyElement = tbodyElement;
        column.initialize();
        modifyEvents.addColumn(column);
    });

    // 按最新的顺序排序
    function reorder() {
        var datas = [];
        var trs = {};
        tbodyElement.children('tr').each(function () {
            var tr = $(this), dataId = tr.attr('ea-data-id'), data = island.edataPool.get(entitySn, dataId);
            datas.push(data);
            trs[dataId] = tr;
        });
        // 排序
        datas.sort(getSort);
        // 按新顺序调整行
        $.each(datas, function () {
            var dataId = this.id;
            tbodyElement.append(trs[dataId]);
        });
    }

    function getSort(data1, data2) {
        var priorityOptions = DynamicTableOptions.priority;
        if (priorityOptions) {
            var priority1, priority2;
            if (priorityOptions.type === 'Int32') {
                priority1 = Number.parseInt(data1.currents[priorityOptions.field]);
                priority2 = Number.parseInt(data2.currents[priorityOptions.field]);
            } else {
                priority1 = Number.parseFloat(data1.currents[priorityOptions.field]);
                priority2 = Number.parseFloat(data2.currents[priorityOptions.field]);
            }
            if (priority1 != priority2) {
                return priority2 - priority1;
            }
        }
        return data1.id < data2.id ? -1 : 1;
    }

    /**
    光标管理器
    @property cursors {Ea.Data.DynamicTableCursors}
    */
    this.cursors = cursors;

    /**
    呈现表格（表体部分）
    @method render
    */
    this.render = function () {
        var edataPool = island.edataPool;
        if (initialDataIds.length === 0) {
            // 没有数据时，呈现一个空行用于提示
            renderEmptyRow();
        } else {
            // 正常呈现
            $.each(initialDataIds, function () {
                var dataId = this;
                if (dataId) {
                    renderRow(dataId, edataPool.get(entitySn, dataId));

                    // 侦听修改和删除
                    modifyEvents.listenModify(dataId);
                    island.listenDelete(entitySn, dataId, onDelete);
                }
            });
            tbodyHasEmptyRow = false;
        }
        return this;
    };

    /*
    呈现空行
    @method renderEmptyRow
    */
    function renderEmptyRow() {
        /*
        var writer = [];
        writer.push('<tr>');
        var colspan = columns.length
            + (DynamicTableOptions.operationColumn ? 1 : 0);
        writer.push('<td colspan="');
        writer.push(colspan);
        writer.push('" class="text-center" onclick="');
        writer.push(clientId);
        writer.push('.create()"><div class="form-control"><div></td>');
        writer.push("</tr>");
        tbodyElement.append(writer.join(''));
        tbodyHasEmptyRow = true;
        */
    }

    /*
    构建一行
    @method buildRowHtml
    @param dataId 数据Id
    @param data {Ea.Data.Edata} 数据
    @param rowIndex {Number} 行索引，不指定则添加到末尾
    */
    function renderRow(dataId, data, rowIndex) {
        var tr = $('<tr/>', {
            // 方便查找
            'class': 'row' + dataId,
            'ea-data-id': dataId
        });

        if (rowIndex !== null && rowIndex !== undefined) {
            var targetRow = tbodyElement.children('tr').get(rowIndex);
            if (targetRow) {
                tr.insertBefore(targetRow);
            } else {
                tr.appendTo(tbodyElement);
            }
        } else {
            tr.appendTo(tbodyElement);
        }

        //Ea.log(columns);
        // 在开头呈现操作列
        if (DynamicTableOptions.operationColumn && DynamicTableOptions.operationColumn.first) {
            buildOperationColumn(tr, DynamicTableOptions.operationColumn, data);
        }

        $.each(columns, function () {
            this.renderBody(tr, dataId, data);
        });

        // 在结尾呈现操作列
        if (DynamicTableOptions.operationColumn && !DynamicTableOptions.operationColumn.first) {
            buildOperationColumn(tr, DynamicTableOptions.operationColumn, data);
        }

        // 侦听优先级数，用于响应排序
        if (DynamicTableOptions.priority) {
            island.listen(entitySn, dataId, [DynamicTableOptions.priority.field], function () {
                reorder();
            });
        }
    }

    /**
     * 构建操作格
     */
    function buildOperationColumn(tr, columnOptions, data) {
        var button;
        $('<td/>', {
                'class': 'operation-column'
            }).appendTo(tr)
            .append(button = $('<button/>', {
                'type': 'button',
                'class': 'delete',
                'html': '<svg viewBox="0 0 12 16" version="1.1" width="12" height="16" style="fill:currentColor;" aria-hidden="true"><path fill-rule="evenodd" d="M7.48 8l3.75 3.75-1.48 1.48L6 9.48l-3.75 3.75-1.48-1.48L4.52 8 .77 4.25l1.48-1.48L6 6.52l3.75-3.75 1.48 1.48L7.48 8z"></path></svg>',
                'click': function () {
                    table.$delete(data.id);
                }
            }));

        // 动态条件控制删除按钮
        if (DynamicTableOptions.deleting) {
            // IslandCalcInstruction
            var instruction = {
                'type-id': '038b028ecfdf014291225efcb177f0e0',
                'DataKey': entitySn + '.' + data.id,
                'Expression': DynamicTableOptions.deleting.condition
            };
            instruction.Key = instruction.Expression + '|' + instruction.DataKey;

            // 根据条件结果设置删除按钮
            function setDeletingButton(value) {
                if (value) {
                    button.show();
                } else {
                    button.hide();
                }
            }
            island.calc(entitySn, data.id, DynamicTableOptions.deleting.dependentFields, instruction, setDeletingButton);
            // 初始值
            setDeletingButton(data.get(DynamicTableOptions.deleting.condition));
        }
    }

    /**
     * 获取优先级数（用于逆序排序）
     * @param {any} priorityOptions
     * @param {any} data
     */
    function getPriority(priorityOptions, data) {
        var priorityString = data.currents[priorityOptions.field];
        if (priorityOptions.type === 'Int32')
            return Number.parseInt(priorityString);
        else if (priorityOptions.type === 'String')
            return priorityString;
        else
            return Number.parseFloat(priorityString);
    }

    /*
    创建数据后回调，呈现一行，并处理焦点
    */
    function onCreated(data) {
        //Ea.log('--- onCreated ---');
        //Ea.log(data);
        if (tbodyHasEmptyRow) {
            tbodyElement.empty();
            tbodyHasEmptyRow = false;
        }

        var dataId = data.id,
            entitySn = data.entitySn;
        // 找到插入点
        if (DynamicTableOptions.priority) {
            // 按优先级数，找到一个小于当前优先级数
            var rowInsertAt = null;
            var priority = getPriority(DynamicTableOptions.priority, data);
            tbodyElement.children('tr').each(function (index) {
                var tr = $(this),
                    itemDataId = tr.attr('ea-data-id'),
                    itemData = island.edataPool.get(entitySn, itemDataId),
                    itemPriority = getPriority(DynamicTableOptions.priority, itemData);
                if (priority > itemPriority) {
                    rowInsertAt = index;
                    return false;
                }
            });
            renderRow(dataId, data, rowInsertAt);
        } else {
            // 加入到最后
            renderRow(dataId, data);
        }

        // 侦听修改和删除
        modifyEvents.listenModify(dataId);
        island.listenDelete(entitySn, dataId, onDelete);
    }

    /*
    修改后回调
    */
    this.onModify = function (columnIndex, data) {
        var dataId = data.id;
        //#if DEBUG
        //Ea.log('onModify column ' + columnIndex + ' dataId ' + dataId + '.');
        //#endif
        columns[columnIndex].setValues(dataId, data);
    };

    /**
     * 可编辑性变化时调用
     * @param {any} columnIndex
     * @param {any} dataId
     * @param {any} editable
     */
    this.onEditableChange = function (columnIndex, dataId, editable) {
        columns[columnIndex].setEditable(dataId, editable);
    };

    /*
    删除后回调
    */
    function onDelete(data) {
        var dataId = data.id;
        tbodyElement.find('.row' + dataId).remove();
        // 完全删空之后，呈现空行提示
        if (tbodyElement.children('tr').length === 0)
            renderEmptyRow();
    }

    /**
    当单元格内容输入发生变化时调用
    @method onCellChange
    @param dataId {String} 数据Id
    @param columnIndex {Number} 列索引
    */
    this.onCellChange = function (dataId, columnIndex) {
        var column = columns[columnIndex],
            values = column.getValues(dataId);
        island.updateEdataByClient(entitySn, dataId, values);
    };

    /**
    点击输入框时，第一次是全选，第二次就变为光标方式编辑
    */
    this.onInputClick = function (dataId, columnIndex) {
        var column = columns[columnIndex],
            input = column.find(dataId, 'input'),
            section = input.getSelection(),
            textLength = input.val().length;
        if (section.length != textLength) input.select();
    };

    /**
    创建新数据
    @method create
    */
    this.create = function () {
        var options = {};
        if (DynamicTableOptions.deleting) {
            options.deletingPrecondition = DynamicTableOptions.deleting.condition;
        }
        island.create(entitySn, createInitials, options);
    };

    /**
    删除指定行的数据
    @method $delete
    @param dataId {String} 数据Id
    */
    this.$delete = function (dataId) {
        island.$delete(entitySn, dataId);
    };

    /**
    收集数据
    @method collect
    @return {Object} 数据的Json形式
    */
    this.collect = function () {
        var dataList = [];
        tbodyElement.children('tr').each(function () {
            var dataId = $(this).attr('ea-data-id');
            var data = island.edataPool.get(entitySn, dataId);
            collectRow(dataId, data);
            dataList.push([data.status, data.currents]);
        });
        //Ea.log(dataList);
        return dataList;
    };

    /*
    收集一行数据
    */
    function collectRow(dataId, data) {
        $.each(columns, function (columnIndex, column) {
            var keyValues = column.getValues(dataId);
            //Ea.log(keyValues);
            if (keyValues) {
                data.set(keyValues);
            }
        });
    }

    /**
    指定位置的单元格是否可激活
    @method isActivable
    */
    this.isActivable = function (dataId, columnIndex) {
        return true;
    };

    /**
    是否为单元格内部控件内的光标移动，在按下方向键时，识别当时是单元格内编辑，还是单元格之间切换。
    @method isInternalCursorMovement
    @param dataId {String} 数据Id
    @param columnIndex {Number} 列索引
    @param left {Boolean} 为真则向左移动（为假则向右移动）
    */
    this.isInternalCursorMovement = function (dataId, columnIndex, left) {
        return columns[columnIndex].isInternalCursorMovement(dataId, left);
    };

    /**
    激活指定位置的单元格
    @method focus
    @param dataId {String} 数据Id
    @param columnIndex {Number} 列索引
    */
    this.active = function (dataId, columnIndex) {
        columns[columnIndex].active(dataId);
    };

    // 侦听新增
    island.listenCreate(entitySn, onCreated);

    // 提交前收集数据写入隐藏字段中
    var collectEventName = Ea.uniqueId();
    window[collectEventName] = function () {
        $("input[name='" + valueInputName + "']").val(Ea.stringify(table.collect()));
        return true;
    };
    Ea.Pages.bindSubmitEvent(clientId, collectEventName);
};
