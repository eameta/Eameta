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
        rowNumberColumnEnable = DynamicTableOptions.rowNumberColumn === true,
        // 顺序数字段配置（如 ChildBfield 子表按 OrdinalBfieldName 排序时下发）；
        // 已配置 priority（优先级逆序排序）时不再启用顺序数行序能力，避免两套排序语义冲突
        ordinalOptions = (!DynamicTableOptions.priority) ? DynamicTableOptions.ordinal : null,
        ordinalField = ordinalOptions ? ordinalOptions.field : null,
        ordinalIntegral = ordinalOptions && /^(S?Byte|U?Int16|U?Int32|U?Int64)$/.test(ordinalOptions.type || ''),
        // 右键“插入”的落点：插入到该行之前
        pendingInsertBeforeDataId = null,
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
            var tr = $(this), dataId = tr.attr('ea-data-id');
            // 提示空行没有数据标识，不参与排序
            if (!dataId) return;
            datas.push(island.edataPool.get(entitySn, dataId));
            trs[dataId] = tr;
        });
        // 排序
        datas.sort(getSort);
        // 按新顺序调整行
        $.each(datas, function () {
            var dataId = this.id;
            tbodyElement.append(trs[dataId]);
        });
        refreshRowNumbers();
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
    表格大小（行集合）变化后通知表格行为：冻结列需按新的行重建冻结格集合
    @method notifyTableSizeChanged
    */
    function notifyTableSizeChanged() {
        tableElement.trigger('eatableresize');
    }

    /**
    呈现表格（表体部分）
    @method render
    */
    this.render = function () {
        var edataPool = island.edataPool;
        // 清掉可能残留的提示空行，避免与本次呈现的数据行并存
        clearEmptyRow();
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
        // 顺序数字段为空的历史数据，按当前显示顺序补齐 1..N
        normalizeOrdinalOnRender();
        refreshRowNumbers();
        notifyTableSizeChanged();
        return this;
    };

    /*
    清除提示空行
    @method clearEmptyRow
    */
    function clearEmptyRow() {
        tbodyElement.children('tr.ea-empty-row').remove();
        tbodyHasEmptyRow = false;
    }

    /*
    呈现提示空行：表格没有数据时提示“点击本行或表头“+”新增数据”，点击本行即新增数据
    @method renderEmptyRow
    */
    function renderEmptyRow() {
        if (tbodyHasEmptyRow) return;
        clearEmptyRow();

        // 跨全部列：数据列 + 行号列 + 操作列（与表头列的构成保持一致）
        var colspan = columns.length
            + (rowNumberColumnEnable ? 1 : 0)
            + (DynamicTableOptions.operationColumn ? 1 : 0);
        var tip = Ea.$$.Data.DynamicTable.ADD_ROW_TIP;

        $('<tr/>', {
            'class': 'ea-empty-row',
            'title': tip
        }).append($('<td/>', {
            'class': 'text-center',
            'colspan': colspan,
            'html': '<div class="form-control ea-empty-row-tip">' + Ea.escapeHtml(tip) + '</div>'
        })).appendTo(tbodyElement).on('click', function () {
            // 与表头“+”按钮一致：新增数据
            table.create();
        });

        tbodyHasEmptyRow = true;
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

        //log.debug(columns);
        // 在开头呈现行号列
        if (rowNumberColumnEnable) {
            $('<td/>', {
                'class': 'row-number-column'
            }).appendTo(tr);
        }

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
    刷新行号列：从 1 开始，按表格当前显示顺序重新编号
    */
    function refreshRowNumbers() {
        if (!rowNumberColumnEnable) return;
        var number = 0;
        tbodyElement.children('tr').each(function () {
            // 提示空行不参与行号编号
            if (!$(this).attr('ea-data-id')) return;
            $(this).children('td.row-number-column').text(++number);
        });
    }

    /**
    顺序数（Ordinal）支持
    规则：升序排列，初始值 1、2、3…（步长 1）；新增默认追加到末尾（当前最大顺序数 + 1）；
    插入/上移/下移采用高精度均值（如 2、3 之间插入取 2.5，即 (2+3)/2）；
    整型顺序数字段，或小数区间已无法再细分时，整表按当前显示顺序重排为 1..N。
    */

    // 查找行
    function findRowTr(dataId) {
        var found = null;
        tbodyElement.children('tr').each(function () {
            if ($(this).attr('ea-data-id') === dataId) {
                found = $(this);
                return false;
            }
        });
        return found;
    }

    // 读取某行数据的顺序数（无有效值返回 null；提示空行没有数据标识）
    function getOrdinal(dataId) {
        if (!ordinalField || !dataId) return null;
        var data = island.edataPool.get(entitySn, dataId);
        var value = data && data.currents ? data.currents[ordinalField] : null;
        if (value === null || value === undefined || value === '') return null;
        var number = Number(value);
        return Number.isNaN(number) ? null : number;
    }

    // 消除浮点误差（保留 15 位有效数字）
    function roundOrdinal(value) {
        if (Number.isInteger(value)) return value;
        return Number(value.toPrecision(15));
    }

    // 写入某行数据的顺序数（写入数据岛并同步；提示空行没有数据标识）
    function setOrdinal(dataId, ordinal) {
        if (!ordinalField || !dataId) return;
        var values = {};
        values[ordinalField] = roundOrdinal(ordinal);
        island.updateEdataByClient(entitySn, dataId, values);
    }

    // 当前显示行的最大顺序数（无数据时为 0）
    function maxOrdinal() {
        var max = 0;
        tbodyElement.children('tr').each(function () {
            var dataId = $(this).attr('ea-data-id');
            // 提示空行不参与
            if (!dataId) return;
            var ordinal = getOrdinal(dataId);
            if (ordinal !== null && ordinal > max) {
                max = ordinal;
            }
        });
        return max;
    }

    // 是否存在顺序数为空的行
    function hasEmptyOrdinalRow() {
        if (!ordinalField) return false;
        var empty = false;
        tbodyElement.children('tr').each(function () {
            var dataId = $(this).attr('ea-data-id');
            // 提示空行不参与
            if (!dataId) return;
            if (getOrdinal(dataId) === null) {
                empty = true;
                return false;
            }
        });
        return empty;
    }

    // 整表按当前显示顺序重排为 1..N（从 1 开始、步长 1）
    function renumberAllRows() {
        if (!ordinalField) return;
        var ordinal = 0;
        tbodyElement.children('tr').each(function () {
            var dataId = $(this).attr('ea-data-id');
            // 提示空行不参与重排
            if (!dataId) return;
            setOrdinal(dataId, ++ordinal);
        });
    }

    // 初次渲染后规范化：存在空顺序数时按显示顺序补齐 1..N
    function normalizeOrdinalOnRender() {
        if (ordinalField && hasEmptyOrdinalRow()) {
            renumberAllRows();
        }
    }

    // 把行移动到目标行的前面/后面
    function moveRowTo(tr, targetTr, before) {
        if (!tr || !targetTr || !targetTr.length || tr[0] === targetTr[0]) return;
        if (before) {
            tr.insertBefore(targetTr);
        } else {
            tr.insertAfter(targetTr);
        }
    }

    // 上移：把行移动到上一行之前（取上一行与上上行之间的均值；无上上行即移到第一行之前，取 0 与上一行顺序数的中间值）
    function moveRowUp(dataId) {
        var tr = findRowTr(dataId),
            prev = tr ? tr.prev('tr') : null;
        if (!tr || !prev || !prev.length) return false;

        var prevOrdinal = getOrdinal(prev.attr('ea-data-id'));
        if (ordinalIntegral || prevOrdinal === null) {
            moveRowTo(tr, prev, true);
            renumberAllRows();
            refreshRowNumbers();
            return true;
        }

        var prevPrev = prev.prev('tr');
        var newOrdinal;
        if (prevPrev.length) {
            var prevPrevOrdinal = getOrdinal(prevPrev.attr('ea-data-id'));
            if (prevPrevOrdinal === null) {
                moveRowTo(tr, prev, true);
                renumberAllRows();
                refreshRowNumbers();
                return true;
            }
            newOrdinal = (prevPrevOrdinal + prevOrdinal) / 2;
            // 区间已无法再细分（浮点精度耗尽），整表重排
            if (newOrdinal <= prevPrevOrdinal || newOrdinal >= prevOrdinal) {
                moveRowTo(tr, prev, true);
                renumberAllRows();
                refreshRowNumbers();
                return true;
            }
        } else {
            // 移到第一行之前：取 0 与第一行顺序数的中间值（如第一行是 1 则新值为 0.5）
            newOrdinal = prevOrdinal / 2;
        }

        moveRowTo(tr, prev, true);
        setOrdinal(dataId, newOrdinal);
        refreshRowNumbers();
        return true;
    }

    // 下移：把行移动到下一行之后（取下一行与下下行之间的均值；无下下行则取下一行顺序数 + 1）
    function moveRowDown(dataId) {
        var tr = findRowTr(dataId),
            next = tr ? tr.next('tr') : null;
        if (!tr || !next || !next.length) return false;

        var nextOrdinal = getOrdinal(next.attr('ea-data-id'));
        if (ordinalIntegral || nextOrdinal === null) {
            moveRowTo(tr, next, false);
            renumberAllRows();
            refreshRowNumbers();
            return true;
        }

        var nextNext = next.next('tr');
        var newOrdinal;
        if (nextNext.length) {
            var nextNextOrdinal = getOrdinal(nextNext.attr('ea-data-id'));
            if (nextNextOrdinal === null) {
                moveRowTo(tr, next, false);
                renumberAllRows();
                refreshRowNumbers();
                return true;
            }
            newOrdinal = (nextOrdinal + nextNextOrdinal) / 2;
            // 区间已无法再细分，整表重排
            if (newOrdinal <= nextOrdinal || newOrdinal >= nextNextOrdinal) {
                moveRowTo(tr, next, false);
                renumberAllRows();
                refreshRowNumbers();
                return true;
            }
        } else {
            newOrdinal = nextOrdinal + 1;
        }

        moveRowTo(tr, next, false);
        setOrdinal(dataId, newOrdinal);
        refreshRowNumbers();
        return true;
    }

    // 在当前行之前插入新数据（create 异步完成，在 onCreated 中落位与装填顺序数）
    function insertBeforeRow(targetDataId) {
        pendingInsertBeforeDataId = targetDataId;
        table.create();
    }

    // 新行创建完成（onCreated）后处理顺序数：插入到指定行之前，否则追加到末尾
    function handleCreatedOrdinal(data) {
        if (!ordinalField) return;
        var dataId = data.id,
            tr = findRowTr(dataId);
        if (!tr) return;

        var targetDataId = pendingInsertBeforeDataId;
        pendingInsertBeforeDataId = null;

        if (targetDataId) {
            var targetTr = findRowTr(targetDataId);
            if (targetTr && targetTr.length) {
                if (ordinalIntegral) {
                    moveRowTo(tr, targetTr, true);
                    renumberAllRows();
                    return;
                }

                var targetOrdinal = getOrdinal(targetDataId);
                var prevTr = targetTr.prev('tr');
                var newOrdinal;
                if (prevTr.length) {
                    var prevOrdinal = getOrdinal(prevTr.attr('ea-data-id'));
                    if (prevOrdinal === null || targetOrdinal === null) {
                        moveRowTo(tr, targetTr, true);
                        renumberAllRows();
                        return;
                    }
                    newOrdinal = (prevOrdinal + targetOrdinal) / 2;
                    // 无法细分则整表重排
                    if (newOrdinal <= prevOrdinal || newOrdinal >= targetOrdinal) {
                        moveRowTo(tr, targetTr, true);
                        renumberAllRows();
                        return;
                    }
                } else {
                    // 插入到第一行之前：取 0 与目标行顺序数的中间值（如目标行是 1 则新值为 0.5）
                    newOrdinal = targetOrdinal / 2;
                }

                moveRowTo(tr, targetTr, true);
                setOrdinal(dataId, newOrdinal);
                return;
            }
        }

        // 默认追加到末尾：顺序数应大于同一主表分组内其它行的最大顺序数（逐条 1、2、3…）。
        // 服务端创建时(IslandSync)可能已装填(按数据库最大 + 1)，但当同批存在多行尚未落库的新增时，
        // 它们会被装成相同值，因此这里以表内所见为准重新归一：仅当自身不是“其它行最大 + 1”时再写入。
        var max = 0;
        tbodyElement.children('tr').each(function () {
            var otherDataId = $(this).attr('ea-data-id');
            if (otherDataId === dataId) return;
            var otherOrdinal = getOrdinal(otherDataId);
            if (otherOrdinal !== null && otherOrdinal > max) {
                max = otherOrdinal;
            }
        });
        var appendedOrdinal = max + 1;
        if (getOrdinal(dataId) !== appendedOrdinal) {
            setOrdinal(dataId, appendedOrdinal);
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
        //log.debug('--- onCreated ---');
        //log.debug(data);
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

        // 为新行装填顺序数（插入到指定行之前或追加到末尾）
        handleCreatedOrdinal(data);

        // 侦听修改和删除
        modifyEvents.listenModify(dataId);
        island.listenDelete(entitySn, dataId, onDelete);
        refreshRowNumbers();
        // 新增行已呈现，重建冻结格集合（在光标激活前完成）
        notifyTableSizeChanged();

        // 将光标移到新行的第一个可激活单元格
        cursors.activeRow(dataId);
    }

    /*
    修改后回调
    */
    this.onModify = function (columnIndex, data) {
        var dataId = data.id;
        //#if DEBUG
        //log.debug('onModify column ' + columnIndex + ' dataId ' + dataId + '.');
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
        refreshRowNumbers();
        notifyTableSizeChanged();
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
            // 提示空行没有数据标识，不参与数据收集
            if (!dataId) return;
            var data = island.edataPool.get(entitySn, dataId);
            collectRow(dataId, data);
            dataList.push([data.status, data.currents]);
        });
        //log.debug(dataList);
        return dataList;
    };

    /*
    收集一行数据
    */
    function collectRow(dataId, data) {
        $.each(columns, function (columnIndex, column) {
            var keyValues = column.getValues(dataId);
            //log.debug(keyValues);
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
        return columns[columnIndex].isActivable(dataId);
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

    // 行号列右键菜单（上移 / 下移 / 插入），仅在启用了行号列且配置了顺序数字段时提供
    var rowNumberMenu = null,
        menuDataId = null;

    function hideRowNumberMenu() {
        if (rowNumberMenu) rowNumberMenu.hide();
        menuDataId = null;
    }

    function showRowNumberMenu(dataId, pageX, pageY) {
        var tr = findRowTr(dataId);
        if (!tr) return;
        if (!rowNumberMenu) {
            rowNumberMenu = $('<div/>', { 'class': 'row-number-column-menu' }).css({
                'position': 'fixed',
                'z-index': 9999,
                'display': 'none',
                'min-width': '96px',
                'padding': '4px 0',
                'background': '#ffffff',
                'border': '1px solid #d0d7de',
                'border-radius': '4px',
                'box-shadow': '0 4px 12px rgba(0, 0, 0, 0.15)',
                'font-size': '13px',
                'user-select': 'none'
            }).appendTo('body');

            rowNumberMenu.on('click', '[data-action]', function () {
                var action = $(this).attr('data-action'),
                    currentDataId = menuDataId;
                hideRowNumberMenu();
                if (!currentDataId) return;
                if (action === 'up') {
                    moveRowUp(currentDataId);
                } else if (action === 'down') {
                    moveRowDown(currentDataId);
                } else if (action === 'insert') {
                    insertBeforeRow(currentDataId);
                }
            });

            $('body').on('mousedown', function (event) {
                if (rowNumberMenu && !rowNumberMenu.is(event.target) && rowNumberMenu.has(event.target).length === 0) {
                    hideRowNumberMenu();
                }
            });
            $(document).on('keydown', function (event) {
                if (event.key === 'Escape') hideRowNumberMenu();
            });
        }

        menuDataId = dataId;

        var prev = tr.prev('tr'),
            next = tr.next('tr');
        var items = [
            { 'action': 'up', 'label': '上移', 'disabled': !prev || !prev.length },
            { 'action': 'down', 'label': '下移', 'disabled': !next || !next.length },
            { 'action': 'insert', 'label': '前插入', 'disabled': false }
        ];

        rowNumberMenu.empty();
        $.each(items, function (i, item) {
            var itemElement = $('<div/>', {
                'data-action': item.action,
                'html': item.label
            }).css({
                'padding': '6px 14px',
                'cursor': item.disabled ? 'default' : 'pointer',
                'color': item.disabled ? '#a0a0a0' : '#333333'
            });
            if (!item.disabled) {
                (function (element) {
                    element.hover(function () { element.css('background', '#f0f4f8'); },
                        function () { element.css('background', 'transparent'); });
                })(itemElement);
            }
            rowNumberMenu.append(itemElement);
        });

        var menuWidth = rowNumberMenu.outerWidth() || 96,
            menuHeight = rowNumberMenu.outerHeight() || 0;
        rowNumberMenu.css({
            'left': Math.min(pageX, window.innerWidth - menuWidth - 4),
            'top': Math.min(pageY, window.innerHeight - menuHeight - 4),
            'display': 'block'
        });
    }

    if (rowNumberColumnEnable && ordinalOptions) {
        tbodyElement.on('contextmenu', 'td.row-number-column', function (event) {
            var dataId = $(this).closest('tr').attr('ea-data-id');
            if (!dataId) return;
            event.preventDefault();
            showRowNumberMenu(dataId, event.pageX, event.pageY);
        });
    }

    // 侦听新增
    island.listenCreate(entitySn, onCreated);

    // 提交前收集数据写入隐藏字段中
    let collectEventName = Ea.uniqueId();
    window[collectEventName] = function () {
        $("input[name='" + valueInputName + "']").val(Ea.stringify(table.collect()));
        return true;
    };
    Ea.Pages.bindSubmitEvent(clientId, collectEventName);
};
