/*
 * 后台任务按钮
 */
Ea.UI.bgTaskButton = function (options) {

    var button = $("#" + options.button);
    var buttonEl = button.get(0);

    function start() {
        button.attr("disabled", true);
        Ea.api({
            url: options.createUrl,
            apiSuccess: function (data) {
                // Ea.log(data);
                moveNext(data);
            }
        });
    }

    function moveNext(task) {
        // 显示进度
        refresh(task);

        if (task.IsError || task.ItemCompletedCount === task.ItemTotal) {
            // 发生错误 或 子任务执行完毕
            button.removeAttr("disabled");
            return;
        }

        // 继续执行
        Ea.api({
            url: options.moveNextUrl + '?' + $.param({ task: task.Id }),
            apiSuccess: function (data) {
                moveNext(data);
            }
        });
    }

    function refresh(task) {
        var percent = Math.round(task.ItemCompletedCount / task.ItemTotal * 10000) / 100 + '%';

        // 进度
        var progress = '<div class="progress mb-2">'
            + '<div class="progress-bar" role="progressbar" style="width:' + percent + '" aria-valuenow="10" aria-valuemin="0" aria-valuemax="100">' + percent + '</div>'
                + '</div>';
        // 文字描述
        var text = "<p>共" + task.ItemTotal + "项，已执行" + task.ItemCompletedCount + "项<br>" + task.TimeconsumingBrief + "</p>";
        if (task.ItemFailureCount > 0) {
            text += '<p class="text-danger">执行失败' + task.ItemFailureCount + "项</p>";
        }

        // 内容
        var content = progress + text;

        //Ea.log(content);
        //button.attr('data-bs-content', content);
        var popoverId = button.attr('aria-describedby');
        $('#' + popoverId + ' .popover-body').html(content);
    }

    button.attr('data-bs-placement', 'left')
        //.attr('data-bs-title', '执行进度')
        .attr('data-bs-html', true)
        .attr('data-bs-content', '<p>即将开始，请稍候</p>');
    new bootstrap.Popover(buttonEl, {container:'main[ea-page]'});
    button.click(start);
};