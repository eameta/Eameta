/**
 * select控件工具类
 */
Ea.Select = {
    /**
    加入HTMLElement选项option
    参数组合一 select, option
    参数组合二 select, text, value
    参数组合三 select, text, value, group
    参数组合四 select, text, value, group, atts
    @method add
    @param select {HTMLElement} Select对象（或者对象标识）
    @param option {HTMLOption} Option对象（或者text/value或者text/value/group）
    */
    add: function () {
        let argCount = arguments.length;
        let select = arguments[0];
        if (argCount === 2) {
            $(select).append(arguments[1]);
        } else if (argCount === 3) {
            $(select).append(Ea.Select.createOption(arguments[1], arguments[2]));
        } else if (argCount === 4) {
            let groupOrAttrs = arguments[3];
            if (typeof groupOrAttrs === 'string') {
                // group
                let optGroup = Ea.Select.ensureLastOptgroup(select, groupOrAttrs);
                optGroup.append(Ea.Select.createOption(arguments[1], arguments[2]));
            } else {
                // attrs
                $(select).append(Ea.Select.createOption(arguments[1], arguments[2], groupOrAttrs));
            }
        } else if (argCount == 5) {
            let group = arguments[3];
            if (group) {
                var optGroup = Ea.Select.ensureLastOptgroup(select, arguments[3]);
                optGroup.append(Ea.Select.createOption(arguments[1], arguments[2], arguments[4]));
            } else {
                $(select).append(Ea.Select.createOption(arguments[1], arguments[2], arguments[4]));
            }
        }
    },

    /**
    创建HTMLElement选项option
    @method createOption
    @param text {string} 显示文本
    @param value {string} 值
    @param attrs {object} 补充属性
    */
    createOption: function (text, value, attrs) {
        var option = new Option();
        option.value = value;
        option.innerHTML = text;
        if (attrs) {
            $(option).attr(attrs);
        }
        return option;
    },

    /**
     * 确保optgroup已生成，并返回该optgroup
     * @param {any} select
     * @param {any} group
     */
    ensureLastOptgroup: function (select, group) {
        var el = select.children().last();
        if (el.length > 0 && el.is('optgroup') && el.attr('label') === group) {
            return el;
        } else {
            return $('<optgroup/>', { label: group }).appendTo(select);
        }
    },

    /**
     * 批量加入HTMLElement选项Option，IdToken或IntIdToken类型
     * @param {any} items
     */
    addIdTokens: function (select, items) {
        let fn = Ea.Select.add;
        $.each(items, function (i, item) {
            if (item.TokenHtml) {
                fn(select, item.Token, item.Id || item.IntId, { 'data-content': item.TokenHtml });
            } else {
                fn(select, item.Token, item.Id || item.IntId);
            }
        });
    },

    /**
     * 获取指定值的选项，没有则返回null
     * @param {any} select
     * @param {any} value
     */
    getOption: function (select, value) {
        let result = null;
        $.each(select.get(0).options, function () {
            if (this.value === value) {
                result = this;
            }
        });
        return result;
    },

    /**
     * 获取所有已选中项
     * @param {any} select
     */
    getSelected: function (select) {
        let selectedOptions = [];
        $.each(select.get(0).options, function (i, option) {
            if (option.selected) selectedOptions.push(option);
        });
        return selectedOptions;
    },

    /**
     * 获取所有项值数组
     * @param {any} select
     */
    getValues: function (select) {
        let values = [];
        $.each(select.get(0).options, function () {
            values.push(this.value||'');
        });
        return values;
    },

    /**
     * 上下移动选项
     * @param {any} select
     * @param {any} upOrDown
     */
    move: function (select, upOrDown) {
        let option_ordinals = [],
            offset = upOrDown ? -1.5 : 1.5;
        let selectOptions = select.get(0).options,
            max = selectOptions.length + 1;
        let isBreak = false;
        // 连续的选中项为同一组，序号相同
        let isContinuous = false,
            ordinal = 0;
        $.each(select.get(0).options, function (i, option) {
            if (option.selected) {
                if (!isContinuous) {
                    ordinal++;
                    isContinuous = true;
                }
                let newOrdinal = ordinal + offset;
                if (newOrdinal > 0 && newOrdinal < max) {
                    option_ordinals.push([option, newOrdinal]);
                } else {
                    // 超过范围，停止移动
                    isBreak = true;
                    return false;
                }
            } else {
                ordinal++;
                option_ordinals.push([option, ordinal]);
                isContinuous = false;
            }
        });
        // 停止移动
        if (isBreak) return;

        // 重新排序
        option_ordinals.sort(function (item1, item2) { return item1[1] - item2[1]; });
        select.empty();
        $.each(option_ordinals, function (i, option_ordinal) {
            select.append(option_ordinal[0]);
        });
    },

    /**
     * 移动选择框一中的已选项到选择框二
     * @param {any} select1
     * @param {any} select2
     */
    transfer: function (select1, select2) {
        var selectedOptions = Ea.Select.getSelected(select1);
        if (selectedOptions.length === 0) {
            // 请选中至少一项
            Ea.toast('请选中至少一项！');
        }
        $.each(selectedOptions, function () {
            select2.append(this);
            this.selected = false;
        });
    }
};