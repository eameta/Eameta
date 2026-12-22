/**
数据岛批量执行器
@class IslandBatcher
@namespace Ea.Data
@constructor
*/
Ea.Data.IslandBatcher = function (island) {
    const logger = log.getLogger('IslandBatcher');
    // 执行延迟时间
    let delay = 100,
        // 同步处理页面地址
        syncUrl = Ea.$['islandSyncUrl'] + '?' + Ea.$['islandParamName'] + '=' + island.id,
        // 待同步的任务，共分为三种：
        // 1. 创建任务
        // 2. 删除任务
        // 3. 修改任务，以DataKey为键，值为变化字段索引名称字典
        unsyncInstructions = [],
        modifyInstructions = {},
        // 本批次已入队的表达式估值指令标识（用于去重）
        pendingCalcKeys = {},
        // 已加入同步指令
        syncAdded = false,
        // 正在同步
        syncing = false,
        // 当前交互周期的完成登记（用于页面提交前等待交互完成）
        pendingSync = null,
        doneSync = null;

    /**
    （供客户端调用的）通知指定Edata的指定字段发生改变
    @method changeByClient
    @param entitySn {Number} 实体表编号
    @param dataId {String} 数据主键
    @param fieldIndex {Number} 字段索引
    */
    this.changeByClient = function (entitySn, dataId, fieldName) {
        var dataKey = entitySn + '.' + dataId,
            modifyInstruction = modifyInstructions[dataKey];
        logger.debug(`changeByClient edata(${dataKey}) in field ${fieldName}.`);
        var edata = island.edataPool.get(entitySn, dataId);
        if (modifyInstruction) {
            modifyInstruction.Values[fieldName] = edata.get(fieldName);
        } else {
            var dataFields = [];
            dataFields.push(fieldName);
            modifyInstructions[dataKey] = modifyInstruction = edata.buildModifyInstruction(dataFields);
            unsyncInstructions.push(modifyInstruction);
        }
        addSync();
    };

    /**
    @method createByClient
    @param entitySn {Number} 实体表编号
    @param initials {Object} 初始值键值对
    @param options {Object} 选项
    */
    this.createByClient = function (entitySn, initials, options) {
        var createInstruction = {
            'type-id': '0374d6fe61a6674686dc824183a7569d', // IslandCreateInstruction
            'EntitySn': entitySn,
            // 加入PlainDictionary的类型标识声明
            'Values': $.extend({ 'type-id': '0374d790e509fb44951fc6db8dfbbbe2' }, initials)
        };
        if (options && options.deletingPrecondition) {
            createInstruction.DeletingPrecondition = options.deletingPrecondition;
        }
        unsyncInstructions.push(createInstruction);
        addSync();
    };

    /**
    @method createByClient
    @param entitySn {Number} 实体表编号
    @param dataId {String} 数据标识
    */
    this.deleteByClient = function (entitySn, dataId) {
        var deleteInstruction = {
            'type-id': '0374d6e80f547f45a2c1b4cd3b602f91', // IslandDeleteInstruction
            'EntitySn': entitySn,
            'DataId': dataId
        };
        unsyncInstructions.push(deleteInstruction);
        addSync();
    };

    /**
    @method reorderByClient 调整数据顺序
    @param entitySn {Number} 实体表编号
    @param ids {Array} 数据Id数组
    */
    this.reorderByClient = function (entitySn, ids) {
        var reorderInstruction = {
            'type-id': '03897f3f5f341c489fda5f3f7ae0e66a', // IslandReorderInstruction
            'EntitySn': entitySn,
            'Ids': ids
        };
        unsyncInstructions.push(reorderInstruction);
        addSync();
    };

    /**
    @method calcByClient 估值表达式
    @param instruction {Object} 表达式估值计算指令
    */
    this.calcByClient = function (instruction) {
        // 同一批次内按指令标识去重：用户直接编辑的字段与其响应回算可能命中同一表达式，
        // 重复入队只会产生重复的 Calcs 指令。
        var key = instruction && instruction.Key;
        if (key) {
            if (pendingCalcKeys[key]) {
                return;
            }
            pendingCalcKeys[key] = true;
        }
        unsyncInstructions.push(instruction);
        addSync();
    };

    // 登记一次交互周期，供页面提交前等待数据岛与服务端的交互完成
    function beginPendingSync() {
        if (pendingSync) return;

        pendingSync = new Promise(function (resolve) { doneSync = resolve; });
        Ea.Data.IslandBatcher.pendingSyncs.push(pendingSync);
    }

    // 注销交互周期登记
    function endPendingSync() {
        if (!pendingSync) return;

        var index = Ea.Data.IslandBatcher.pendingSyncs.indexOf(pendingSync);
        if (index >= 0) Ea.Data.IslandBatcher.pendingSyncs.splice(index, 1);
        doneSync();
        pendingSync = null;
        doneSync = null;
    }

    // 加入同步指令，为了避免过于频繁同步，采取延时执行的方式。
    // 在延时期间内的所有同步请求，均合并为一次处理。
    function addSync() {
        if (syncAdded) return;

        syncAdded = true;
        // 有未同步指令即视为正在交互，登记到提交前的等待
        beginPendingSync();
        setTimeout(doSync, delay);
    }

    // 构建指令
    function buildInstruction() {
        var $unsyncInstructions = unsyncInstructions,
            $modifyInstructions = [],
            $createInstructions = [],
            $deleteInstructions = [],
            $reorderInstructions = [],
            $calcInstructions = [];
        unsyncInstructions = [];
        modifyInstructions = {};
        pendingCalcKeys = {};

        $.each($unsyncInstructions, function (i, unsyncInstruction) {
            switch (unsyncInstruction['type-id']) {
                // ModifyInstruction          
                case '0374d70023c35c4fa219a6e798421521':
                    $modifyInstructions.push(unsyncInstruction);
                    break;

                // CreateInstruction
                case '0374d6fe61a6674686dc824183a7569d':
                    $createInstructions.push(unsyncInstruction);
                    break;

                // DeleteInstruction 
                case '0374d6e80f547f45a2c1b4cd3b602f91':
                    $deleteInstructions.push(unsyncInstruction);
                    break;

                // ReorderInstruction 
                case '03897f3f5f341c489fda5f3f7ae0e66a':
                    $reorderInstructions.push(unsyncInstruction);
                    break;

                // CalcInstruction 
                case '038b028ecfdf014291225efcb177f0e0':
                    $calcInstructions.push(unsyncInstruction);
                    break;
            }
        });

        var instruction = { 'type-id': '0374d6ffe2438e4ab58cf63a324eb31c' }; // IslandInstructions
        if ($createInstructions.length > 0) instruction["Creates"] = $createInstructions;
        if ($modifyInstructions.length > 0) instruction["Modifies"] = $modifyInstructions;
        if ($deleteInstructions.length > 0) instruction["Deletes"] = $deleteInstructions;
        if ($reorderInstructions.length > 0) instruction["Reorders"] = $reorderInstructions;
        if ($calcInstructions.length > 0) instruction["Calcs"] = $calcInstructions;
        return instruction;
    }

    // 执行同步
    function doSync() {
        logger.debug('[IslandBatcher] Do sync.');

        // 当前正在“同步中”时，将本次同步推迟到下一个周期执行
        if (syncing) {
            logger.debug(`[IslandBatcher] Delay ${delay} ms.`);
            setTimeout(doSync, delay);
            return;
        }

        // 设置“同步中”为真
        syncing = true;
        // 设置“已加入同步指令”为假，允许继续加入同步指令
        syncAdded = false;
        var postContent = Ea.stringify(buildInstruction());
        logger.debug('[IslandBatcher] Ajax post ' + syncUrl + '.');
        logger.debug('[IslandBatcher] Ajax content : ' + postContent + '.');
        //logger.debug(syncRange);
        Ea.api({
            type: 'POST',
            url: syncUrl,
            data: postContent,
            apiSuccess: function (syncResult) {
                // 更新
                try {
                    island.updateByServer(syncResult);
                } catch (ex) {
                    logger.debug('[IslandBatcher] Ajax error onsuccess : ' + ex);
                    syncing = false;
                    //#if DEBUG
                    throw ex;
                    //#endif
                }
            },
            complete: function () {
                // 设置“同步中”为假，允许发起同步请求
                syncing = false;
                // 没有新的待同步指令时，结束本次交互周期登记
                if (!syncAdded) endPendingSync();
            }
        });
    }
};

/**
正在进行的数据岛同步（用于页面提交前等待与服务端的交互完成）
*/
Ea.Data.IslandBatcher.pendingSyncs = [];

/**
是否有数据岛正在与服务端交互
@return {Boolean} 是否正在交互
*/
Ea.Data.IslandBatcher.isSyncing = function () {
    return Ea.Data.IslandBatcher.pendingSyncs.length > 0;
};

/**
等待所有进行中的数据岛同步完成（无同步时立即完成）
@return {Promise} 全部同步完成后解决
*/
Ea.Data.IslandBatcher.waitSyncs = function () {
    return Promise.all(Ea.Data.IslandBatcher.pendingSyncs.slice());
};

/*
$(function () {
   var dataIslandBatcher = new Ea.Data.IslandBatcher(new Ea.Data.Island()),
       max = 108,
       counter = 0;
   var intervalId = setInterval(function () {
      log.debug('Sync ' + new Date());
      dataIslandBatcher.sync(counter % 5, '123', counter % 19);
      if (++counter > max) clearInterval(intervalId);
   }, 10);
});
*/