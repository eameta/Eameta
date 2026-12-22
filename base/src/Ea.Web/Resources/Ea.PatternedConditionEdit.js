/**
逻辑表达式友好编辑控件
@namespace Ea
@class Ea.PatternedConditionEdit
@constructor
@param handerName {String} 本对象的全局变量名
@param valueInputId {String} 值输入框标识
@param expressionResource {String} 表达式资源
@param initialExpression {String} （表达式）初始值
@param options {Object}

    options = {
        // 在顶层打开（默认为真）
        isTop: true,
        // 设置当前值后调用
        onval: function(){}
    }
**/
Ea.PatternedConditionEdit = function (handlerName, valueInputId, expressionResource, options) {
    window[handlerName] = this;
    var valueInput = $('#' + valueInputId);
    options = $.extend({isTop: true}, options);

    /**
    弹出表达式编辑窗口。
    @method edit
    **/
    this.edit = function () {
        let expression = valueInput.val();
        let params;
        if ((expressionResource.length + expression.length) < 1024) {
            params = { r: expressionResource, e: expression, c: handlerName, ta: options.toAlias ? 1 : 0 };
        } else {
            // 超过url长度，采用二次传参的方式
            params = { c: handlerName, ta: options.toAlias ? 1 : 0 };
        }
        const url = Ea.$.patternedConditionEditUrl + '?' + $.param(params);
        if (options.isTop) {
            Ea.modalTop(url, 'ExtraLarge');
        } else {
            Ea.modal(url, 'ExtraLarge');
        }
    };

    /**
    设置返回值，一般由弹出窗口回调。
    @method val
    **/
    this.val = function (value, displayPlain, displayHtml) {
        valueInput.val(value);
        if (options.onval) options.onval(value, displayPlain, displayHtml);
    };

    /**
     * 获取表达式资源
     * @returns
     */
    this.getResource = function () { return expressionResource; }

    /**
     * 获取表达式
     * @returns
     */
    this.getExpression = function () { return valueInput.val(); }
};

/**
 * 快捷选择控件
 */
Ea.PatternedConditionEdit.ShortcutSelect = function (select) {

    var val2ElMap = {};

    /**
     * 注册值和对应显示的控件
     * @param {any} value
     * @param {any} el
     */
    this.register = function (value, el) {
        val2ElMap[value] = (typeof el === 'string' ? $('#' + el) : el);
        return this;
    };

    if (typeof select === 'string')
        select = $('#' + select);

    // 切换
    function toggle(current) {
        $.each(val2ElMap, function (v, el) {
            if (v === current) el.show();
            else el.hide();
        });
    }

    select.on('change', function () {
        toggle($(this).val());
    });

    $(function ($) {
        toggle(select.val());
    });
};

/*
 * 逻辑表达式友好编辑器页面
 */
