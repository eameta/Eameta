/*
 * 函数新增标签面板
 */
Ea.ExpressionInsert.FunctionTab = function (ul, tabContent, isActived, insertHandler) {
    $('<li class="nav-item">')
        .append($('<a>', {
            'class': 'nav-link' + (isActived ? ' active' : ''),
            text: '函数',
            href: '#function2tab',
            'data-bs-toggle': 'tab'
        }))
        .appendTo(ul);

    var pane = $('<div class="tab-pane' + (isActived ? ' active' : '') + '" id="function2tab">');
    var formPanel = $('<div class="mb-3">').appendTo(pane);

    // 函数类型
    let categorySelect;
    let currentCategory = null;
    let currentFun = null;
    formPanel
        .append($('<label>', { 'class': 'form-label', text: '类型' }))
        .append(categorySelect = $('<select>', { 'class': 'form-select' }));
    $.each($Ea.Expressive.functions, function (i, category) {
        if (!currentCategory) currentCategory = category;
        Ea.Select.add(categorySelect, category.displayName, category.name);
    });
    categorySelect.on('change', function () { refreshFuns($(this).val()) });

    // 函数
    let functionSelect;
    formPanel
        .append($('<label>', { 'class': 'form-label', text: '函数' }))
        .append(functionSelect = $('<select>', { 'class': 'd-block' }));
    functionSelect.on('change', function () { refreshFun($(this).val()) });

    // 刷新函数下拉选择
    function refreshFuns(category) {
        if (typeof category === 'string') {
            category = $Ea.Expressive.functions.find(function (c) { return c.name === category; });
        }
        currentCategory = category;
        currentFun = null;
        functionSelect.empty();
        functionSelect.selectpicker('destroy');
        $.each(category.funs, function (i, fun) {
            if (!currentFun) currentFun = fun;
            Ea.Select.add(functionSelect, fun.token + ' ' + (fun.displayName??''), fun.token, { 'data-subtext': fun.result });
        });
        functionSelect.selectpicker({ liveSearch: true });
        refreshFun(currentFun);
    }

    // 按钮区
    let buttonsArea = $('<div class="text-center">').appendTo(pane);

    $('<button>', {
        type: 'button',
        'class': 'btn btn-primary me-2',
        text: '插入',
        click: function () {
            insertHandler(functionSelect.val() + '()', -1, false);
        }
    })
        .appendTo(buttonsArea);

    // 函数说明
    let functionDetailPanel;
    pane.append(functionDetailPanel = $('<div/>', {
        'class': 'form-text alert alert-light'

    }));
    function refreshFun(fun) {
        if (typeof fun === 'string') {
            fun = currentCategory.funs.find(function (c) { return c.token === fun; });
        }
        currentFun = fun;
        functionDetailPanel.empty();
        if (!fun) return;
        functionDetailPanel.html(fun.detail);
    }

    tabContent.append(pane);

    if (currentCategory) {
        refreshFuns(currentCategory);
    }
};
