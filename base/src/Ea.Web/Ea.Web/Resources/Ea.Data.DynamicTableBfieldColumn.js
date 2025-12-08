/**
 * 动态表格字段列基类
 * @namespace Ea.Data
 * @class Ea.Data.DynamicTableBfieldColumn
 * @constructor
 * @param options {Object} 列参数
 */
Ea.Data.DynamicTableBfieldColumn = $.cls(Ea.Data.DynamicTableColumn, {
    /**
     * 构造函数
     * @param {any} options
     */
    main: function (options) {
        this._super(options);
        this.bfield = options.bfield;
        this.fields = options.fields;
    }
});
