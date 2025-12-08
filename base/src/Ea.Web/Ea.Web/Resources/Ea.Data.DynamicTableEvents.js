
/**
动态表格事件管理器
*/
Ea.Data.DynamicTableEvents = function (table, island, entitySn) {

    /**
     * 列事件
     * @param {any} column
     * @param {any} bfield
     * @param {any} fields
     */
    function ColumnEvents(column, bfield, fields) {

        this.listen = function (dataId) {
            island.listen(entitySn, dataId, fields, callback);
            island.listenDynamicEditing(entitySn, dataId, bfield, toggleEditable)
        };

        function callback(data) {
            table.onModify(column.columnIndex, data);
        }

        function toggleEditable(dataId, editable) {
            table.onEditableChange(column.columnIndex, dataId, editable);
        }
    }

    // 列事件集
    var columns = [];

    /**
    加入列，分析列对应的字段
    */
    this.addColumn = function (column) {
        if (column.options.bfield) {
            columns.push(new ColumnEvents(column, column.options.bfield, column.options.fields));
        }
    };

    /**
     * 启动修改侦听，包括值变化和动态可编辑性变化
     */
    this.listenModify = function (dataId) {
        $.each(columns, function () {
            this.listen(dataId);
        });
    };
};


// 焦点管理
//