/**
应用包导入控制，提供进度轮询
@class Ea.ApplicationPackageImport
@constructor
@param buttonId {String} 按钮ClientId
@param includeLossCheckboxId {String} 包括不安全升级
@param messageContainerId {String} 消息面板ClientId
@param importUrl {String} 导入页面地址
@param progressUrl {String} 进度查询页面地址
@param endUrl {String} 结束页面地址
*/
Ea.ApplicationPackageImport = function (buttonId, includeLossCheckboxId, messageContainerId, importUrl, progressUrl, endUrl) {

    // 轮询间隔（毫秒）
    var POLL_INTERVAL = 1000;
    // 单次请求超时（毫秒），避免内核重启期间请求悬挂导致轮询不再继续
    var REQUEST_TIMEOUT = 15000;
    // 连续失败次数上限（约 30 秒），超过后停止轮询
    var MAX_FAILED_COUNT = 30;

    var importing = false;
    // 轮询定时器，保证同一时刻只有一个，避免并发轮询
    var pollTimer = null;
    // 连续失败次数
    var failedCount = 0;

    var button = $('#' + buttonId);
    var includeLossCheckbox = $('#' + includeLossCheckboxId);

    button.click(function () {
        // 避免重复执行
        if (importing) return;
        importing = true;
        failedCount = 0;
        button.addClass('disabled');
        updateMessage(['正在准备数据，请稍等 ..']);
        beginImport();
    });

    if (includeLossCheckbox.length > 0) {
        button.hide();
        includeLossCheckbox.change(function () {
            if ($(this).is(':checked')) button.show();
            else button.hide();
        });
    }

    /*
    执行导入，可能需要多次调用，直到返回值为真为止
    */
    function beginImport() {
        Ea.api({
            url: importUrl + '&' + Ea.uniqueId(),
            dataType: 'json',
            timeout: REQUEST_TIMEOUT,
            apiSuccess: function (data) {
                failedCount = 0;
                scheduleProgress();
            },
            apiError: function (error) {
                onRequestFailed(error && (error.ErrMsg || error.message));
            },
            error: function (xhr, textStatus, errorThrown) {
                onRequestFailed(errorThrown || textStatus);
            }
        });
    }

    /*
    获取进度
    */
    function getProgress() {
        pollTimer = null;
        Ea.api({
            url: progressUrl + '&' + Ea.uniqueId(),
            dataType: 'json',
            timeout: REQUEST_TIMEOUT,
            apiSuccess: function (data) {
                // 服务端异常时可能拿不到 Data（如 HTTP 200 且没有 Data 字段），
                // 这里统一兜底，避免读取属性时抛异常导致轮询中断
                data = data || {};
                failedCount = 0;

                var logs = data.logs || [];
                if (logs.length > 0)
                    updateMessage(logs);

                // 严格判断，避免 "false"、null 等值被当成已完成
                if (data.isCompleted === true) {
                    finish();
                } else {
                    scheduleProgress();
                }
            },
            apiError: function (error) {
                onRequestFailed(error && (error.ErrMsg || error.message));
            },
            error: function (xhr, textStatus, errorThrown) {
                onRequestFailed(errorThrown || textStatus);
            }
        });
    }

    /*
    安排下一次进度查询
    */
    function scheduleProgress() {
        stopProgress();
        pollTimer = setTimeout(getProgress, POLL_INTERVAL);
    }

    /*
    停止进度查询
    */
    function stopProgress() {
        if (pollTimer) {
            clearTimeout(pollTimer);
            pollTimer = null;
        }
    }

    /*
    导入结束，跳转到结束页面
    */
    function finish() {
        stopProgress();
        importing = true;
        button.addClass('disabled');
        updateMessage(['导入已结束，正在跳转 ..']);
        Ea.Pages.get(endUrl);
    }

    /*
    请求失败（服务端异常、网络中断、超时等），有限次重试
    */
    function onRequestFailed(message) {
        failedCount++;
        if (failedCount > MAX_FAILED_COUNT) {
            // 超过重试上限后停止轮询，恢复按钮，由用户重新发起导入
            stopProgress();
            importing = false;
            button.removeClass('disabled');
            updateMessage(['无法获取导入进度，请重试或刷新页面查看结果。' + (message ? '（' + message + '）' : '')]);
            return;
        }

        if (failedCount === 1)
            updateMessage(['获取导入进度失败，正在重试 ..' + (message ? '（' + message + '）' : '')]);

        scheduleProgress();
    }

    /*
    更新消息
    */
    function updateMessage(lines) {
        var messageContainer = $('#' + messageContainerId).show();

        $.each(lines || [], function (i, line) {
            messageContainer.append($('<p>', { text: line }));
        });
    }
};
