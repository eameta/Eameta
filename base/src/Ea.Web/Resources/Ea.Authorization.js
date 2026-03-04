
Ea.Authorization = { };

/**
负责处理页面交互的权限管理器
@class Ea.Authorization.Manager
@constructor
@param element {HTMLElement} 触发事件的CheckBox控件
*/
(function ($) {

    $.fn.EaAuthorize = function (options) {

        var settings = $.extend({
            //
        }, options);

        var tabControl = this,
            moduleGroupIds = tabControl.attr('ea-authorize-module-groups').split(','),
            moduleGroupCount = moduleGroupIds.length,
            navItems = tabControl.find('.nav-item'),
            tabPanes = tabControl.find('.tab-pane'),
            moduleGroupMap = {};

        /**
         * 切换模块组的活动
         * @param {any} group 模块组标识或者带有模块组标识的组件
         * @param {boolean} hasValue 是否有值
         */
        this.toggle = function (group, hasValue) {
            if ($.type(group) !== 'string') group = $(group).attr('ea-authorize-module-group');

            navItem = moduleGroupMap[group];
            if (hasValue) {
                $(navItem).children('.nav-link').addClass('text-primary').removeClass('text-muted');
            } else {
                $(navItem).children('.nav-link').removeClass('text-primary').addClass('text-muted');
            }
        };

        for (var i = 0; i < moduleGroupCount; i++) {
            var moduleGroupId = moduleGroupIds[i];
            moduleGroupMap[moduleGroupId] = new ModuleGroup(moduleGroupId, navItems[i], tabPanes[i]);
        }

        return this.each(function () {
            return tabControl;
        });
    };

    /**
     * 模块组对象
     * @param {any} moduleGroupId
     * @param {any} navItem
     * @param {any} tabPane
     */
    function ModuleGroup(moduleGroupId, navItem, tabPane) {
        var group = this,
            modules = [];

        $(navItem).attr('ea-authorize-module-group', moduleGroupId);
        $(tabPane).attr('ea-authorize-module-group', moduleGroupId);

        $(tabPane).find('.ea-authorize-module').each(function () { modules.push(new Module(group, this)); });

        /**
         * 是否有任何模块有值
         */
        function isAnyHasValue() {
            var result = false;
            $.each(modules, function () {
                if (this.hasValue()) {
                    result = true;
                    return false;
                }
            });
            return result;
        }

        /**
         * 切换是否有值
         * @param {any} hasValue
         */
        this.toggle = function (hasValue) {
            if (hasValue === undefined) hasValue = isAnyHasValue();
            if (hasValue) {
                $(navItem).children('.nav-link').addClass('text-success').addClass('fw-bold').removeClass('text-muted');
            } else {
                $(navItem).children('.nav-link').removeClass('text-success').removeClass('fw-bold').addClass('text-muted');
            }
        }
    }

    /**
     * 模块对象
     * @param {any} card
     */
    function Module(group, card) {
        var module = this,
            card = $(card),
            cardBody = card.children('.card-body'),
            currentCheckStatus = card.attr('ea-authorize-module-check-status'),
            purviewPoints = {},
            purviewPointChildren = {},
            operations = [],
            bentities = null;

        cardBody.find('.ea-authorize-purviewpoint').each(function () {
            let pp = new PurviewPoint(module, this);
            purviewPoints[pp.id] = pp;

            let children = purviewPointChildren[pp.parentId];
            if (!children) {
                children = [];
                purviewPointChildren[pp.parentId] = children;
            }
            children.push(pp.id);
        });
        cardBody.find('.ea-authorize-operation').each(function () { operations.push(new Operation(module, this)); });

        var allToggle = new ModuleToggle(module, card.find(".card-header .ea-authorize-toggle-all"));

        if (cardBody.children('.ea-authorize-bentity-purviews').length === 1) {
            bentities = new Bentities(module, cardBody.children('.ea-authorize-bentity-purviews'));
        }

        /**
         * 模块是否有值（供模块组判断有值时调用）
         */
        this.hasValue = function () { return currentCheckStatus !== 'none'; }

        /**
         * 计算本模块的选择状态
         */
        function calcCheckStatus() {
            var counter = {
                'all': 0,
                'moduleOnly': 0,
                'partial': 0,
                'none': 0
            };

            $.each(purviewPoints, function (k, v) {
                var checkStatus = v.calcCheckStatus();
                counter[checkStatus] += 1;
            });

            $.each(operations, function () {
                var checkStatus = this.calcCheckStatus();
                counter[checkStatus] += 1;
            });

            if (bentities) {
                counter[bentities.calcCheckStatus()] += 1;
            }

            return counter.partial > 0 ? 'partial' : (counter.none === 0 ? 'all' : (counter.all === 0 ? 'none' : 'partial'));
        }

        /**
         * 切换是否有值
         * @param {any} checkStatus
         */
        this.toggle = function (checkStatus) {
            if (checkStatus === undefined) checkStatus = calcCheckStatus();
            if (checkStatus === currentCheckStatus) {
                return;
            }

            currentCheckStatus = checkStatus;
            if (checkStatus !== 'none') {
                // 任意选中（全选或部分选中）
                card.addClass('border-success').children('.card-header').addClass('bg-success-subtle text-success');
                group.toggle(true);
            } else {
                // 无选中
                card.removeClass('border-success').children('.card-header').removeClass('bg-success-subtle text-success');
                group.toggle();
            }
            allToggle.setStatus(checkStatus);
        }

        /**
         * 设置全选或无选中
         * @param {boolean} checked
         */
        this.setAllCheck = function(checked) {
            $.each(purviewPoints, function () { this.setChecked(checked); });
            $.each(operations, function () { this.setChecked(checked); });
            if (bentities) bentities.setChecked(checked);
        }

        /**
         * 向上选中
         * @param {any} id
         */
        this.upChecked = function (id) {
            let pp = purviewPoints[id];
            if (pp) {
                pp.setChecked(true);
            }
        }

        /**
         * 向下取消
         * @param {any} id
         */
        this.downUnchecked = function (id) {
            let children = purviewPointChildren[id];
            if (!children) return;
            $.each(children, function () { 
                let pp = purviewPoints[this];
                if (pp) pp.setChecked(false);
            })
        }
    }

    /**
     * 模块切换器（按模块粒度切换权限选中与否）
     * @param {any} module
     * @param {any} toolbar
     */
    function ModuleToggle(module, toolbar) {
        var labels = $(toolbar).children('label'),
            radios = $(toolbar).children('input[type=radio]'),
            noneLabel = labels[0],
            noneRadio = radios[0],
            moduleOnlyLabel = labels[1],
            moduleOnlyRadio = radios[1],
            allLabel = labels[2],
            allRadio = radios[2];

        /**
         * 设置状态
         * @param {any} status
         */
        this.setStatus = function(status) {
            $(noneLabel).removeClass('active');
            noneRadio.checked = false;

            $(moduleOnlyLabel).removeClass('active');
            moduleOnlyRadio.checked = false;

            $(allLabel).removeClass('active');
            allRadio.checked = false;

            if (status === 'none') {
                $(noneLabel).addClass('active');
                noneRadio.checked = true;
            } else if (status === 'moduleOnly') {
                $(moduleOnlyLabel).addClass('active');
                moduleOnlyRadio.checked = true;
            } else if (status === 'all') {
                $(allLabel).addClass('active');
                allRadio.checked = true;
            }
        }

        radios.click(function () {
            var value = $(this).val(),
                checked = (value === 'all');
            module.setAllCheck(checked);
            module.toggle(value);
        });
    }

    /**
     * 权限点
     * @param {Module} module
     * @param {any} checkLabel
     */
    function PurviewPoint(module, checkLabel) {
        let purviewPoint = this,
            checkbox = $(checkLabel).children(':checkbox').get(0),
            radio = $(checkLabel).children(':radio').get(0);
        let id = $(checkLabel).attr('ea-id'),
            parentId = $(checkLabel).attr('ea-parent-id');

        if (checkbox) {
            $(checkbox).click(function () {
                purviewPoint.setChecked(checkbox.checked);
                module.toggle();
            });
        } else {
            $(radio).click(function () {
                purviewPoint.setChecked(radio.checked);
                module.toggle();
            });
        }

        this.id = id;
        this.parentId = parentId;

        /**
         * 切换选中
         * @param {any} checked
         */
        this.toggle = function () {
            module.toggle();
        }

        /**
         * 计算选中状态
         */
        this.calcCheckStatus = function () {
            if (checkbox) return checkbox.checked ? 'all' : 'none';
            else return radio.checked ? 'all' : 'none';
        }

        /**
         * 设置是否选中
         * @param {any} checked
         */
        this.setChecked = function (checked) {
            if (checkbox) checkbox.checked = checked;
            if (radio) radio.checked = checked;
            if (checked) {
                // 向上选中
                module.upChecked(parentId);
            } else {
                // 向下取消
                module.downUnchecked(id);
            }
        }
    }

    /**
     * 操作
     * @param {Module} module
     * @param {any} checkLabel
     */
    function Operation(module, checkLabel) {
        var operation = this,
            checkbox = $(checkLabel).children(':checkbox').get(0);

        $(checkbox).click(function () {
            operation.setChecked(checkbox.checked);
            module.toggle();
        });

        /**
         * 计算选中状态
         */
        this.calcCheckStatus = function () {
            return checkbox.checked ? 'all' : 'none';
        }

        /**
         * 设置是否选中
         * @param {any} checked
         */
        this.setChecked = function (checked) {
            checkbox.checked = checked;
        }
    }

    /**
     * 表范围集权限（仅考虑checkbox即可）
     * @param {Module} module
     * @param {any} checkLabel
     */
    function Bentities(module, container) {
        var checkboxes = $(container).find(':checkbox');

        $(checkboxes).click(function () {
            module.toggle();
        });

        /**
         * 计算选中状态
         */
        this.calcCheckStatus = function () {
            var checkedCount = 0;
            checkboxes.each(function () {
                if (this.checked) {
                    checkedCount++;
                } else {
                    if (checkedCount > 0) {
                        return false;
                    }
                }
            });
            return checkedCount === 0 ? 'none' : (checkedCount < checkboxes.length ? 'partial': 'all');
        }

        /**
         * 设置是否选中
         * @param {any} checked
         */
        this.setChecked = function (checked) {
            checkboxes.each(function () { this.checked = checked; });
        }
    }

})(jQuery);
