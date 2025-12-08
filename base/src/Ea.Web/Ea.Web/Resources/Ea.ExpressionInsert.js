/**
表达式插入模式窗口
@class Ea.ExpressionInsert
**/
Ea.ExpressionInsert = function (options, insertHandler) {

    // 插入条件到指定位置
    function insert(expression, offset, isClose) {
        insertHandler(expression, offset);
        if (isClose) {
            modalObj.hide();
        }
    }

    // 创建弹出窗口
    function createModal() {
        let tabs = $('<div/>');
        // 标签区
        let ul = $('<ul class="nav nav-tabs"/>').appendTo(tabs);
        // 内容区
        let tabContent = $('<div class="tab-content"/>').appendTo(tabs);

        Ea.ExpressionInsert.BentityTab(ul, tabContent, true, options.expressionResource, insert);
        Ea.ExpressionInsert.SpecialTab(ul, tabContent, false, options.specialStandards, insert);
        Ea.ExpressionInsert.FunctionTab(ul, tabContent, false, insert);
        Ea.ExpressionInsert.OperatorTab(ul, tabContent, false, insert);

        let modal = $('<div class="modal hide"/>');
        let modalDialog = $('<div class="modal-dialog modal-dialog-scrollable"/>').appendTo(modal);
        let modalContent = $('<div class="modal-content h-100"/>').appendTo(modalDialog);
        Ea.setModalSize(modalDialog, 'Large');

        // header
        $('<div class="modal-header"/>')
            .append($('<h5/>', { 'class': 'modal-title', text: '插入表达式' }))
            .append($('<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>'))
            .appendTo(modalContent);

        // body
        $('<div class="modal-body"/>')
            .append(tabs)
            .appendTo(modalContent);

        return modal;
    }

    this.open = function () {
        let modal = createModal();
        $('main[ea-page]').append(modal);
        modal.get(0).addEventListener('hidden.bs.modal', event => {
            if (modal) modal.remove();
            modal = null;
        });
        let modalObj = bootstrap.Modal.getOrCreateInstance(modal.get(0));
        modalObj.show();
    };
};


/*
 * 操作符及其它新增标签面板
 */
Ea.ExpressionInsert.OperatorTab = function (ul, tabContent, isActived, insertHandler) {
    $('<li class="nav-item">')
        .append($('<a>', {
            'class': 'nav-link' + (isActived ? ' active' : ''),
            text: '操作符及其它',
            href: '#operatortab',
            'data-bs-toggle': 'tab'
        }))
        .appendTo(ul);

    var pane = $('<div class="tab-pane' + (isActived ? ' active' : '') + '" id="operatortab">');

    function addOperatorBtn(container, operator, title) {
        $('<button>', {
            type: 'button',
            'class': 'btn btn-primary btn-sm me-2',
            title: title,
            text: operator === ' ' ? '　': operator,
            click: function () {
                insertHandler(operator, 0, false);
            }
        }).appendTo(container);
    }

    var operators1 = $('<div class="m-3">').appendTo(pane);
    addOperatorBtn(operators1, '+', '加');
    addOperatorBtn(operators1, '-', '减');
    addOperatorBtn(operators1, '*', '乘');
    addOperatorBtn(operators1, '/', '除');
    addOperatorBtn(operators1, '%', '取模');

    var operators2 = $('<div class="m-3">').appendTo(pane);
    addOperatorBtn(operators2, '<', '小于');
    addOperatorBtn(operators2, '<=', '小于等于');
    addOperatorBtn(operators2, '>', '大于');
    addOperatorBtn(operators2, '>=', '大于等于');
    addOperatorBtn(operators2, '==', '等于');
    addOperatorBtn(operators2, '!=', '不等于');

    var operators3 = $('<div class="m-3">').appendTo(pane);
    addOperatorBtn(operators3, '&&', '并且');
    addOperatorBtn(operators3, '||', '或者');
    addOperatorBtn(operators3, '!', '否');

    var operators4 = $('<div class="m-3">').appendTo(pane);
    addOperatorBtn(operators4, '( )', '括号');
    addOperatorBtn(operators4, ',', '逗号');
    addOperatorBtn(operators4, '"', '双引号');
    addOperatorBtn(operators4, ' ', '空格');

    var operators5 = $('<div class="m-3">').appendTo(pane);
    addOperatorBtn(operators5, 'true', '布尔真');
    addOperatorBtn(operators5, 'false', '布尔假');

    tabContent.append(pane);
};