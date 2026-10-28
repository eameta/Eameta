/*
 * 表单字段表达式新增标签面板
 * 表单、关联、字段
 */
Ea.ExpressionInsert.BentityTab = function (ul, tabContent, isActived, expressionResource, insertHandler) {
    $('<li class="nav-item">')
        .append($('<a>', {
            'class': 'nav-link' + (isActived ? ' active' : ''),
            text: '表单',
            href: '#bentity2tab',
            'data-bs-toggle': 'tab'
        }))
        .appendTo(ul);

    var pane = $('<div class="tab-pane' + (isActived ? ' active' : '') + '" id="bentity2tab">');

    var formPanel = $('<div class="mb-3">').appendTo(pane);

    // 数据源前缀（表单）选择
    var sourcePrefixSelect;
    $('<div class="mb-3">')
        .append($('<label>', { 'class': 'form-label', text: '表单' }))
        .append(sourcePrefixSelect = $('<select>', { 'class': 'form-select'}))
        .appendTo(formPanel);
    $.each(expressionResource.queriables, function (i, variableSource) {
        Ea.Select.add(sourcePrefixSelect, '$$' + variableSource.displayName + '(' + variableSource.entity + ')', Ea.stringify([variableSource.name, variableSource.entity]));
    });
    $.each(expressionResource.variables, function (i, variableSource) {
        Ea.Select.add(sourcePrefixSelect, '$' + variableSource.displayName + '(' + variableSource.entity + ')', Ea.stringify([variableSource.name, variableSource.entity]));
    });
    sourcePrefixSelect.on('change', function () {
        //debugger;
        var value = JSON.parse($(this).val());
        refresh(value[0], value[1]);
    });

    // 关系前缀（关联）选择
    var joinPrefixSelect;
    $('<div class="mb-3">')
        .append($('<label>', { 'class': 'form-label', text: '关联关系' }))
        .append(joinPrefixSelect = $('<select>', {
            'class': 'd-block',
            change: function () {
                var variableSource = JSON.parse(sourcePrefixSelect.val());
                refresh(variableSource[0], variableSource[1], joinPrefixSelect.val());
            }
        }))
        .appendTo(formPanel);

    function refreshJoins(joins) {
        //debugger;
        joinPrefixSelect.empty();
        joinPrefixSelect.selectpicker('destroy');

        Ea.Select.add(joinPrefixSelect, '', '');
        if (joins)
            $.each(joins, function (i, join) {
                Ea.Select.add(joinPrefixSelect, join.displayName, join.joinPrefix);
            });
        joinPrefixSelect.selectpicker({ liveSearch: true });
    }

    // 字段选择
    var bfieldSelect, bfieldMap;
    $('<div class="mb-3">')
        .append($('<label>', { 'class': 'form-label', text: '字段' }))
        .append(bfieldSelect = $('<select>', {
            'class': 'd-block',
            change: function () {
                refreshPatterns($(this).val());
            }
        }))
        .appendTo(formPanel);
    function refreshBfields(bfields) {
        //log.debug('refreshBfields');
        bfieldSelect.empty();
        // refresh方式有bug，所以直接销毁后重建
        bfieldSelect.selectpicker('destroy');
        bfieldMap = {};
        var defaultBfieldName = null;
        if (!bfields) return;

        $.each(bfields, function (i, bfield) {
            Ea.Select.add(bfieldSelect, bfield.displayName, bfield.name);
            bfieldMap[bfield.name] = bfield;
            if (!defaultBfieldName) defaultBfieldName = bfield.name;

        });
        bfieldSelect.selectpicker({ liveSearch: true });
        refreshPatterns(defaultBfieldName);
    }

    // 模式选择
    var patternSelect;
    $('<div class="mb-3">')
        .append($('<label>', { 'class': 'form-label', text: '模式' }))
        .append(patternSelect = $('<select class="form-select">'))
        .appendTo(formPanel);
    // 刷新模式
    function refreshPatterns(bfieldName) {
        //log.debug('refreshPatterns');
        patternSelect.empty();
        var patterns = bfieldMap[bfieldName].patterns;
        if (!patterns) return;
        $.each(patterns, function (i, pattern) {
            Ea.Select.add(patternSelect, pattern.displayName, pattern.template);
        });
    }

    var defaultInfo = expressionResource['default'];
    if (defaultInfo) {
        refreshJoins(defaultInfo.joins);
        refreshBfields(defaultInfo.bfields);
    }

    // 刷新选择项
    function refresh(sourcePrefix, entityName, joinPrefix) {
        var url = Ea.$.Expressive.expressionBentityInfoUrl;
        if (joinPrefix || joinPrefix === '') {
            url += '?' + $.param({ 'SourcePrefix': sourcePrefix, 'Entity': entityName, 'JoinPrefix': joinPrefix });
        } else {
            url += '?' + $.param({ 'SourcePrefix': sourcePrefix, 'Entity': entityName });
        }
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

    // 按钮区
    var buttonsArea = $('<div class="text-center">').appendTo(pane);

    // 插入按钮
    $('<button>', {
        type: 'button',
        'class': 'btn btn-primary me-2',
        text: '插入',
        click: function () {
            insertHandler(patternSelect.val(), 0, false);

        }
    })
        .appendTo(buttonsArea);

    tabContent.append(pane);
};
