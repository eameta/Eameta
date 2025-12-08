
$.extend(Ea, {

    /**
    创建提醒框
    **/
    alert: function (message, title, fn) {
        var modal = $('<div class="modal fade hide"/>');
        var modalDialog = $('<div class="modal-dialog modal-dialog-scrollable modal-dialog-centered ea-modal-alert" role="document">').appendTo(modal);
        var modalContent = $('<div class="modal-content">').appendTo(modalDialog);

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
            .append($('<h5/>', { class: 'modal-title', text: title || Ea.$$.MESSAGE }))
            .append($('<button type="button" class="btn-close" data-bs-dismiss="modal" arial-label="Close"></button>'))
            .appendTo(modalContent);

        // body
        var body = $('<div class="modal-body text-break"/>');
        if ($.type(message) === 'string') {
            body.append($('<pre/>', { text: message }));
        } else {
            if (message.html) {
                body.html(message.html);
            } else if (message.text) {
                body.text(message.text);
            }
        }
        body.appendTo(modalContent);

        // footer
        var okButton;
        $('<div class="modal-footer"/>')
            .append(
                $('<div class="buttons"/>')
                    .append(okButton = $('<button/>', {
                        'class': 'btn btn-primary',
                        text: Ea.$$.OK,
                        click: function () {
                            bootstrap.Modal.getInstance(modal.get(0)).hide();
                            (fn || $.noop)();
                        }
                    }))
            ).appendTo(modalContent);

        // 启动对话框
        $('main[ea-page]').append(modal);
        let el = modal.get(0);
        const instance = bootstrap.Modal.getOrCreateInstance(el, { focus: false });
        instance.show();
    }
});