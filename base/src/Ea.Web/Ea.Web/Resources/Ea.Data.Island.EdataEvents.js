/**
Edata事件集
@class EdataEvents
@namespace Ea.Data
*/
Ea.Data.EdataEvents = function () {
    var fields = {},
        deleteEvents = [];

    // 确保获取指定字段（按字段索引查找）的事件集，找不到时自动创建
    function ensureGet(fieldName) {
        var key = fieldName,
            field = fields[key];
        if (!field) {
            fields[key] = field = new Ea.Data.EdataFieldEvents();
        }
        return field;
    }

    /**
    启用同步
    @method sync
    @param fieldName {String} 待同步字段
    */
    this.sync = function (fieldName) {
        ensureGet(fieldName).sync();
    };

    /**
    侦听指定字段
    @method listen
    @param fieldName {String} 待同步字段
    @param fn {Function} 触发处理方法
    */
    this.listen = function (fieldName, fn) {
        ensureGet(fieldName).listen(fn);
    };

    /**
    触发指定字段的所有侦听事件
    @method invoke
    @param fieldName {String} 触发字段
    @param edata {Ea.Data.Edata} 触发数据
    */
    this.invoke = function (fieldName, edata) {
        ensureGet(fieldName).invoke(edata);
    };

    /**
    侦听数据删除
    @method listenDelete
    @param fn {Function} 触发处理方法
    */
    this.listenDelete = function (fn) {
        deleteEvents.push(fn);
    };

    /**
    触发数据删除的所有侦听事件
    @method invokeDelete
    @param edata {Ea.Data.Edate} 触发数据
    */
    this.invokeDelete = function (edata) {
        if (deleteEvents.length === 0) return;
        $.each(deleteEvents, function (i, deleteEvent) {
            deleteEvent(edata);
        });
    };

    /**
    获取所有侦听注册事件
    @method invoke
    @param fieldName {String} 实体字段名或字段名
    */
    this.getListeners = function (fieldName) {
        return ensureGet(fieldName).getListeners();
    }

    /**
    提供审查数据
    @method inspect
    @return {Object}
    */
    this.inspect = function () {
        var modifies = {};
        $.each(fields, function (fieldIndexString, field) {
            modifies[fieldIndexString] = field.inspect();
        });
        return {
            modifies: modifies,
            deletes: deleteEvents
        };
    };
};
