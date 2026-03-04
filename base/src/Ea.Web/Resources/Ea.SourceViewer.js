
$.extend(Ea, {

    /**
    创建源码查看框
    **/
    sourceViewer: function (source, title, fn) {
        var modal = $('<div class="modal hide"/>');
        var modalDailog = $('<div class="modal-dialog modal-dialog-centered"/>').appendTo(modal);
        var modalContent = $('<div class="modal-content"/>').appendTo(modalDailog);
        Ea.setModalSize(modalDailog, 'Middle');

        var textarea = $('<textarea>', { 'class': 'form-control', 'css': { 'height': '20rem' } });
        textarea.val(source);

        // header
        $('<div class="modal-header"/>')
            .append($('<h5/>', {
                'class': 'modal-title',
                text: title
            }))
            .append($('<button type="button" class="btn-close text-reset" data-bs-dismiss="modal" aria-label="Close"></button>'))
            .appendTo(modalContent);

        // body
        $('<div class="modal-body"/>')
            .append(textarea)
            .appendTo(modalContent);

        // 复制按钮
        var btnCopy = $('<button/>')
            .text('复制到剪切板')
            .addClass('btn btn-outline-primary btn-sm')
            .click(function () {
                textarea.select();
                document.execCommand("copy");
            });

        // footer
        $('<div class="modal-footer"/>')
            .append(btnCopy)
            .appendTo(modalContent);

        bootstrap.Modal.getOrCreateInstance(modal.get(0)).show();
    }
});