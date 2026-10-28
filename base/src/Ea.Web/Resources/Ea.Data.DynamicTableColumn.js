/**
动态表格列基类
@namespace Ea
@class Ea.Data.DynamicTableColumn
@constructor
@param options {Object} 列参数
*/
Ea.Data.DynamicTableColumn = $.cls({
    // 构造函数
    main: function (options) {
        this.options = options;
        //log.debug(options);
    },

    /**
    初始化
    */
    initialize: function () { },

    /**
    呈现表体格
    @method renderBody
    @param writer {Array} HTML写入器
    */
    renderBody: function (tr, dataId, data) {
        var td = $('<td/>', {
            'class': 'eaDtCell cell' + dataId + '-' + this.columnIndex + ' ' + this.options.css,
            'style': this.options.style,
            'ea-data-id': dataId,
            'ea-column': this.columnIndex
        }).appendTo(tr);

        this.renderBodyContent(td, dataId, data);
    },

    /**
    呈现表体格内容
    @method renderHeadContent
    @param td {Array} 所属格子
    */
    renderBodyContent: function (td, dataId, data) {
        td.html('&nbsp;');
    },

    /**
    在写入器中加入Input对应的所有事件侦听
    */
    $renderInputEvents: function (input, dataId) {
        this.$renderOnChange(input, dataId);

        var table = this.table;
        var columnIndex = this.columnIndex;
        input.click(function () {
            table.onInputClick(dataId, columnIndex);
        });
    },

    /**
    在写入器中加入onchange事件侦听
    */
    $renderOnChange: function (input, dataId) {
        var table = this.table;
        var columnIndex = this.columnIndex;
        input.change(function () {
            table.onCellChange(dataId, columnIndex);
        });
    },

    /**
    查找指定表格内的元素
    @method find
    @param dataId {String} 数据Id
    @param expr {String} 搜索表达式
    @return {jQuery} 搜索结果
    */
    find: function (dataId, expr) {
        var cell = this.tbodyElement.find('.cell' + dataId + '-' + this.columnIndex);
        return expr ? cell.find(expr) : cell;
    },

    /**
    是否为单元格内部控件内的光标移动，在按下方向键时，识别当时是单元格内编辑，还是单元格之间切换。
    @method isInternalCursorMovement
    @param dataId {String} 数据Id
    @param left {Boolean} 为真则向左移动（为假则向右移动）
    */
    isInternalCursorMovement: function (dataId) {
        return false;
    },

    /**
    激活指定行的单元格
    @method active
    @param dataId {String} 数据Id
    */
    active: function (dataId) {
        // 派生类实现具体功能
        //this.find(dataId).focus();
    },

    /**
    指定数据行上的本列单元格是否可激活（即拥有可聚焦的编辑控件且当前可编辑）
    @method isActivable
    @param dataId {String} 数据Id
    @return {Boolean} 是否可激活
    */
    isActivable: function (dataId) {
        // 派生类按具体的编辑控件与可编辑状态实现
        return false;
    },

    /**
    收集数据
    */
    collect: function (dataId, data) {
        // 派生类中实现当前数据的收集
    },

    /**
    设置格子的当前值集合
    */
    setValues: function (dataId, data) {
        // 派生类实现，设置格子的当前值集合
    },

    /**
     * 设置格子的动态可编辑性
     * @param {any} dataId
     * @param {any} editable
     */
    setEditable: function (dataId, editable) {
        // 派生类实现，设置格子的动态可编辑性
    },

    /**
    获取指定行格子的当前值
    */
    getValues: function (dataId) {
        // 派生类实现，获取格子的当前值集合
    },

    /**
    处理回车键
    @method processEntryKey
    @param event {jQuery.Event} 事件对象
    @param dataId {String} 数据Id
    @return {Boolean} 是否已进行处理
    */
    processEnterKey: function (event, dataId) {
        return false;
    }
});
