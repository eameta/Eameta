
$.extend(Ea, {

    /**
    创建确认框
    **/
    confirm: function (message, fn1, fn2) {
        let modal = $('<div class="modal fade hide"/>');
        let modalDialog = $('<div class="modal-dialog modal-dialog-scrollable modal-dialog-centered ea-modal-confirm" role="document">').appendTo(modal);
        let modalContent = $('<div class="modal-content">').appendTo(modalDialog);

        // header
        $('<div/>', {
            'class': 'modal-header',
            dblclick: function () {
                if (modalDialog.hasClass('modal-full')) {
                    modalDialog.removeClass('modal-full');
                } else {
                    modalDialog.addClass('modal-full');
                }
            }
        })
            .append($('<h5/>', { class:'modal-title', text: Ea.$$.CONFIRM_PLEASE }))
            .append($('<button type="button" class="btn-close" data-bs-dismiss="modal" arial-label="Close"></button>'))
            .appendTo(modalContent);

        // body
        $('<div class="modal-body text-break"/>')
            .append($('<p/>', {
                text: message
            }))
            .appendTo(modalContent);

        // footer
        let footerLeft = $('<div class="col text-start"/>')
            .append($('<button/>', {
                'class': 'btn btn-secondary',
                text: Ea.$$.CANCEL,
                click: function () {
                    instance.hide();
                    (fn2 || $.noop)();
                }
            }));
        let footerRight = $('<div class="col text-end"/>')
            .append($('<button/>', {
                'class': 'btn btn-primary',
                text: Ea.$$.OK,
                click: function () {
                    instance.hide();
                    (fn1 || $.noop)();
                }
            }));
        $('<div class="row"/>')
            .append(footerLeft)
            .append(footerRight)
            .appendTo($('<div class="container"/>').appendTo($('<div class="modal-footer"/>').appendTo(modalContent)));

        // 启动对话框
        $('main[ea-page]').append(modal);
        let el = modal.get(0);
        const instance = bootstrap.Modal.getOrCreateInstance(el);
        el.addEventListener('hidden.bs.modal', function () {
            modal.remove();
            instance.dispose();

        });
        instance.show();
    }
});

// 确认后提交
Ea.cpb = Ea.confirmPostBack = function (message, invoker, uniqueId, argument) {
    Ea.confirm(message, function () {
        // 延迟执行，避免Modal关闭的清理动作未执行完成，导致页面无法滚动
        setTimeout(function () {
            Ea.pb(invoker, uniqueId, argument);
        }, 300);
    }, null);
};