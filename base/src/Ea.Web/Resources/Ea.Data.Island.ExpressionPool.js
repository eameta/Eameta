/**
数据岛表达式词
@class IslandFieldExpressionPool
@namespace Ea.Data
@constructor
*/
Ea.Data.IslandFieldExpressionPool = function () {
    var pool = {};

    /*
    获取指定数据标识对应的字段表达式集
    */
    function ensureGet(entitySn, dataId) {
        var dataKey = Ea.Data.toDataKey(entitySn, dataId),
            fieldInstructions = pool[dataKey];
        if (!fieldInstructions) {
            pool[dataKey] = (fieldInstructions = {});
        }
        return fieldInstructions;
    }

    /**
     * set 设置表达式估值指令
     * @param {Number} entitySn
     * @param {String} dataId
     * @param {Array} fields 字段集
     * @param {Object} expression
     */
    this.set = function (entitySn, dataId, fields, instruction) {
        var fieldInstructions = ensureGet(entitySn, dataId);
        $.each(fields, function () {
            var instructions = fieldInstructions[this];
            if (!instructions) {
                fieldInstructions[this] = (instructions = []);
            }
            instructions.push(instruction);
        });
    };

    /**
     * 获取指定字段对应的指令集
     * @param {any} entitySn
     * @param {any} dataId
     * @param {any} field
     */
    this.get = function (entitySn, dataId, field) {
        var dataKey = Ea.Data.toDataKey(entitySn, dataId),
            fieldInstructions = pool[dataKey];
        if (fieldInstructions) {
            return fieldInstructions[field] || [];
        }
        return [];
    };
};