/**
应用包导出控制，提供进度轮询
@class Ea.ApplicationPackageExport
@constructor
@param buttonId {String} 按钮ClientId
@param includeLossCheckboxId {String} 包括不安全升级
@param messageContainerId {String} 消息面板ClientId
@param exportUrl {String} 导出页面地址
@param progressUrl {String} 进度查询页面地址
@param downloadUrl {String} 下载页面地址（仅当导出结束时生效）
*/
Ea.ApplicationPackageImport = function (buttonId, includeLossCheckboxId, messageContainerId, importUrl, progressUrl, endUrl) {

    var importing;
    var button = $('#' + buttonId);
    var includeLossCheckbox = $('#' + includeLossCheckboxId);

    button.click(function () {
        // 避免重复执行
        if (importing) return;
        importing = true;
        importCompleted = false;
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
            apiSuccess: function (data) {
                getProgress();
            }
        });
    }

    /*
    获取进度
    */
    function getProgress() {
        Ea.api({
            url: progressUrl + '&' + Ea.uniqueId(),
            dataType: 'json',
            apiSuccess: function (data) {
                if (data.logs)
                    updateMessage(data.logs);

                if (data.isCompleted) {
                    updateMessage(data.logs);
                    Ea.Pages.get(endUrl);
                } else {
                    setTimeout(getProgress, 1000);
                }
            }
        });
    }

    /*
    更新消息
    */
    function updateMessage(lines) {
        var messageContainer = $('#' + messageContainerId).show();

        $.each(lines, function (i, line) {
            messageContainer.append($('<p>', { text: line }));
        });
    }
};