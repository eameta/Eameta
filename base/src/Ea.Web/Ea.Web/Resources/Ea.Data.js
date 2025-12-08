/**
数据类命名空间及工具方法集合
@class Data
@namespace Ea
@static
*/
Ea.Data = {
    /**
     * Comb空值
     */
    COMB_EMPTY: '00000000000000000000000000000000',

    /**
     * 将2个或1个参数转换成dataKey
     * @param {any} arg1 entitySn或dataKey
     * @param {any} arg2 dataId，可为空
     */
    toDataKey: function (arg1, arg2) {
               // arg1为整数或不含.的文本
        return Number.isInteger(arg1) || arg1.indexOf('.') < 0
            ? (arg2
                ? arg1 + '.' + arg2
                : arg1 + '.' + Ea.Data.COMB_EMPTY)
            : arg1;
    }
};
