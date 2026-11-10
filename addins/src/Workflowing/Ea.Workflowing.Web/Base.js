/**
 * 
 */
Ea.Workflowing = {
    //
};

/**
 * 多选流程节点参与人（审批人、办理人、抄送人等）
 * @param {any} options
 */
Ea.Workflowing.MultipleSelectParticipants = function (options) {

    let users = options.spec.Users;
    let currentUser;
    // 上次查询地址
    let previousQueryUrl = null;

    let unselectedSelect = options.unselectedSelect,
        selectedSelect = options.selectedSelect;

    // 保存选中项到Input
    function save() {
        options.selectedInput.val(Ea.Select.getValues(selectedSelect));
    }

    // 选中
    options.transferBtn.click(function () {
        Ea.Select.transfer(unselectedSelect, selectedSelect);
        save();
    });
    // 双击选中
    unselectedSelect.dblclick(function () {
        Ea.Select.transfer(unselectedSelect, selectedSelect);
        save();
    });
    // 反选中
    options.untransferBtn.click(function () {
        Ea.Select.transfer(selectedSelect, unselectedSelect);
        save();
    });
    // 双击反选中
    selectedSelect.dblclick(function () {
        Ea.Select.transfer(selectedSelect, unselectedSelect);
        save();
    });
    // 上移
    options.upBtn.click(function () {
        Ea.Select.move(selectedSelect, true);
        save();
    });
    // 下移
    options.downBtn.click(function () {
        Ea.Select.move(selectedSelect, false);
        save();
    });

    // 用户成员数大于1时，提供切换
    if (users.length > 1) {
        $.each(users, function (i) {
            let formCheck = $('<div class="form-check form-check-inline"/>');
            $('<input class="form-check-input" type="radio" id="user' + i + '" value="' + i + '" />')
                .on('click', function () {
                    swithUser(i);
                })
                .appendTo(formCheck);
            $('<label class="form-check-label" for="user' + i + '"/>')
                .text(this.DisplayName)
                .appendTo(formCheck);
            formCheck.appendTo(options.unselectedQueryPanel);
        });
    }

    // 补充查询条件
    let queryBfieldPanel = $('<div/>')
        .appendTo(options.unselectedQueryPanel);
    let queryBfieldEdit = null;
    // 刷新补充查看条件控件
    function queryBfieldEditRefresh() {
        queryBfieldPanel.empty();
        if (currentUser.QueryBfield) {
            queryBfieldEdit = $('<select class="w-100 mb-2"/>')
                .change(function () { doQuery(); })
                .appendTo(queryBfieldPanel);
            Ea.Select.add(queryBfieldEdit, '', '')
            Ea.Select.addIdTokens(queryBfieldEdit, currentUser.QueryBfield.Items);
            queryBfieldEdit.selectpicker({ liveSearch: true, noneSelectedText: currentUser.QueryBfield.DisplayName});
        } else {
            queryBfieldEdit = null;
        }
    }

    // 关键词查询
    let keywordInput = $('<input class="form-control mb-2" type="text" placeholder="关键词筛选"/>')
        .on('input', function () {
            doQuery();
        })
        .appendTo(options.unselectedQueryPanel);

    // 切换用户成员类型
    function swithUser(index) {
        currentUser = users[index];
        // 呈现查询控件
        queryBfieldEditRefresh();
        doQuery();
    }

    // 执行查询
    function doQuery() {
        let params = {};
        params.entity = currentUser.EntityName;
        params.k = keywordInput.val();
        if (queryBfieldEdit) {
            params.f = queryBfieldEdit.val();
        }
        let url = options.getUrl + "?" + $.param(params);
        if (url === previousQueryUrl) {
            // 条件无变化，无需查询
            return;
        }

        //Ea.Select.add(unselectedSelect, '-- 数据刷新中 --', '');
        Ea.api({
            url: url,
            type: 'get',
            apiSuccess: function (data) {
                unselectedSelect.empty();
                let selectedMap = {};
                $.each(selectedSelect.get(0).options, function () { selectedMap[this.value] = true; });
                $.each(data.Items, function () {
                    let dataKey = currentUser.Sn + '.' + this.Id;
                    // 排除已选中项
                    if (selectedMap[dataKey]) return;
                    Ea.Select.add(unselectedSelect, this.Token, dataKey);
                })
            }
        })
    }

    // 默认选中第一个成员
    $(function () { swithUser(0); })
};