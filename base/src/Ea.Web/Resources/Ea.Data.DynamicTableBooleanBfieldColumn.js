
/**
动态表格布尔字段列基类
@namespace Ea
@class Ea.Data.DynamicTableBooleanBfieldColumn
@constructor
@param options {Object} 列参数
*/
Ea.Data.DynamicTableBooleanBfieldColumn = $.cls(Ea.Data.DynamicTableColumn, {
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

        var checkbox = $('<input/>', {
            'type': 'checkbox',
            'class': 'form-check-input',
            'checked': data.get(fieldName)
        }).appendTo(td);

        // 
        function listenCallback(edata) {
            checkbox.get(0).checked = edata.get(fieldName);
        }

        // 切换可编辑性
        this.setEditable(dataId, options.dynamicEditable ? data.getEditable(bfield) : options.writable);

        if (dataId) {
            island.observeListen(checkbox, entitySn, dataId, fieldName, listenCallback);
            //island.listenDynamicEditing(entitySn, dataId, bfield, toggleEditable);
        }
    },

    /**
     * 
     * @param {any} dataId
     * @param {any} data
     */
    setValues: function (dataId, data) {
        //
    },

    /**
    激活指定行的单元格
    @method active
    @param dataId {String} 数据Id
    */
    active: function (dataId) {
        this.find(dataId, 'input').focus();
    },

    /**
    指定单元格是否可激活（复选框存在且非禁用）
    @method isActivable
    @param dataId {String} 数据Id
    @return {Boolean} 是否可激活
    */
    isActivable: function (dataId) {
        var checkbox = this.find(dataId, 'input');
        return checkbox.length > 0 && !checkbox.prop('disabled');
    },

    /**
     * 
     * @param {any} dataId
     * @param {any} editable
     */
    setEditable: function (dataId, editable) {
        var checkbox = this.find(dataId, 'input');
        if (editable) {
            // 可编辑
            checkbox.prop("disabled", false);
        } else {
            // 不可编辑
            checkbox.prop("disabled", 'on');
        }
    }
});
