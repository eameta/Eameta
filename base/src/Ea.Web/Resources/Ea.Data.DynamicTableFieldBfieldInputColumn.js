/**
动态表格单实体字段型字段单输入框列基类
@namespace Ea
@class Ea.UI.DynamicTableFieldBfieldColumn
@constructor
@param options {Object} 列参数
*/
Ea.Data.DynamicTableFieldBfieldInputColumn = $.cls(Ea.Data.DynamicTableBfieldColumn, {
    /**
    构造函数
    */
    main: function (options) {
        this._super(options);
        this.entityFieldName = options.fields[0];
    },

    /**
    呈现表体格内容
    */
    renderBodyContent: function (td, dataId, data) {
        var options = this.options,
            fieldName = this.entityFieldName,
            bfield = options.bfield,
            entitySn = data.entitySn,
            island = this.table.island;

        var input = $('<input/>', {
            'type': 'text',
            'class': 'form-control ' + this.getInputCssName(),
            'value': data.get(this.entityFieldName)
        }).appendTo(td);

        this.$renderInputEvents(input, dataId);

        // 切换可编辑性
        function toggleEditable(editable) {
            if (editable) {
                // 可编辑
                input.attr("readonly", false);
            } else {
                // 不可编辑
                input.attr("readonly", 'on');
            }
        }
        toggleEditable(options.dynamicEditable ? data.getEditable(bfield) : options.writable);

        this.onInputRendered(td, input, dataId, data);
    },

    /**
     * 呈现input后调用
     * @param {any} td
     * @param {any} input
     * @param {any} dataId
     * @param {any} data
     */
    onInputRendered: function (td, input, dataId, data) {
        // 派生类实现
    },

    getInputCssName: function () {
        var css = [];
        switch (this.options.align) {
            case 'Center':
                css.push('text-center');
                break;

            case 'Right':
                css.push('text-end');
                break;

            default:
                css.push('text-start');
                break;
        }
        return css.join(' ');
    },

    /**
    是否为单元格内部控件内的光标移动，在按下方向键时，识别当时是单元格内编辑，还是单元格之间切换。
    @method isInternalCursorMovement
    @param dataId {String} 数据Id
    @param columnIndex {Number} 列索引
    @param left {Boolean} 为真则向左移动（为假则向右移动）
    */
    isInternalCursorMovement: function (dataId, left) {
        var input = this.find(dataId, 'input'),
            section = input.getSelection(),
            textLength = input.val().length;

        // 全选状态下，不处理内部光标移动
        if (section.length === textLength) {
            return false;
        }

        return left ? section.start > 0 : section.start < textLength;
    },

    /**
    激活指定行的单元格
    @method active
    @param dataId {String} 数据Id
    */
    active: function (dataId) {
        this.find(dataId, 'input').select();
    },

    /**
    指定单元格是否可激活（输入框存在且非只读）
    @method isActivable
    @param dataId {String} 数据Id
    @return {Boolean} 是否可激活
    */
    isActivable: function (dataId) {
        var input = this.find(dataId, 'input');
        return input.length > 0 && !input.prop('readonly');
    },

    /**
    设置指定格子的当前值
    */
    setValues: function (dataId, data) {
        this.find(dataId, 'input').val(data.get(this.entityFieldName));
    },

    /**
     * 设置格子的动态可编辑性
     * @param {any} dataId
     * @param {any} editable
     */
    setEditable: function (dataId, editable) {
        var input = this.find(dataId, 'input');
        if (editable) {
            input.prop("readonly", false);
        } else {
            input.prop("readonly", true);
        }
    },

    /**
    获取指定格子的当前值
    */
    getValues: function (dataId) {
        var values = {};
        values[this.entityFieldName] = this.find(dataId, 'input').val();
        return values;
    }
});