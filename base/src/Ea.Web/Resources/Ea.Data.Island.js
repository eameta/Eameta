/**
数据岛
@class Island
@namespace Ea.Data
@constructor
@param islandId {String} 数据岛标识，与服务器端数据岛标识一致
*/
Ea.Data.Island = function (islandId) {

    /**
    数据岛标识
    @field id {String}
    */
    this.id = islandId;

    var params = {},
        edataPool = new Ea.Data.EdataPool(),
        dataTokenPool = new Ea.Data.DataTokenPool(),
        expressionPool = new Ea.Data.IslandFieldExpressionPool(),
        paramListeners = {},
        edataEventsPool = new Ea.Data.EdataEventsPool(this),
        batcher = new Ea.Data.IslandBatcher(this);


    /**
    数据池
    @field edataPool {Ea.Data.EdataPool}
    */
    this.edataPool = edataPool;

    /**
    数据标识池
    @field dataTokenPool {Ea.Data.DataTokenPool}
    */
    this.dataTokenPool = dataTokenPool;

    /*
    调用指定参数集合的所有侦听
    @method invokeParamListeners
    */
    function invokeParamListeners() {
        var args = arguments,
            argCount = args.length,
            listeners = [],
            island = this;
        if (argCount == 1) args = $.isArray(args) ? args : [args];
        else args = $.makeArray(args);

        $.each(args, function (i, arg) {
            $.merge(listeners, paramListeners[arg]);
        });
        $.each($.unique(listeners), function (i, listener) {
            listener(island);
        });
    }

    /**
    由服务器端更新数据岛内容
    @method updateByServer
    @param islandReturn {Object} 服务器端数据岛同步结果
    */
    this.updateByServer = function (islandResult) {
        //#if DEBUG
        //log.debug('[Island] updateByServer : ' + Ea.stringify(islandResult));
        //log.debug(islandResult);
        //log.debug(edataEventsPool.inspect());
        //#endif

        // 数据标志
        var island = this;
        if (islandResult.DataKeyTokens) {
            $.each(islandResult.DataKeyTokens, function (index, item) {
                island.dataTokenPool.set(item.DataKey, item.Token);
            });
        }
        if (islandResult.DataIntKeyTokens) {
            $.each(islandResult.DataIntKeyTokens, function (index, item) {
                island.dataTokenPool.set(item.DataIntKey, item.Token);
            });
        }

        // 新增数据
        if (islandResult.Creates) {
            $.each(islandResult.Creates, function (index, edataCreate) {
                var edata = new Ea.Data.Edata(edataCreate.Data.Json);
                edataPool.set(edata);
                edataEventsPool.invokeCreate(edataCreate.EntitySn, edataCreate.DataId);
            });
        }

        // 修改数据
        if (islandResult.Modifies) {
            $.each(islandResult.Modifies, function (index, edataModify) {
                var data = edataPool.nullSafeGet(edataModify.EntitySn, edataModify.DataId);
                // 找不到数据时忽略
                if (!data) {
                    log.debug('Skip update modifies, because cannot find data: ' + JSON.stringify(edataModify));
                    return;
                }

                data.set(edataModify.Changes.Json);
                $.each(edataModify.Changes.Json, function (fieldName) {
                    edataEventsPool.invoke(edataModify.EntitySn, edataModify.DataId, fieldName);

                    // 服务端计算或联动产生的字段变化同样需要触发表达式估值（如动态可见条件），
                    // 否则只有用户直接编辑的字段才会重算。type-id/Id 是指令自身的元数据，不是数据字段。
                    if (fieldName === 'type-id' || fieldName === 'Id') {
                        return;
                    }
                    $.each(expressionPool.get(edataModify.EntitySn, edataModify.DataId, fieldName), function () {
                        batcher.calcByClient(this);
                    });
                });
            });
        }

        // 删除数据
        if (islandResult.Deletes) {
            $.each(islandResult.Deletes, function (index, edataDelete) {
                edataEventsPool.invokeDelete(edataDelete.EntitySn, edataDelete.DataId);
            });
        }

        // 动态可编辑性
        if (islandResult.DynamicEditings) {
            $.each(islandResult.DynamicEditings, function (index, dynamicEditing) {
                var dataId = dynamicEditing.DataId,
                    bfieldNameValues = dynamicEditing.Items.Json;
                $.each(bfieldNameValues, function (bfieldName, value) {
                    if (bfieldName === 'type-id') return;
                    $.each(edataEventsPool.getListeners(dynamicEditing.EntitySn, dynamicEditing.DataId, '#' + bfieldName),
                        function (index, handler) {
                            handler(dataId, value);
                        });
                });
            });
        }

        // 表达式估值计算
        if (islandResult.Calcs) {
            $.each(islandResult.Calcs, function (index, calc) {
                if (calc.IsBoolean) {
                    edataEventsPool.invokeCalc(calc.Key, calc.Boolean);
                } else {
                    edataEventsPool.invokeCalc(calc.Key, calc.String);
                }
            });
        }
    };

    /**
    注册变量源
    @method registerVariable
    @param edata {Ea.Data.Edata} 待注册数据
    */
    this.rv = this.registerVariable = function (edataJson) {
        var entitySn = edataJson[0],
            dataHash = edataJson[2],
            idFieldName = edataJson[3],
            tokenFieldName = edataJson[4],
            values = edataJson[5],
            dataId = values[idFieldName],
            edata = new Ea.Data.Edata(entitySn, edataJson[1], edataJson[2], idFieldName, tokenFieldName, values);

        // 注册
        edataPool.set(edata);

        // 注册侦听
        Ea.Data.Bentities.asynGet(entitySn, dataHash, function (bentityJson) {
            //log.debug(bentityJson);
            if (bentityJson.listens) {
                $.each(bentityJson.listens, function (i, fieldName) {
                    edataEventsPool.sync(entitySn, dataId, fieldName);
                });
            }
        });

        return this;
    };

    /**
    注册参数
    @method registerParameter
    @param name {String} 参数名称
    @param value {String} 参数值
    */
    this.rp = this.registerParameter = function (name, value) {
        params[name] = value;
        return this;
    };

    // 更新Edata内容，生成修改指令和估值计算指令
    function updateEdataByClient(entitySn, dataId, fieldName, fieldValue) {
        var edata = edataPool.get(entitySn, dataId);
        if (typeof fieldName === 'string') {
            edata.set(fieldName, fieldValue);
            batcher.changeByClient(entitySn, dataId, fieldName);
            $.each(expressionPool.get(entitySn, dataId, fieldName), function () { batcher.calcByClient(this); });
        } else {
            // 键值对
            edata.set(fieldName);
            $.each(fieldName, function (name) {
                batcher.changeByClient(entitySn, dataId, name);
                $.each(expressionPool.get(entitySn, dataId, name), function () { batcher.calcByClient(this); });
            });
        }
    };

    /**
    供客户端调用更新Edata内容
    @method updateEdataByClient
    @param entitySn {Number} 实体表编号
    @param dataId {String} 数据主键
    @param fieldName {String} 字段名，或键值对数组
    @param fieldValue {String} 字段值
    */
    this.updateEdataByClient = updateEdataByClient;

    /**
    观察指定控件值的变化，并将变化更新到数据岛的对应字段上
    @method observe
    @param element {HTMLElement} 控件
    @param entitySn {Number} 实体表编号
    @param dataId {String} 数据主键
    @param fieldIndex {string} 字段索引
    @param options {Object} 更多选项
    */
    this.observe = function (element, entitySn, dataId, fieldName, options) {
        element = $(element);
        options = options || {};
        var isSelect = element.is('select');
        //#if DEBUG
        //log.debug('[Island] Observe "' + element.attr('id') + '" by edata(' + entitySn + '.' + dataId + ') in field ' + fieldName + '.');
        //#endif
        var fn = function () {
            if (isSelect) {
                return element.val();
            }
            var type = element.attr('type').toLowerCase();
            if (type === 'checkbox' || type === 'radio') {
                return element.is(':checked');
            } else {
                var inputVal = element.val();
                if (inputVal === '') {
                    inputVal = element.attr('empty-value');
                }
                return inputVal;
            }
        }
        element.on('change', function () {
            //#if DEBUG
            //log.debug('[Island] Onchange "' + ($(this).attr('id') || $(this).attr('name') || $(this).attr('tagName')) + '" value "' + $(this).val() + '" to edata(' + entitySn + '.' + dataId + ') in field ' + fieldName + '.');
            //#endif
            var value = fn();
            if (options.beforeUpdate) options.beforeUpdate(value);
            updateEdataByClient(entitySn, dataId, fieldName, value);
        });
    };

    /**
    侦听字段变化，发生变化时调用指定方法
    @method listen
    @param entitySn {Number} 数据实体名，运行时替换为内部编号
    @param dataId {string} 数据标识
    @param fields {Array} 字段名称数组或字段名称
    @param callback {Function} 回调函数
    */
    this.listen = function (entitySn, dataId, fields, callback) {
        if (!$.isArray(fields)) {
            fields = [fields];
        }

        $.each(fields, function (index, field) {
            //#if DEBUG
            //log.debug('[Island] Listen edata(' + entitySn + '.' + dataId + ') in field ' + field + '.');
            //#endif
            edataEventsPool.listen(entitySn, dataId, field, callback);
        });
    };

    /**
    观察指定控件值的变化，并将变化更新到数据岛的对应字段上;
    同时侦听字段变化，发生变化时调用指定方法。
    @method observeListen
    @param element {HTMLElement} 控件
    @param entitySn {Number} 实体表编号
    @param dataId {String} 数据主键
    @param fieldName {string} 字段名
    @param callback {Function} 回调函数
    */
    this.observeListen = function (element, entitySn, dataId, fieldName, callback) {
        this.observe(element, entitySn, dataId, fieldName);
        this.listen(entitySn, dataId, fieldName, callback);
    };

    /**
    侦听数据创建，发生变化时调用指定方法
    @method listenCreate
    @param entitySn {Number} 实体表编号
    @param callback {Function} 回调函数
    */
    this.listenCreate = function (entitySn, callback) {
        edataEventsPool.listenCreate(entitySn, callback);
    };

    /**
    侦听数据删除，发生变化时调用指定方法
    @method listenDelete
    @param entitySn {Number} 实体表编号
    @param dataId {String} 数据主键
    @param callback {Function} 回调函数
    */
    this.listenDelete = function (entitySn, dataId, callback) {
        edataEventsPool.listenDelete(entitySn, dataId, callback);
    };

    /**
     * 侦听动态可编辑性，当动态可编辑性发生变化时调用指定方法
     * @param {any} entitySn
     * @param {any} dataId
     * @param {any} bfield
     * @param {any} callback
     */
    this.listenDynamicEditing = function (entitySn, dataId, bfield, callback) {
        // #表示字段，和实体字段区分
        edataEventsPool.listen(entitySn, dataId, '#' + bfield, callback);
    }

    /**
    估值，给定表达式，侦听指定数据的相关字段的变化，一旦表达式估值为真，立即调用回调函数
    @method calc
    @param entitySn {Number} 数据实体编号
    @param dataId {string} 数据标识
    @param fields {Array} 字段名称数组
    @param instruction {Object} 表达式计算指令
    @param callback {Function} 回调函数
    */
    this.calc = function (entitySn, dataId, fields, instruction, callback) {
        expressionPool.set(entitySn, dataId, fields, instruction);
        $.each(fields, function () {
            // 注册字段和表达式的关系，当字段变化会同时生成表达式估值指令
            // 注册侦听和回调
            edataEventsPool.listenCalc(instruction.Key, callback);
        });
    };

    /**
    创建数据
    @method create
    @param entitySn {Number} 实体表编号
    @param initials {Object} 初始值键值对
    @param options {Object} 选项
    */
    this.create = function (entitySn, initials, options) {
        batcher.createByClient(entitySn, initials, options);
    };

    /**
    删除数据
    @method $delete
    @param entitySn {Number} 实体表编号
    @param dataId {String} 数据标识
    */
    this.$delete = function (entitySn, dataId) {
        batcher.deleteByClient(entitySn, dataId);
    };

    /**
    调整数据顺序
    @method reorder
    @param entitySn {Number} 实体表编号
    @param ids {Array} 数据id数组
    */
    this.reorder = function (entitySn, ids) {
        batcher.reorderByClient(entitySn, ids);
    };
};

/**
是否有数据岛正在与服务端交互
@method isSyncing
@return {Boolean} 是否正在交互
*/
Ea.Data.Island.isSyncing = function () {
    return Ea.Data.IslandBatcher ? Ea.Data.IslandBatcher.isSyncing() : false;
};

/**
等待所有进行中的数据岛交互完成（无交互时立即完成）
@method waitSyncs
@return {Promise} 全部交互完成后解决
*/
Ea.Data.Island.waitSyncs = function () {
    return Ea.Data.IslandBatcher ? Ea.Data.IslandBatcher.waitSyncs() : Promise.resolve();
};