/**
实体模型，调试情况下暴露直接的字段名，以便于调试。
@class Bentity
@namespace Ea.Data
*/
Ea.Data.Bentity = function () {

};

/**
实体模型存取器
@class Bentities
@namespace Ea.Data
**/
Ea.Data.Bentities = (function () {
    /**
    异步获取指定实体模型
    @method asynGet
    @param entitySn {Number} 实体编号
    @param entityHash {string} 实体Hash值
    @param callback {Function} 回调函数
    */
    function innerAsynGet(entitySn, hash, callback) {
        //log.debug(callback);
        var root = $Eam['Data']['Bentities'];
        //log.debug(root);
        callback(root[entitySn + '']);
    }

    /**
    获取指定实体模型
    @method get
    @param entitySn {Number} 实体编号
    */
    function innerGet(entitySn) {
        var root = $Eam['Data']['Bentities'];
        return root[entitySn + ''];
    }

    return {
        get: innerGet,
        asynGet: innerAsynGet
    };
})();

/**
客户端的Edata数据
@class Edata
@namespace Ea.Data
@constructor
@param entitySn {Number} 实体名称或内部编号
@param status {string} 数据状态
@param hash {string} 数据hash值，可用于快速判断数据是否发生变化
@param idFieldName {Number} 主键字段名，没有主键字段时为空
@param tokenFieldName {Number} 标识字段名，没有标识字段时为空
@param values {Array} 严格按顺序排列的值数组
*/
Ea.Data.Edata = function (entitySn, status, hash, idFieldName, tokenFieldName, values) {

    if (arguments.length === 1) {
        var argArray = arguments[0];
        entitySn = argArray[0],
            status = argArray[1],
            hash = argArray[2],
            idFieldName = argArray[3],
            tokenFieldName = argArray[4],
            values = argArray[5];
    }

    var currents = values,
        originals = null,
        dataId = currents[idFieldName];

    this.entitySn = entitySn;
    this.status = status;
    this.hash = hash;
    this.id = dataId;
    this.dataKey = entitySn + '.' + dataId;
    if (tokenFieldName) {
        this.token = currents[tokenFieldName];
    }
    this.currents = currents;

    /**
    设置值
 
    参数组合一：
    field {string} 字段名
    value {string} 值
 
    参数组合二：
    fieldValues {Object} 字段值数组
 
    @method set
    */
    this.set = function () {
        if (arguments.length === 1) {
            //if (!$.isPlainObject(arguments[0])) $.error('Require plain object.');
            //var dataKey = this.dataKey;
            $.each(arguments[0], function (itemName, itemValue) {
                // 忽略PlainDictionary的typeId
                if (itemName === 'type-id') return;
                (originals || (originals = {}))[itemName] = currents[itemName];
                currents[itemName] = itemValue;
                //log.debug('[Edata] Set edata(' + dataKey + ') values : {' + itemName + ': ' + itemValue + '}');
            });
        } else {
            var fieldName = arguments[0],
                fieldValue = arguments[1];
            //log.debug('[Edata] Set edata(' + this.dataKey + ') values : {' + fieldName + ': ' + fieldValue + '}');
            (originals || (originals = {}))[fieldName] = currents[fieldName];
            currents[fieldName] = fieldValue;
        }
    };

    /**
    获取指定一个或多个字段的值
    @method get
    @param field* {string} 字段1-n个
    @return {Array} 根据参数个数不同，返回单值（非数组）或数组。
    */
    this.get = function (field) {
        var fields;
        if (arguments.length === 1) {
            if ($.isArray(field)) {
                fields = field;
            } else {
                return currents[field];
            }
        } else {
            fields = $.makeArray(arguments);
        }

        return $.map(fields, function (f) {
            return currents[f];
        });
    };

    /**
    获取指定字段的动态可编辑性
    */
    this.getEditable = function (bfield) {
        var key = '#' + bfield;
        var value = currents[key];
        if (value === undefined) {
            return true;
        } else {
            return value;
        }
    };

    /**
    弹出所有变化
    @method popChange
    */
    this.popChange = function () {
        if (originals) {
            var results = {};
            $.each(originals, function (i, original) {
                if (original !== null && original !== undefined) {
                    results[i + ''] = original;
                }
            });
            originals = null;
            return results;
        }
        return null;
    };

    this.peepChange = function () {

    };

    /**
    生成修改指令
    @method buildModifyInstruction
    @param fields {Array} 字段名集合
    */
    this.buildModifyInstruction = function (fields) {
        // PlainDictionary
        var modifidKeyValues = { 'type-id': '0374d790e509fb44951fc6db8dfbbbe2' },
            instruction = {
                'type-id': '0374d70023c35c4fa219a6e798421521', // Ea.Web.Data.Island.IslandModifyInstruction
                'EntitySn': entitySn,
                'Values': modifidKeyValues
            };
        modifidKeyValues[idFieldName] = currents[idFieldName];
        $.each(fields, function (i, fieldName) {
            modifidKeyValues[fieldName] = currents[fieldName];
        });
        return instruction;
    };
};

/**
Edata池，存放多个Edata
@class Ea.Data.EdataPool
@constructor
*/
Ea.Data.EdataPool = function () {
    var pool = {};

    /**
    新增或修改已有的Edata数据
    @method set
    @param edata {Ea.Data.Edata} 待新增或修改的Edata数据
    */
    this.set = function (edata) {
        pool[edata.dataKey] = edata;
    };

    /**
    获取指定Edata数据，也可以传入dataKey作为参数，找不到时抛出异常
    @method get
    @param entitySn {Number} 实体表编号
    @param dataId {String} 数据主键
    @return {Ea.Data.Edata}
    */
    this.get = function (entitySn, dataId) {
        var dataKey = Ea.Data.toDataKey(entitySn, dataId);
        var edata = pool[dataKey];

        if (!edata) {
            $.error('Not found edata by key : ' + dataKey + '.');
        }
        return edata;
    };

    /**
    获取指定Edata数据，也可以传入dataKey作为参数，到不到时返回空
    @method nullSafeGet
    @param entitySn {Number} 实体表编号
    @param dataId {String} 数据主键
    @return {Ea.Data.Edata}
    */
    this.nullSafeGet = function (entitySn, dataId) {
        var dataKey = Ea.Data.toDataKey(entitySn, dataId);
        return pool[dataKey];
    };
};

/**
DataToken池，存放多个DataToken，支持DataKey和DataIntKey
@class Ea.Data.DataTokenPool
@constructor
*/
Ea.Data.DataTokenPool = function () {
    var pool = {};

    /**
    新增或修改数据标识
    @method set
    @param dataKey {String} 数据键
    @param token {String} 标识
    */
    this.set = function (dataKey, token) {
        pool[dataKey] = token;
    };

    /**
    获取指定数据标识，也可以传入dataKey作为参数
    @method get
    @param entitySn {Number} 实体表编号，或数据键
    @param dataId {String} 数据主键（第一个参数为数据键时，无本参数）
    @return {String}
    */
    this.get = function (entitySn, dataId) {
        if (entitySn === 0 || entitySn === '0' || dataId === Ea.Data.COMB_EMPTY || dataId === 0 || dataId === '0') return '';
        var dataKey = Ea.Data.toDataKey(entitySn, dataId);
        var token = pool[dataKey];
        /*
        if (!token) {
            debugger;
            $.error('Not found edata by key : ' + dataKey + '.');
        }*/
        return token || '';
    };
};