/*
 * 表单条件新增标签面板
 * 表单、关联、字段
 */
Ea.PatternedConditionEdit.BentityTab = function (ul, tabContent, isActived, expressionResource, insertHandler) {
    $('<li class="nav-item">')
        .append($('<a>', {
            'class': 'nav-link' + (isActived ? ' active' : ''),
            text: '表单条件',
            href: '#bentitytab',
            'data-bs-toggle': 'tab'
        }))
        .appendTo(ul);

    var pane = $('<div class="tab-pane' + (isActived ? ' active' : '') + '" id="bentitytab">');

    var formPanel = $('<div class="mb-3">').appendTo(pane);

    // 数据源前缀（表单）选择
    var sourcePrefixSelect;
    $('<div class="mb-3">')
        .append($('<label>', { 'class': 'form-label', text: '表单' }))
        .append(sourcePrefixSelect = $('<select>', {
            'class': 'form-select',
            change: function () {
                var value = $.parseJSON($(this).val());
                refresh(value[0], value[1]);
            }
        }))
        .appendTo(formPanel);
    $.each(expressionResource.queriables, function (i, variableSource) {
        Ea.Select.add(sourcePrefixSelect, '$$' + variableSource.displayName + '(' + variableSource.entity + ')', Ea.stringify([variableSource.name, variableSource.entity]));
    });
    $.each(expressionResource.variables, function (i, variableSource) {
        Ea.Select.add(sourcePrefixSelect, '$' + variableSource.displayName + '(' + variableSource.entity + ')', Ea.stringify([variableSource.name, variableSource.entity]));
    });

    // 关系前缀（关联）选择
    var joinPrefixSelect;
    $('<div class="mb-3">')
        .append($('<label>', { 'class': 'form-label', text: '关联关系' }))
        .append(joinPrefixSelect = $('<select>', {
            'class': 'form-select',
            change: function () {
                var variableSource = $.parseJSON(sourcePrefixSelect.val());
                refresh(variableSource[0], variableSource[1], joinPrefixSelect.val());
            }
        }))
        .appendTo(formPanel);
    function refreshJoins(joins) {
        //log.debug('refreshJoins');
        joinPrefixSelect.empty();
        Ea.Select.add(joinPrefixSelect, '', '');
        if (joins)
            $.each(joins, function (i, join) {
                Ea.Select.add(joinPrefixSelect, join.displayName, join.joinPrefix);
            });
    }

    // 字段选择
    var bfieldSelect, bfieldMap;
    $('<div class="mb-3">')
        .append($('<label>', { 'class': 'form-label', text: '字段' }))
        .append(bfieldSelect = $('<select>', {
            'class': 'form-select',
            change: function () {
                refreshPatterns($(this).val());
            }
        }))
        .appendTo(formPanel);
    function refreshBfields(bfields) {
        //log.debug('refreshBfields');
        bfieldSelect.empty();
        bfieldMap = {};
        var defaultBfieldName = null;
        if (!bfields) return;

        $.each(bfields, function (i, bfield) {
            Ea.Select.add(bfieldSelect, bfield.displayName, bfield.name);
            bfieldMap[bfield.name] = bfield;
            if (!defaultBfieldName) defaultBfieldName = bfield.name;

        });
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
        var url = Ea.$.Expressive.logicalBentityInfoUrl;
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
    $('<button>', {
        type: 'button',
        'class': 'btn btn-primary',
        text: '加入',
        click: function () {
            insertHandler(patternSelect.val());
        }
    })
        .appendTo($('<div class="text-center">').appendTo(pane));

    tabContent.append(pane);
};
