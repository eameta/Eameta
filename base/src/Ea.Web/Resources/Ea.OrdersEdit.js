/**
逻辑表达式友好编辑控件
@namespace Ea
@class Ea.OrdersEdit
@constructor
@param handerName {String} 本对象的全局变量名
@param valueInputId {String} 值输入框标识
@param expressionResource {String} 表达式资源
@param initialExpression {String} （表达式）初始值
@param options {Object}

    options = {
       // 设置当前值后调用
       onval: function(){}
    }
**/
Ea.OrdersEdit = function (handlerName, valueInputId, expressionResource, options) {
    window[handlerName] = this;
    let valueInput = $('#' + valueInputId);

    /**
    弹出表达式编辑窗口。
    @method edit
    **/
    this.edit = function () {
        let url = Ea.$.ordersEditUrl + '?' + $.param({ r: expressionResource, e: valueInput.val(), c: handlerName });
        Ea.modalTop(url, 'Large');
    };

    /**
    设置返回值，一般由弹出窗口回调。
    @method val
    **/
    this.val = function (value, displayText) {
        valueInput.val(value);
        if (options.onval) options.onval(value, displayText);
    };
};

Ea.OrdersEdit.toggleShortcutSelect = function (value, plainInputId) {
    if (value === '#') {
        $('#' + plainInputId).show();
    } else {
        $('#' + plainInputId).hide();
    }
};

/*
 * 排序表达式编辑器页面
 */
Ea.OrdersEdit.Page = function (operationPanelContainerId, actionInputId, expressionResource) {

    let operationPanelContainer = $('#' + operationPanelContainerId);
    let actionInput = $('#' + actionInputId);

    // 插入表达式到当前位置
    function insert(expression, direction) {
        actionInput.val(Ea.stringify(['insert', expression, direction]));
        Ea.pb(actionInputId);
    }

    let addModal = new Ea.OrdersEdit.AddModal(expressionResource, insert);

    // 插入与表达式按钮
    $('<button type="button" class="btn btn-primary btn-sm">新增排序项</button>')
        .appendTo(operationPanelContainer)
        .bind('click', function () {
            addModal.open();
        });
};

/*
 * 新增条件表达式模式窗口
 */
Ea.OrdersEdit.AddModal = function (expressionResource, insertHandler) {
    let tabs = $('<div/>');

    // 插入表达式到指定位置
    function insert(expression, direction) {
        insertHandler(expression, direction);
    }

    // 标签区
    let ul = $('<ul class="nav nav-tabs"/>').appendTo(tabs);
    // 内容区
    let tabContent = $('<div class="tab-content"/>').appendTo(tabs);

    Ea.OrdersEdit.BentityTab(ul, tabContent, true, expressionResource, insert);
    Ea.OrdersEdit.PlainTab(ul, tabContent, false, insert);

    let modal = $('<div class="modal hide"/>');
    let modalDialog = $('<div class="modal-dialog"/>').appendTo(modal);
    let modalContent = $('<div class="modal-content"/>').appendTo(modalDialog);
    Ea.setModalSize(modalDialog, 'Middle');

    // header
    $('<div class="modal-header"/>')
        .append($('<h5/>', { 'class': 'modal-title', text: '加入表达式' }))
        .append($('<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>'))
        .appendTo(modalContent);

    // body
    $('<div class="modal-body"/>')
        .append(tabs)
        .appendTo(modalContent);

    this.open = function () {
        if (modal.data('modal')) modal.data('modal').show();
        else bootstrap.Modal.getOrCreateInstance(modal.get(0)).show();
    };
};

/*
 * 表单表达式新增标签面板
 * 表单类、关系类、字段类
 */
