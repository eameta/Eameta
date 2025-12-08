
$.extend(Ea, {

    /**
    创建禁止框
    **/
    forbid: function (message, title, footMsg) {
        var modal = $('<div class="modal fade hide"/>');
        var modalDialog = $('<div class="modal-dialog modal-dialog-scrollable modal-dialog-centered ea-modal-alert" role="document">').appendTo(modal);
        var modalContent = $('<div class="modal-content text-bg-danger">').appendTo(modalDialog);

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
            .appendTo(modalContent);

        // body
        var body = $('<div class="modal-body text-break"/>');
        if ($.type(message) === 'string') {
            body.append($('<div/>', { text: message }));
        } else {
            if (message.html) {
                body.html(message.html);
            } else if (message.text) {
                body.text(message.text);
            }
        }
        body.appendTo(modalContent);

        // footer
        if (footMsg) {
            $('<div class="modal-footer"/>')
                .append($('<div class=""/>').text(footMsg))
                .appendTo(modalContent);
        }

        // 启动对话框
        $('main[ea-page]').append(modal);
        new bootstrap.Modal(modal.get(0), { backdrop: 'static' }).show();
    }
});