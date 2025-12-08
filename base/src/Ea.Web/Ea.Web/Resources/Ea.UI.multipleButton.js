/**
 * 多次按钮，配合多选执行
 */
(function ($) {
    $.fn.multipleButton = function (options) {
        let button = this,
            btnHtml = button.html(),
            inputId = button.attr('ea-input'),
            idParamName = button.attr('ea-param-name-id'),
            url = button.attr('ea-url'),
            postBackEnd = button.attr('ea-postback-end') === '1';

        button.on('click', function () {
            let ids = JSON.parse($('#' + inputId).val()),
                total = ids.length;
            if (ids.length === 0) {
                return;
            }

            start();
            let success = 0, error = 0, index = 0;
            // 依次调用
            function one() {
                if (index >= ids.length) {
                    refresh(total, success, error);
                    if (error > 0) {
                        Ea.alert('执行完毕！成功 ' + success + '，失败 ' + error + '。');
                    } else {
                        Ea.toast('执行完毕！共计 ' + success + '条。');
                    }
                    end();
                    return;
                } else {
                    refresh(total, success, error);
                }

                Ea.api({
                    url: url + '&' + idParamName + '=' + ids[index],
                    apiSuccess: function (data) {
                        if (data.Code === 'Ok') success++;
                        else error++;
                    },
                    complete: function () {
                        index++;
                        one();
                    }
                })
            }

            one();
        });

        let popover = null;
        // 开始
        function start() {
            button.html('<span class="spinner-border spinner-border-sm" aria-hidden="true"></span> ' + btnHtml);
            // 进度框
            button.attr('data-bs-html', true).attr('data-bs-content', '<p>...</p>');
            popover = new bootstrap.Popover(button.get(0), { container: 'main[ea-page]' });
            popover.show();
        }

        // 结束
        function end() {
            button.prop('disabled', false);
            button.html(btnHtml);
            if (popover) popover.dispose();
            if (postBackEnd) {
                Ea.pb(button);
            }
        }

        // 刷新进度
        function refresh(total, success, error) {
            let percent = Math.round((success + error) / total * 10000) / 100 + '%';

            // 进度
            let progress = '<div class="progress mb-2">'
                + '<div class="progress-bar" role="progressbar" style="width:' + percent + '" aria-valuenow="10" aria-valuemin="0" aria-valuemax="100">' + percent + '</div>'
                + '</div>';
            // 文字描述
            let text = '<p>(<span class="text-success">' + success + '</span> + <span class="text-danger">' + error + "</span>) / " + total + "</p>";

            let popoverId = button.attr('aria-describedby');
            $('#' + popoverId + ' .popover-body').html(progress + text);
        }

        // 侦听选择变化
        button.parentsUntil('form').on('ea:batch-choice-change', function (event, map) {
            if (Object.keys(map).length === 0) {
                button.prop('disabled', true);
            } else {
                button.prop('disabled', false);
            }
        });

        return button;
    };
})(jQuery);
