
/**
动态表格字典字段列基类
@namespace Ea
@class Ea.Data.DynamicTableIntCiteBfieldColumn
@constructor
@param options {Object} 列参数
*/
Ea.Data.DynamicTableIntCiteBfieldColumn = $.cls(Ea.Data.DynamicTableBfieldColumn, {

    /**
    初始化
    @method initialize
    */
    initialize: function () {
    },

    /**
     * 
     * @param {any} td
     * @param {any} dataId
     * @param {any} data
     */
    renderBodyContent: function (td, dataId, data) {
        var options = this.options,
            table = this.table,
            hostField = this.fields[0],
            hostBfield = options.hostBfield,
            hostDataId = data.id,
            hostEntitySn = data.entitySn,
            targetEntitySn = options.targetEntitySn,
            initials = options.initials,
            island = this.table.island,
            getSourcesUrl = options.getSources,
            sourceDependentFields = options.sourceDependentFields;

        var select = $('<select/>', { 'class': 'form-select' })
            .appendTo(td);

        $.each(initials, function (i, option) {
            $('<option/>', {
                value: option.value,
                text: option.text
            }).appendTo(select);
            island.dataTokenPool.set(targetEntitySn + '.' + option.value, option.text);
        });
        valSelect(data.get(hostField));

        // 设置select的值
        function valSelect(value) {
            if (select.find("option[value='" + value + "']").length === 0) {
                Ea.Select.add(select, island.dataTokenPool.get(targetEntitySn, value), value);
            }
            select.val(value);
        }

        // 不可编辑时，不需要处理下拉项
        if (getSourcesUrl) {
            getSourcesUrl = getSourcesUrl + '&citor=' + hostEntitySn + '.' + hostDataId;

            if (initials.length === 0) {
                $(refreshOptions);
            }
        }

        // 刷新下拉选项
        function refreshOptions() {
            Ea.api({
                url: getSourcesUrl,
                apiSuccess: function (sources) {
                    select.empty();
                    //select.selectpicker('destroy');
                    $.each(sources.Items, function () {
                        Ea.Select.add(select, this.Token, this.IntId);
                    });
                    valSelect(data.get(hostField));
                    //select.selectpicker();
                }
            });
        }

        // 
        function listenCallback(data) {
            valSelect(data.get(hostField));
        }

        // 初始编辑状态
        this.setEditable(data.id, options.dynamicEditable ? data.getEditable(this.bfield) : options.writable);

        if (hostDataId) {
            island.observe(select, hostEntitySn, hostDataId, hostField);
            island.listen(hostEntitySn, hostDataId, hostField, listenCallback);
            // 侦听交互计算依赖字段，重新加载数据
            if (sourceDependentFields) {
                island.listen(hostEntitySn, hostDataId, sourceDependentFields, refreshOptions);
            }
        }
    },

    /**
    获取指定格子的当前值
    */
    getValues: function (dataId) {
        var results = {};
        results[this.fields[0] + ''] = this.find(dataId, 'select').val();
        return results;
    },

    /**
    设置格子的当前值
    */
    setValues: function (dataId, data) {
        this.find(dataId, 'select').val(data.get(this.fields[0]));
    },

    /**
     * 
     * @param {any} dataId
     * @param {any} editable
     */
    setEditable: function (dataId, editable) {
        var select = this.find(dataId, 'select');
        if (editable) {
            // 可编辑
            select.prop("disabled", false);
        } else {
            // 不可编辑
            select.prop("disabled", true);
        }
    },

    /**
    激活指定行的单元格
    @method active
    @param dataId {String} 数据Id
    */
    active: function (dataId) {
        this.find(dataId, 'select').select();
    },

    /**
    指定单元格是否可激活（下拉框存在且非禁用）
    @method isActivable
    @param dataId {String} 数据Id
    @return {Boolean} 是否可激活
    */
    isActivable: function (dataId) {
        var select = this.find(dataId, 'select');
        return select.length > 0 && !select.prop('disabled');
    },

    /**
    处理回车键
    @method processEnterKey
    @param event {jQuery.Event} 事件对象
    @param dataId {String} 数据Id
    @return {Boolean} 是否已进行处理
    */
    processEnterKey: function (event, dataId) {
        if (this.find(dataId, 'select').val() !== Ea.Data.COMB_EMPTY) return false;
        event.preventDefault();
        return true;
    }
});