Ea.PatternedConditionEdit.Page = function (operationPanelContainerId, actionInputId, coordinatesInputId, treeId, expressionResource, specialStandards, isEmpty, selectedCoordinates) {

    var operationPanelContainer = $('#' + operationPanelContainerId);
    var actionInput = $('#' + actionInputId);
    var currentCoordinates = selectedCoordinates;
    var currentCell;

    // 插入表达式到当前位置
    function insert(operator, expression) {
        actionInput.val(Ea.stringify(['insert', currentCoordinates, operator, expression]));
        Ea.pb(actionInputId);
    }

    // 删除当前位置的表达式
    function remove() {
        actionInput.val(Ea.stringify(['remove', currentCoordinates]));
        Ea.pb(actionInputId);
    }

    // 增减否包装
    function not(isAdd) {
        actionInput.val(Ea.stringify(['not', isAdd, currentCoordinates]));
        Ea.pb(actionInputId);
    }

    var addModal = new Ea.PatternedConditionEdit.AddModal(expressionResource, specialStandards, insert);
    var unwrapNotButton;

    var icon_add = '<svg fill="currentColor" class="bi bi-plus-lg" viewBox="0 0 16 16" id="plus-lg" xmlns="http://www.w3.org/2000/svg"><path fill-rule="evenodd" d="M8 2a.5.5 0 0 1 .5.5v5h5a.5.5 0 0 1 0 1h-5v5a.5.5 0 0 1-1 0v-5h-5a.5.5 0 0 1 0-1h5v-5A.5.5 0 0 1 8 2z"></path></svg>',
        icon_and = '<svg fill="currentColor" viewBox="0 0 1024 1024" version="1.1" xmlns="http://www.w3.org/2000/svg" p-id="933" width="200" height="200"><path d="M253.66 885a225.13 225.13 0 0 1-54.46-6.62c-42.24-10.55-77.49-33-99.26-63.24-23.52-32.6-35.26-68.57-34.94-106.88 0.29-32.07 9.2-66.18 26.48-101.39 27-54.93 71.62-106.41 103.51-140.8-5.23-7-10.37-13.8-15.41-20.45-39.78-52.46-74.13-97.77-78.64-172.07C97.65 219 112.53 171.17 142.85 139a122.79 122.79 0 0 1 90.31-39c36.71 0 72.9 13.74 99.3 37.7 22.1 20.06 48.44 57.1 48.44 119.69 0 101.6-47.64 150.37-102.8 206.84l-6.79 7c42.92 60.12 44.37 62.29 60.17 86.06 11 16.58 29.94 45 77.86 115.39q0.87-11.54 0.73-23.82l58.84-0.64c0.37 33.8-4 64.74-13.1 92.54 15.32 22.39 32.54 47.52 51.95 75.79l-48.52 33.3q-18.08-26.34-33.7-49.15c-24.88 34.31-59.83 59.59-101.26 73.21A227.12 227.12 0 0 1 253.66 885z m-23.5-370.21c-32.47 35.71-65 75.6-85.83 118-13.37 27.24-20.25 52.81-20.46 76-0.23 25.88 7.56 49.43 23.82 72 13.65 19 37 33.35 65.77 40.54a168.82 168.82 0 0 0 92.46-3.33c30.27-9.95 55.59-28.47 73.22-53.58a149.1 149.1 0 0 0 10.16-16.72c-69.68-102-93.76-138.21-106.82-157.84C268 568.14 266 565 230.15 514.84z m3-356c-18.74 0-34.71 6.87-47.46 20.41-18.81 20-28.29 53-26 90.69 3.43 56.51 28.63 89.76 66.79 140.08 3.2 4.22 6.44 8.49 9.72 12.85 51.7-52.93 85.84-88 85.84-165.51 0-33-9.81-58.56-29.15-76.11-15.7-14.2-37.47-22.33-59.74-22.33zM702.37 885a225.13 225.13 0 0 1-54.46-6.62c-42.24-10.55-77.49-33-99.26-63.24-23.51-32.65-35.26-68.62-34.91-106.93 0.29-32.07 9.2-66.18 26.48-101.39 27-54.93 71.62-106.41 103.51-140.8-5.23-7-10.37-13.8-15.41-20.45-39.78-52.46-74.13-97.77-78.64-172.07-3.32-54.5 11.56-102.33 41.88-134.5a122.79 122.79 0 0 1 90.31-39c36.71 0 72.9 13.74 99.3 37.7 22.1 20.06 48.44 57.1 48.44 119.69 0 101.6-47.64 150.37-102.8 206.84l-6.79 7c42.92 60.12 44.37 62.29 60.17 86.06 11 16.58 29.94 45 77.86 115.39q0.87-11.54 0.73-23.82l58.84-0.64c0.37 33.8-4 64.74-13.1 92.54 15.32 22.39 32.54 47.52 51.95 75.79L908 849.83q-18.08-26.34-33.7-49.15c-24.92 34.32-59.87 59.59-101.3 73.2A227.12 227.12 0 0 1 702.37 885z m-23.5-370.21c-32.47 35.71-65 75.6-85.83 118-13.37 27.24-20.25 52.81-20.46 76-0.23 25.88 7.56 49.43 23.82 72 13.65 19 37 33.35 65.77 40.54a168.82 168.82 0 0 0 92.46-3.33c30.27-9.95 55.59-28.47 73.22-53.58A149.13 149.13 0 0 0 838 747.7c-69.68-102-93.76-138.21-106.82-157.84-14.43-21.72-16.5-24.86-52.32-75.02z m3-356c-18.74 0-34.71 6.87-47.46 20.41-18.81 20-28.29 53-26 90.69 3.43 56.51 28.63 89.76 66.79 140.08 3.2 4.22 6.44 8.49 9.72 12.85 51.7-52.93 85.84-88 85.84-165.51 0-33-9.81-58.56-29.15-76.11-15.7-14.2-37.47-22.33-59.74-22.33z" p-id="934"></path></svg>',
        icon_or = '<svg fill="currentColor" viewBox="0 0 1024 1024" version="1.1" xmlns="http://www.w3.org/2000/svg"><path d="M445.12 98.16v828.85h-63.79V98.16zM636.89 98.15V927H573.1V98.15z" p-id="3194"></path></svg>',
        icon_not = '<svg fill="currentColor" class="bi bi-exclamation" viewBox="0 0 16 16" id="exclamation" xmlns="http://www.w3.org/2000/svg"><path d="M7.002 11a1 1 0 1 1 2 0 1 1 0 0 1-2 0zM7.1 4.995a.905.905 0 1 1 1.8 0l-.35 3.507a.553.553 0 0 1-1.1 0L7.1 4.995z"></path></svg>',
        icon_remove = '<svg fill="currentColor" class="bi bi-trash" viewBox="0 0 16 16" id="trash" xmlns="http://www.w3.org/2000/svg"><path d="M5.5 5.5A.5.5 0 0 1 6 6v6a.5.5 0 0 1-1 0V6a.5.5 0 0 1 .5-.5zm2.5 0a.5.5 0 0 1 .5.5v6a.5.5 0 0 1-1 0V6a.5.5 0 0 1 .5-.5zm3 .5a.5.5 0 0 0-1 0v6a.5.5 0 0 0 1 0V6z"></path><path fill-rule="evenodd" d="M14.5 3a1 1 0 0 1-1 1H13v9a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V4h-.5a1 1 0 0 1-1-1V2a1 1 0 0 1 1-1H6a1 1 0 0 1 1-1h2a1 1 0 0 1 1 1h3.5a1 1 0 0 1 1 1v1zM4.118 4L4 4.059V13a1 1 0 0 0 1 1h6a1 1 0 0 0 1-1V4.059L11.882 4H4.118zM2.5 3V2h11v1h-11z"></path></svg>';

    // 表达式为空时，仅显示一个插入按钮
    if (isEmpty) {
        // 插入与表达式按钮
        $('<button type="button" class="btn btn-primary btn-sm"><i class="icon">' + icon_add + '</i> 条件表达式</button>')
            .appendTo(operationPanelContainer)
            .bind('click', function () {
                addModal.open('&&');
            });
    } else {
        // 插入与表达式按钮
        $('<button type="button" class="btn btn-primary btn-sm"><i class="icon">' + icon_and + '</i> 与(并且)</button>')
            .appendTo(operationPanelContainer)
            .bind('click', function () {
                addModal.open('&&');
            });

        // 插入或表达式按钮
        $('<button type="button" class="btn btn-success btn-sm"><i class="icon">' + icon_or + '</i> 或(或者)</button>')
            .appendTo(operationPanelContainer)
            .bind('click', function () {
                addModal.open('||');
            });

        // 否表达式包装按钮
        $('<button type="button" class="btn btn-warning btn-sm"><i class="icon">' + icon_not + '</i> 加否</button>')
            .appendTo(operationPanelContainer)
            .bind('click', function () {
                not(true);
            });
        unwrapNotButton = $('<button type="button" class="btn btn-warning btn-sm"><i class="icon">' + icon_not + '</i> 去否</button>')
            .appendTo(operationPanelContainer)
            .bind('click', function () {
                if (!$(this).hasClass('disabled')) not(false);
            });

        $('<button type="button" class="btn btn-danger btn-sm"><i class="icon">' + icon_remove + '</i> 删除</button>')
            .appendTo(operationPanelContainer)
            .bind('click', function () {
                remove();
            });
    }

    if (!isEmpty) {
        // 选取指定格子代表的表达式
        function selectCell(cell) {
            if (currentCell) $(currentCell).removeClass('active');

            currentCell = cell;
            $(currentCell).addClass('active');
            currentCoordinates = $(currentCell).attr('coordinates');
            if ($(currentCell).attr('unwrap-not')) unwrapNotButton.removeClass('disabled');
            else unwrapNotButton.addClass('disabled');
        }

        // 绑定事件
        var cells = $('#' + treeId).find('td').bind('click', function () { selectCell(this); });

        cells.each(function () {
            if ($(this).attr('coordinates') === selectedCoordinates) {
                selectCell(this);
                return false;
            }
            return true;
        });
    }
};

