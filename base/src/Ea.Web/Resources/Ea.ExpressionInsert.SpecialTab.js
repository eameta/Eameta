/*
 * 参数及函数表达式新增标签面板
 */
Ea.ExpressionInsert.SpecialTab = function (ul, tabContent, isActived, specialStandards, insertHandler) {
    $('<li class="nav-item">')
        .append($('<a>', {
            'class': 'nav-link' + (isActived ? ' active' : ''),
            text: '参数',
            href: '#special2tab',
            'data-bs-toggle': 'tab'
        }))
        .appendTo(ul);

    let pane = $('<div class="tab-pane' + (isActived ? ' active' : '') + '" id="special2tab">');
    let formPanel = $('<div class="mb-3">').appendTo(pane);

    // 选择
    let select;
    formPanel
        .append($('<label>', { 'class':'form-label', text: '选择' }))
        .append(select = $('<select>', { 'class': 'd-block' }));
    $.each(specialStandards, function (i, specialStandard) {
        Ea.Select.add(select, specialStandard.displayName, specialStandard.expression, specialStandard.group, { 'data-subtext': specialStandard.expression });
    });
    select.selectpicker({liveSearch:true});

    // 按钮区
    let buttonsArea = $('<div class="text-center">').appendTo(pane);

    $('<button>', {
        type: 'button',
        'class': 'btn btn-primary me-2',
        text: '插入',
        click: function () {
            insertHandler(select.val(), 0, false);
        }
    })
        .appendTo(buttonsArea);

    tabContent.append(pane);
};
