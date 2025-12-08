
/**
动态表格数值字段列基类
@namespace Ea
@class Ea.Data.DynamicTableNumericBfieldColumn
@constructor
@param options {Object} 列参数
*/
Ea.Data.DynamicTableNumericBfieldColumn = $.cls(Ea.Data.DynamicTableFieldBfieldInputColumn, {

    getInputCssName: function () {
        return 'text-end';
    },
});