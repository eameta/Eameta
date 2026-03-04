
$.extend(Ea, {

    // 创建提示框

    prompt: function (message, fn, options) {
        options = options || {};

        var modal = $('<div class="modal fade hide"/>');
        var modalDialog = $('<div class="modal-dialog modal-dialog-centered" role="document">').appendTo(modal);
        var modalContent = $('<div class="modal-content">').appendTo(modalDialog);
        Ea.setModalSize(modalDialog, 'Small');

        // header
        $('<div class="modal-header"/>')
            .append($('<h5/>', { class: 'modal-title', text: options.title || Ea.$$.CONFIRM_PLEASE }))
            .append($('<button type="button" class="btn-close" data-bs-dismiss="modal" arial-label="Close"></button>'))
            .appendTo(modalContent);

        // body
        var input;
        $('<div class="modal-body"/>')
            .append($('<label/>', {
                class: 'form-label',
                text: message
            }))
            .append($('<div/>').append(input = $('<input type="text" class="form-control"/>')))
            .appendTo(modalContent);
        if (options.value) {
            input.val(options.value);
        }
        // 回车处理为确认
        input.on('keypress', function (event) {
            if (event.which === 13) {
                event.preventDefault();
                okButton.click();
            }
        });

        // footer
        var okButton;
        var footerLeft = $('<div class="col text-start"/>')
            .append($('<button/>', {
                'class': 'btn btn-secondary',
                text: Ea.$$.CANCEL,
                click: function () {
                    bootstrap.Modal.getInstance(modal.get(0)).hide();
                }
            }));
        var footerRight = $('<div class="col text-end"/>')
            .append(okButton = $('<button/>', {
                'class': 'btn btn-primary',
                text: Ea.$$.OK,
                click: function () {
                    bootstrap.Modal.getInstance(modal.get(0)).hide();
                    // 先关闭对话框再执行结果动作，避免结果动作直接刷新页面导致对话框关闭时找不到目标而出错
                    // hide后的销毁通过setTimetou延时了155ms,所以这里动作结果也需要延时执行
                    setTimeout(function () { fn(input.val()); }, 300);
                }
            }));
        $('<div class="row no-gutters"/>')
            .append(footerLeft)
            .append(footerRight)
            .appendTo($('<div class="container-fluid"/>').appendTo($('<div class="modal-footer"/>').appendTo(modalContent)));

        // 启动对话框
        $('main[ea-page]').append(modal);
        modal.on('shown.bs.modal', function () {
            input.focus();
        });
        new bootstrap.Modal(modal.get(0), { focus: true }).show()
    }
});