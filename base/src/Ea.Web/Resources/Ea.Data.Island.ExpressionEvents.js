/**
表达式估值计算事件集
@Class ExpressionEvents
@namespace Ea.Data
*/
Ea.Data.ExpressionEvents = function () {
    var listeners = [];

    /**
    侦听指定表达式
    @method listen
    @param fn {Function} 触发处理方法
    */
    this.listen = function (fn) {
        listeners.push(fn);
    };

    /**
    触发所有侦听注册事件
    @method invoke
    @param value {Object} 表达式估值后值（布尔和文本）
    */
    this.invoke = function (value) {
        //log.debug(listeners);
        $.each(listeners, function (i, listener) {
            listener(value);
        });
    };

    /**
    获取所有侦听注册事件
    @method getListeners
    */
    this.getListeners = function () {
        return listeners;
    };
};
