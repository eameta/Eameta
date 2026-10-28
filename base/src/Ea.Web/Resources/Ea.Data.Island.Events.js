/**
Edata事件集池
@class EdataEventsPool
@namespace Ea.Data
@constructor
@param island {Ea.Data.Island} 所属数据岛
*/
Ea.Data.EdataEventsPool = function (island) {
    var pool = {},
        createEventsPool = {},
        expressionCalcPool = {};

    /*
    获取指定数据标识对应的事件集，找不到时自动创建
    */
    function ensureGet(entitySn, dataId) {
        var dataKey = Ea.Data.toDataKey(entitySn, dataId),
            events = pool[dataKey];
        if (!events) {
            pool[dataKey] = events = new Ea.Data.EdataEvents();
        }
        return events;
    }

    /**
    启用同步
    @method sync
    @param entitySn {Number} 实体表编号
    @param dataId {string} 数据主键
    @param fieldName {String} 待同步字段索引
    */
    this.sync = function (entitySn, dataId, fieldName) {
        ensureGet(entitySn, dataId).sync(fieldName);
    };

    /**
    侦听指定字段
    @method listen
    @param entitySn {Number} 实体表编号
    @param dataId {string} 数据主键
    @param fieldName {String} 待侦听字段
    @param fn {Function} 触发处理方法
    */
    this.listen = function (entitySn, dataId, fieldName, fn) {
        ensureGet(entitySn, dataId).listen(fieldName, fn);
    };

    /**
    触发
    @method invoke
    @param entitySn {Number} 实体表编号
    @param dataId {String} 数据主键
    @param fieldName {String} 待同步字段名
    */
    this.invoke = function (entitySn, dataId, fieldName) {
        var edata = island.edataPool.get(entitySn, dataId);
        //#if DEBUG
        log.debug('[EdataEventsPool] invoke edata(' + Ea.Data.toDataKey(entitySn, dataId) + ')' + ' at field ' + fieldName + '.');
        //#endif
        ensureGet(entitySn, dataId).invoke(fieldName, edata);
    };

    /**
    侦听数据的创建
    @method listen
    @param entitySn {Number} 实体表编号
    @param fn {Function} 触发处理方法
    */
    this.listenCreate = function (entitySn, fn) {
        var entitySnString = entitySn + '',
            createEvents = createEventsPool[entitySnString];
        if (!createEvents) {
            createEventsPool[entitySnString] = createEvents = [];
        }
        createEvents.push(fn);
    };

    /**
    触发数据的所有创建事件
    @method invoke
    @param entitySn {Number} 实体表编号
    @param dataId {string} 数据主键
    */
    this.invokeCreate = function (entitySn, dataId) {
        var edata = island.edataPool.get(entitySn, dataId);
        //#if DEBUG
        log.debug('[EdataEventsPool] invoke edata(' + Ea.Data.toDataKey(entitySn, dataId) + ')' + ' create.');
        //#endif

        var createEvents = createEventsPool[entitySn + ''];
        if (createEvents) {
            $.each(createEvents, function (i, createEvent) {
                createEvent(edata);
            });
        }
    };

    /**
    侦听数据的删除
    @method listen
    @param entitySn {Number} 实体表编号
    @param dataId {string} 数据主键
    @param fn {Function} 触发处理方法
    */
    this.listenDelete = function (entitySn, dataId, fn) {
        ensureGet(entitySn, dataId).listenDelete(fn);
    };

    /**
    触发数据的所有删除事件
    @method invokeDelete
    @param entitySn {Number} 实体表编号
    @param dataId {string} 数据主键
    */
    this.invokeDelete = function (entitySn, dataId) {
        var edata = island.edataPool.get(entitySn, dataId);
        //#if DEBUG
        log.debug('[EdataEventsPool] invoke edata(' + Ea.Data.toDataKey(entitySn, dataId) + ')' + ' delete.');
        //#endif
        ensureGet(entitySn, dataId).invokeDelete(edata);
    };

    /**
    侦听指定表达式估值
    @method listenCalc
    @param key {String} 表达式估值计算指令标识（根据表达式+映射计算出）
    @param fn {Function} 触发处理方法
    */
    this.listenCalc = function (key, fn) {
        var events = expressionCalcPool[key];
        if (!events) {
            expressionCalcPool[key] = events = new Ea.Data.ExpressionEvents();
        }
        events.listen(fn);
    };

    /**
    触发数据的所有表达式估值事件
    @method invokeCalc
    @param key {String} 表达式估值计算指令标识（根据表达式+映射计算出）
    @param value {Object} 表达式估值结果（布尔和表达式）
    */
    this.invokeCalc = function (key, value) {
        //#if DEBUG
        log.debug('[EdataEventsPool] invoke calc(' + key + ')' + ' calc.');
        //#endif
        var events = expressionCalcPool[key];
        if (events) events.invoke(value);
    };

    /**
    获取所有侦听注册事件
    @method invoke
    @param fieldName {String} 实体字段名或字段名
    */
    this.getListeners = function (entitySn, dataId, fieldName) {
        return ensureGet(entitySn, dataId).getListeners(fieldName);
    }

    /**
    提供审查数据
    @method inspect
    @return {Object}
    */
    this.inspect = function () {
        var dataKeys = {};
        $.each(pool, function (dataKey, value) {
            dataKeys[dataKey] = value.inspect();
        });
        return {
            entity: createEventsPool,
            dataKey: dataKeys
        };
    };
};