/*
 * 新增条件表达式模式窗口
 */
Ea.PatternedConditionEdit.AddModal = function (expressionResource, specialStandards, insertHandler) {
    let currentOperator = '&&';

    // 插入条件到指定位置
    function insert(expression) {
        insertHandler(currentOperator, expression);
    }

    function createModel() {
        let tabs = $('<div class="ea-tab-control"/>');
        // 标签区
        let ul = $('<ul class="nav nav-tabs"/>').appendTo(tabs);
        // 内容区
        let tabContent = $('<div class="tab-content"/>').appendTo(tabs);

        Ea.PatternedConditionEdit.BentityTab(ul, tabContent, true, expressionResource, insert);
        Ea.PatternedConditionEdit.SpecialTab(ul, tabContent, false, specialStandards, insert);
        Ea.PatternedConditionEdit.PlainTab(ul, tabContent, false, insert);

        let modal = $('<div class="modal hide"/>');
        let modalDialog = $('<div class="modal-dialog"/>').appendTo(modal);
        let modalContent = $('<div class="modal-content"/>').appendTo(modalDialog);
        Ea.setModalSize(modalDialog, 'Large');

        // header
        $('<div class="modal-header"/>')
            .append($('<h5/>', { 'class': 'modal-title', text: '加入条件' }))
            .append($('<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>'))
            .appendTo(modalContent);

        // body
        $('<div class="modal-body"/>')
            .append(tabs)
            .appendTo(modalContent);

        return modal;
    }

    this.open = function (operator) {
        let modal = createModel();
        $('main[ea-page]').append(modal);
        modal.get(0).addEventListener('hidden.bs.modal', event => {
            if (modal) modal.remove();
            modal = null;
        });
        currentOperator = operator;
        bootstrap.Modal.getOrCreateInstance(modal.get(0)).show();
    };
};

/*
 * 直接表达式新增标签面板
 */
Ea.PatternedConditionEdit.PlainTab = function (ul, tabContent, isActived, insertHandler) {
    $('<li class="nav-item">')
        .append($('<a>', {
            'class': 'nav-link' + (isActived ? ' active' : ''),
            text: '直接条件',
            href: '#plaintab',
            'data-bs-toggle': 'tab'
        }))
        .appendTo(ul);

    var pane = $('<div class="tab-pane' + (isActived ? ' active' : '') + '" id="plaintab">');
    var textarea = $('<textarea class="form-control" style="height:230px;width:100%">').appendTo($('<div class="textarea-container">').appendTo(pane));
    var btnBar = $('<div class="mt-3 text-center">').appendTo(pane);

    $('<button>', {
        type: 'button',
        'class': 'btn btn-primary',
        text: '加入',
        click: function () {
            insertHandler(textarea.val());
        }
    })
        .appendTo(btnBar);

    tabContent.append(pane);
};