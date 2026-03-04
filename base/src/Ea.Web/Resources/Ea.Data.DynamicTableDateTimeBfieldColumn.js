
/**
动态表格日期时间字段列基类
@namespace Ea
@class Ea.Data.DynamicTableDateTimeBfieldColumn
@constructor
@param options {Object} 列参数
*/
Ea.Data.DynamicTableDateTimeBfieldColumn = $.cls(Ea.Data.DynamicTableFieldBfieldInputColumn, {
    /**
     * 
     * @param {any} td
     * @param {any} input
     * @param {any} dataId
     * @param {any} data
     */
    onInputRendered: function (td, input, dataId, data) {
        if (this.options.writable) {
            var jeOptions = this.options.je;
            jeDate(input.get(0), { "format": jeOptions.format, "onClose": jeOptions.onClose });
        }
    }
});
