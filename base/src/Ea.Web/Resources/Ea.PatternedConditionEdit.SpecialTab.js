/*
 * 特殊表达式新增标签面板
 */
Ea.PatternedConditionEdit.SpecialTab = function (ul, tabContent, isActived, specialStandards, insertHandler) {
    $('<li class="nav-item">')
        .append($('<a>', {
            'class': 'nav-link' + (isActived ? ' active' : ''),
            text: '特殊条件',
            href: '#specialtab',
            'data-bs-toggle': 'tab'
        }))
        .appendTo(ul);

    let pane = $('<div class="tab-pane' + (isActived ? ' active' : '') + '" id="specialtab">');
    let formPanel = $('<div class="mb-3">').appendTo(pane);

    // 选择
    let select;
    formPanel
        .append($('<label>', { 'class':'form-label', text: '选择' }))
        .append(select = $('<select>', {
            'data-live-search': true
        }));
    $.each(specialStandards, function (i, specialStandard) {
        Ea.Select.add(select, specialStandard.displayName, specialStandard.expression);
    });
    Ea.Select.add(select, "真 true", "true");
    Ea.Select.add(select, "假 false", "false");
    select.selectpicker();

    $('<button>', {
        type: 'button',
        'class': 'btn btn-primary',
        text: '加入',
        click: function () {
            insertHandler(select.val());
        }
    })
        .appendTo($('<div class="text-center">').appendTo(pane));

    tabContent.append(pane);
};
