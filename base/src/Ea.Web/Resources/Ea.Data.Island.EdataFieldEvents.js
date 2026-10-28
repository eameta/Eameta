/**
Edata字段事件集
@Class EdataFieldEvents
@namespace Ea.Data
*/
Ea.Data.EdataFieldEvents = function () {
    var isSync,
        listeners = [];

    /**
    启用同步
    @method sync
    */
    this.sync = function () {
        isSync = true;
    };

    /**
    侦听指定字段
    @method listen
    @param fn {Function} 触发处理方法
    */
    this.listen = function (fn) {
        listeners.push(fn);
    };

    /**
    触发所有侦听注册事件
    @method invoke
    @param edata {Ea.Data.Edata} 触发源数据
    */
    this.invoke = function (edata) {
        //log.debug(listeners);
        $.each(listeners, function (i, listener) {
            listener(edata);
        });
    };

    /**
    获取所有侦听注册事件
    @method getListeners
    */
    this.getListeners = function () {
        return listeners;
    };

    /**
    提供审查数据
    @method inspect
    @return {Object}
    */
    this.inspect = function () {
        return {
            isSync: isSync,
            listeners: listeners
        };
    };
};
