
/**
动态表格光标管理
@class Ea.Data.DynamicTableCursors
@constructor
@param table {Ea.Data.DynamicTable} 所属动态表格
@param tbodyElement {HTMLElement} 表体元素
*/
Ea.Data.DynamicTableCursors = function (table, tbodyElement) {

    var columns = table.columns,
        columnCount = columns.length,
        currentColumnIndex = -1,
        currentDataId = null,
        cursors = this;

    // 处理方向键
    tbodyElement.keydown(function (event) {
        //#if DEBUG
        //Ea.log(event.keyCode);
        //Ea.log(event);
        //#endif
        switch (event.keyCode) {
            // 向左移动
            case 37:
                cursors.left(event);
                break;

            // 向上移动
            case 38:
                cursors.up(event);
                break;

            // 向右移动
            case 39:
                cursors.right(event);
                break;

            // 向下移动
            case 40:
                cursors.down(event);
                break;
        }
    });

    // 处理回车键
    tbodyElement.keyup(function (event) {
        //#if DEBUG
        //Ea.log(event.keyCode);
        //Ea.log(event);
        //#endif

        if (event.keyCode !== 13)
            return;

        // 调用当前所在列的回车键处理，返回真则中止默认处理，否则继续默认处理
        if (columns[currentColumnIndex].processEnterKey(event, currentRowIndex)) return;

        // 调用默认的右移处理，当返回值为真时，创建新数据
        if (cursors.right(event)) table.create();
    });

    // 处理聚焦问题
    tbodyElement.focusin(function (event) {
        var target = $(event.target),
            tagName = event.target.tagName;
        var cell, dataId, columnIndex;

        if (tagName === 'TD' && target.attr('ea-column')) {
            cell = target;
        } else {
            cell = target.parents('td.eaDtCell');
        }

        dataId = cell.attr('ea-data-id');
        columnIndex = parseInt(cell.attr('ea-column'), 10);

        cursors.place(dataId, columnIndex);

        //Ea.log(dataId, columnIndex);
        //Ea.log(event.target);
        //Ea.log(target.prop('tagName'));
        //Ea.log(target.attr('tagName'));
    });

    /**
    设置当前位置
    */
    this.place = function (dataId, columnIndex) {
        currentDataId = dataId;
        currentColumnIndex = columnIndex;
        //#if DEBUG
        //Ea.log('Place: ' + Ea.stringify({ dataId: dataId, column: columnIndex }));
        //#endif
    };

    /**
    设置光标到指定行的第一个可激活格子
    */
    this.activeRow = function (dataId) {
        for (var columnIndex = 0; columnIndex < columnCount; columnIndex++) {
            if (table.isActivable(dataId, columnIndex)) {
                this.place(dataId, columnIndex);
                table.active(dataId, columnIndex);
                return;
            }
        }
    };

    /**
    向上移动
    */
    this.up = function (event) {
        if (!currentDataId) return;

        var row = tbodyElement.children('tr.row' + currentDataId).prev('tr');
        while (row.length) {
            var dataId = row.attr('ea-data-id');
            if (table.isActivable(dataId, currentColumnIndex)) {
                this.place(dataId, currentColumnIndex);
                table.active(dataId, currentColumnIndex);
                event.preventDefault();
                return;
            }
            row = row.prev('tr');
        }
    };

    /**
    向下移动
    */
    this.down = function (event) {
        if (!currentDataId) return;

        var row = tbodyElement.children('tr.row' + currentDataId).next('tr');
        while (row.length) {
            var dataId = row.attr('ea-data-id');
            if (table.isActivable(dataId, currentColumnIndex)) {
                this.place(dataId, currentColumnIndex);
                table.active(dataId, currentColumnIndex);
                event.preventDefault();
                return;
            }
            row = row.next('tr');
        }
    };

    /**
    向左移动
    */
    this.left = function (event) {

        // 判断是否是输入框内部字符间移动
        if (table.isInternalCursorMovement(currentDataId, currentColumnIndex, true)) return;

        if (!currentDataId) return;

        while (currentColumnIndex > 0) {
            currentColumnIndex--;
            if (table.isActivable(currentDataId, currentColumnIndex)) {
                table.active(currentDataId, currentColumnIndex);
                event.preventDefault();
                return;
            }
        }
    };

    /**
    向右移动
    @method right
    @param event {jQuery.Event} 触发事件
    @return 是否需要新增一行
    */
    this.right = function (event) {

        // 判断是否是输入框内部字符间移动
        if (table.isInternalCursorMovement(currentDataId, currentColumnIndex, false)) return false;

        if (!currentDataId) return;

        while (currentColumnIndex < columnCount - 1) {
            currentColumnIndex++;
            if (table.isActivable(currentDataId, currentColumnIndex)) {
                table.active(currentDataId, currentColumnIndex);
                event.preventDefault();
                return false;
            }
        }

        return true;
    };
};
