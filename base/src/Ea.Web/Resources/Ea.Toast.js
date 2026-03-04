
$.extend(Ea, {

    /**
    创建自关闭提示框
    **/
    toast: function (message, fn) {
        var container = $('.ea-toast');
        if (container.length === 0) {
            container = $('<div class="toast-container top-50 start-50 translate-middle ea-toast"/>').appendTo(document.body);
        }

        var el = $('<div class="toast text-bg-warning border-0"/>').appendTo(container);

        // body
        var body = $('<div class="toast-body"/>');
        if ($.type(message) === 'string') {
            body.text(message);
        } else {
            if (message.html) {
                body.html(message.html);
            } else if (message.text) {
                body.text(message.text);
            }
        }
        body.appendTo(el);

        // 启动
        new bootstrap.Toast(el.get(0)).show();
    }
});