Ea.OrdersEdit.BentityTab = function (ul, tabContent, isActived, expressionResource, insertHandler) {
    $('<li class="nav-item">')
        .append($('<a>', {
            'class': 'nav-link' + (isActived ? ' active' : ''),
            text: '表单类条件',
            href: '#bentitytab',
            'data-bs-toggle': 'tab'
        }))
        .appendTo(ul);

    let pane = $('<div class="tab-pane' + (isActived ? ' active' : '') + '" id="bentitytab">');

    let formPanel = $('<div class="mb-3">').appendTo(pane);

    // 数据源前缀（表单）选择
    let sourcePrefixSelect;
    $('<div class="mb-3">')
        .append($('<label>', { 'class': 'form-label', text: '表单' }))
        .append(sourcePrefixSelect = $('<select>', {
            'class': 'form-select',
            change: function () {
                let value = $.parseJSON($(this).val());
                refresh(value[0], value[1]);
            }
        }))
        .appendTo(formPanel);
    $.each(expressionResource.queriables, function (i, variableSource) {
        Ea.Select.add(sourcePrefixSelect, variableSource.displayName + '(' + variableSource.entity + ')', Ea.stringify([variableSource.name, variableSource.entity]));
    });
    $.each(expressionResource.variables, function (i, variableSource) {
        Ea.Select.add(sourcePrefixSelect, '$' + variableSource.displayName + '(' + variableSource.entity + ')', Ea.stringify([variableSource.name, variableSource.entity]));
    });

    // 关系前缀（关联）选择
    let joinPrefixSelect;
    $('<div class="mb-3">')
        .append($('<label>', { 'class': 'form-label', text: '关联关系' }))
        .append(joinPrefixSelect = $('<select>', {
            'class': 'form-select',
            change: function () {
                let variableSource = $.parseJSON(sourcePrefixSelect.val());
                refresh(variableSource[0], variableSource[1], joinPrefixSelect.val());
            }
        }))
        .appendTo(formPanel);
    function refreshJoins(joins) {
        //log.debug('refreshJoins');
        Ea.Select.add(joinPrefixSelect, '', '');
        if (joins)
            $.each(joins, function (i, join) {
                Ea.Select.add(joinPrefixSelect, join.displayName, join.joinPrefix);
            });
    }

    // 字段选择
    let bfieldSelect;
    $('<div class="mb-3">')
        .append($('<label>', { 'class': 'form-label', text: '字段' }))
        .append(bfieldSelect = $('<select>', {
            'class': 'form-select'
        }))
        .appendTo(formPanel);
    function refreshBfields(bfields) {
        //log.debug(bfields);
        bfieldSelect.empty();
        if (!bfields) return;

        $.each(bfields, function (i, bfield) {
            Ea.Select.add(bfieldSelect, bfield.displayName, bfield.expression);
        });
    }

    let defaultInfo = expressionResource['default'];
    if (defaultInfo) {
        refreshJoins(defaultInfo.joins);
        refreshBfields(defaultInfo.bfields);
    }

    // 刷新选择项
    function refresh(sourcePrefix, entityName, joinPrefix) {
        let url = Ea.$.Expressive.ordersUrl;
        if (joinPrefix || joinPrefix === '') url += '?' + $.param({ 'SourcePrefix': sourcePrefix, 'Entity': entityName, 'JoinPrefix': joinPrefix });
        else url += '?' + $.param({ 'SourcePrefix': sourcePrefix, 'Entity': entityName });
        $.ajax({
            type: 'POST',
            url: url,
            data: expressionResource.serialization,
            dataType: 'json',
            success: function (data) {
                //debugger;
                if (data.joins) refreshJoins(data.joins);
                if (data.bfields) refreshBfields(data.bfields);
            },
            error: function (jqXHR, textStatus, errorThrown) {
                Ea.alert('error!' + textStatus);
            }
        });
    }

    // 加入按钮
    let buttons = $('<div class="text-center">').appendTo(pane);
    $('<button>', {
        type: 'button',
        'class': 'btn btn-primary mx-2',
        text: '正序加入',
        click: function () {
            insertHandler(bfieldSelect.val(), 'Asc');
        }
    }).appendTo(buttons);

    $('<button>', {
        type: 'button',
        'class': 'btn btn-primary mx-2',
        text: '逆序加入',
        click: function () {
            insertHandler(bfieldSelect.val(), 'Desc');
        }
    }).appendTo(buttons);

    tabContent.append(pane);
};

/*
 * 直接表达式新增标签面板
 */
Ea.OrdersEdit.PlainTab = function (ul, tabContent, isActived, insertHandler) {
    $('<li class="nav-item">')
        .append($('<a>', {
            'class': 'nav-link' + (isActived ? ' active' : ''),
            text: '直接条件',
            href: '#plaintab',
            'data-bs-toggle': 'tab'
        }))
        .appendTo(ul);

    let pane = $('<div class="tab-pane' + (isActived ? ' active' : '') + '" id="plaintab">');

    let textarea = $('<textarea style="height:230px;width:100%">').appendTo($('<div class="textarea-container">').appendTo(pane));

    // 加入按钮
    let buttons = $('<div class="text-center">').appendTo(pane);
    $('<button>', {
        type: 'button',
        'class': 'btn btn-primary mx-2',
        text: '正序加入',
        click: function () {
            insertHandler(textarea.val(), 'Asc');
        }
    }).appendTo(buttons);

    $('<button>', {
        type: 'button',
        'class': 'btn btn-primary mx-2',
        text: '逆序加入',
        click: function () {
            insertHandler(textarea.val(), 'Desc');
        }
    }).appendTo(buttons);

    tabContent.append(pane);
};