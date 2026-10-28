// hiprint 设计期配置：「字段名」属性面板项的三种表现。
//
// 背景：字段名（元素实例的 options.field，值即平台字段名 Bfield.Name）是模板与平台表字段之间的
// 唯一约定——打印数据按它取值、平台按它校验字段是否存在。hiprint 内置的“字段名”项是自由输入框
// （或字段下拉），本身没有只读能力，只能按项名覆盖注册（hiprint.bundle.js 内 registerItem
// 是按 name 覆盖的内置项注册表）。
//
// 三种情形：
//   1) 字段元素（tid = eaField.<字段名>）与明细元素（tid = eaField.detail.<从表名>）：
//      字段名由 tid 决定，**只读**展示 —— 允许改会破坏 tid ↔ 字段的映射；
//   2) 可绑字段的基础元素（图片/文本/长文/表格，判定见 ea-print-hiprint-fields.js 的
//      isFieldBindableBaseTid）：给一个**可选字段的下拉**（候选 = 该模板的可读字段 + 「（未绑定）」）。
//      这类元素本来就要靠 options.field 取数据（hiprint 的 getField() = options.field ||
//      printElementType.field），此前一律隐藏会让它们无法绑字段（例如图片元素绑不到照片字段）；
//   3) 其余基础元素（横线/竖线/矩形）：与字段无关，把该项**隐藏**。
//
// 取值来源：hiprint 选中元素构建属性面板时会调
//   createTarget(printElement, options, printElementType)
//   setValue(options['field'], options, printElementType)
//
// 注意：字段元素类型**故意不带 field**——hiprint 的 filterOptionItems 在元素类型带 field 时会把
// “字段名”项整项过滤掉，导致面板上看不到这个字段（见 ea-print-hiprint-fields.js 的说明）。
//
// 加载时机：必须在 hiprint 单例**首次实例化**之前设置 window.HIPRINT_CONFIG.optionItems，
// 因此本脚本要放在 hiprint.bundle.js 之前（见 design.html）。
(function (global) {
    'use strict';

    var READONLY_TIP = '字段名由模板所属表的字段决定，不可修改';
    var UNBOUND_TEXT = '（未绑定）';

    // 元素实例对应的元素类型 tid
    function elementTid(printElement, printElementType) {
        var elementType = (printElement && printElement.printElementType) || printElementType;
        return (elementType && elementType.tid) || (printElement && printElement.tid) || '';
    }

    // 取该元素绑定的字段名：元素类型上的 field → 元素类型 tid 反查 → 元素自身的 options.field
    function resolveField(printElement, printElementType) {
        if (printElementType && printElementType.field) {
            return printElementType.field;
        }

        if (!printElement) {
            return '';
        }

        var tid = elementTid(printElement, printElementType);

        // 基础元素（图片/文本/线…，tid 形如 eaField.baseXxx）不按 tid 反查字段名：
        // 否则它们的 tid 尾部（baseImage 之类）会被当成假字段名写进 options.field，
        // 导致静态文本/图片在打印时改为按数据取值、取不到就变空
        // （见 ea-print-hiprint-fields.js 的 resolveFieldByTid）。
        // 可绑字段的基础元素由下面的下拉自己选字段（值取自元素实例的 options.field）。
        if (global.EaPrintElementTypes && global.EaPrintElementTypes.isBaseElementTid(tid)) {
            return '';
        }

        if (tid && global.EaPrintElementTypes) {
            var field = global.EaPrintElementTypes.resolveFieldByTid(tid);
            if (field) {
                return field;
            }
        }

        return (printElement.options && printElement.options.field) || '';
    }

    var fieldOptionItem = {
        name: 'field',

        createTarget: function (printElement, options, printElementType) {
            this.printElement = printElement;
            this.value = '';

            // 可绑字段的基础元素（图片/文本/长文/表格）：下拉选择，写回 options.field
            this.editable = !!(global.EaPrintElementTypes
                && global.EaPrintElementTypes.isFieldBindableBaseTid(elementTid(printElement, printElementType)));

            if (this.editable) {
                this.target = global.jQuery(
                    '<div class="hiprint-option-item hiprint-option-item-row">' +
                    '<div class="hiprint-option-item-label">字段名</div>' +
                    '<div class="hiprint-option-item-field">' +
                    '<select class="auto-submit"></select>' +
                    '</div>' +
                    '</div>');

                var select = this.target.find('select');
                select.append(global.jQuery('<option></option>').attr('value', '').text(UNBOUND_TEXT));
                (global.EaPrintElementTypes.getFieldItems() || []).forEach(function (item) {
                    select.append(global.jQuery('<option></option>')
                        .attr('value', item.field)
                        .text(item.title || item.field));
                });

                // 选完立即写回 options.field：hiprint 只在项“提交”时（点确定/回车等）才把 getValue()
                // 的返回值写回，只选下拉、直接去点工具栏保存会丢字段。submitOption() 幂等，重复触发无副作用。
                select.on('change', function () {
                    if (printElement && typeof printElement.submitOption === 'function') {
                        printElement.submitOption();
                    }
                });
                return this.target;
            }

            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="hiprint-option-item-label">字段名</div>' +
                '<div class="hiprint-option-item-field">' +
                '<input type="text" class="auto-submit" readonly="readonly" disabled="disabled" title="' + READONLY_TIP + '" />' +
                '</div>' +
                '</div>');
            return this.target;
        },

        // 面板回写时返回字段名（hiprint 的 submitOption 会把 getValue() 的返回值写回 options[name]）：
        // 可绑字段的元素返回下拉当前值（选「（未绑定）」→ undefined，即取消绑定）；
        // 其余元素返回只读的字段名（幂等：既不能被改，也不能被清空；若元素实例的 options.field 还为空，
        // 按 tid 反查的字段名会在这里补齐）。
        getValue: function () {
            if (this.editable) {
                return this.target.find('select').val() || undefined;
            }
            return this.value || undefined;
        },

        // 初值优先取元素实例的 options.field，其次元素类型上的 field，最后按元素类型 tid 反查
        // —— 与 hiprint 自身的取值口径一致（options.field || printElementType.field）
        setValue: function (value, options, printElementType) {
            if (!this.value) {
                this.value = value || resolveField(this.printElement, printElementType);
            }

            if (this.editable) {
                // 可绑字段：把当前绑定选中（没有绑定时停在「（未绑定）」）
                this.target.find('select').val(this.value || '');
                return;
            }

            // 与字段无关的元素（线/矩形等）：不显示「字段名」项
            if (!this.value) {
                this.target.hide();
                return;
            }

            this.target.show();
            this.target.find('input').val(this.value);
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // 内置项 fixed 的名字叫“位置固定”，但它实际是**每页重复打印**：打印分页时这类元素不随内容流动
    // （见 hiprint.bundle.js 的 isFixed() 与 isHeaderOrFooter() 分支），沿用原名极易被理解成
    // “在设计器里锁住元素位置”。下面的实现与内置项逐行等价（值仍是 ''/false/true，只有 'true'
    // 才返回 true），只改标签文案 —— 打印行为零变化，只是不再误导。
    var perPageRepeatItem = {
        name: 'fixed',

        createTarget: function () {
            this.target = global.jQuery(
                '<div class="hiprint-option-item">' +
                '<div class="hiprint-option-item-label">每页重复打印</div>' +
                '<div class="hiprint-option-item-field">' +
                '<select class="auto-submit">' +
                '<option value="">默认</option>' +
                '<option value="false">否</option>' +
                '<option value="true">是</option>' +
                '</select>' +
                '</div>' +
                '</div>');
            return this.target;
        },

        getValue: function () {
            if ('true' === this.target.find('select').val()) {
                return true;
            }
        },

        setValue: function (value) {
            this.target.find('select').val(value === null || value === undefined ? '' : value.toString());
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // 项名与 ea-print-hiprint-fields.js 同源（该脚本在本脚本之前加载）
    var POSITION_FIXED_ITEM = global.EaPrintElementTypes
        ? global.EaPrintElementTypes.POSITION_FIXED_ITEM
        : 'eaPositionFixed';

    // 「位置固定」= 只锁定**设计器里的拖动**，与打印分页无关：选「是」后该元素拖不动，
    // 但仍可点击选中、改属性、改尺寸（拖动与缩放是两套组件：hidraggable / hireizeable）。
    // 状态存元素自身的 options.eaPositionFixed（布尔，随模板落库 —— 元素的 options 只过滤掉
    // 非 number/string/boolean 的键，所以自定义布尔键能正常保存与还原）。
    var positionFixedItem = {
        name: POSITION_FIXED_ITEM,

        createTarget: function (printElement, options, printElementType) {
            this.printElement = printElement;

            this.target = global.jQuery(
                '<div class="hiprint-option-item">' +
                '<div class="hiprint-option-item-label">位置固定</div>' +
                '<div class="hiprint-option-item-field">' +
                '<select class="auto-submit">' +
                '<option value="">默认</option>' +
                '<option value="false">否</option>' +
                '<option value="true">是</option>' +
                '</select>' +
                '</div>' +
                '</div>');

            // 选完立即生效并写回（hiprint 只在“提交”时才把 getValue() 写回 options）
            var item = this;
            this.target.find('select').on('change', function () {
                item.apply();
                if (printElement && typeof printElement.submitOption === 'function') {
                    printElement.submitOption();
                }
            });

            return this.target;
        },

        // 布尔值（未选/否 → undefined：hiprint 会把它从 options 里清掉，与内置 fixed 项同口径）
        getValue: function () {
            return 'true' === this.target.find('select').val() ? true : undefined;
        },

        setValue: function (value, options, printElementType) {
            var text = value === null || value === undefined ? '' : value.toString();
            this.target.find('select').val(text === 'true' ? 'true' : (text === 'false' ? 'false' : ''));

            // 打开面板时同步一次：加载模板后元素的锁定状态与面板选项保持一致
            this.apply();
        },

        // 把当前选择应用到元素（禁用/恢复拖动 + 光标提示）
        apply: function () {
            if (global.EaPrintElementTypes
                && typeof global.EaPrintElementTypes.applyPositionFixed === 'function') {
                global.EaPrintElementTypes.applyPositionFixed(this.printElement,
                    'true' === this.target.find('select').val());
            }
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // ── 表格：只读「字段名」 ───────────────────────────────────────────────
    //
    // 为什么不用 hiprint 原生的 field 项：基类 filterOptionItems 在**元素类型带 field** 时会把
    // “字段名”项**整项过滤掉**（我们的明细元素类型带 field = 从表名，见 ea-print-hiprint-fields.js
    // 的 buildDetailElementTypes），于是选中明细表格时右侧根本没有这一项；而原生项在基础表格上
    // 又是可编辑下拉。这里换一个独立名字（eaFieldName）注册只读项：既绕开那套过滤，也统一形态。
    var fieldNameItem = {
        name: 'eaFieldName',

        createTarget: function (printElement, options, printElementType) {
            this.printElement = printElement;

            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="hiprint-option-item-label">字段名</div>' +
                '<div class="hiprint-option-item-field">' +
                '<input type="text" class="auto-submit" readonly="readonly" disabled="disabled" title="' + READONLY_TIP + '" />' +
                '</div>' +
                '</div>');
            return this.target;
        },

        // 只读展示：不参与模板数据（返回 undefined，hiprint 不会写任何键）
        getValue: function () {
        },

        // 取值口径与 hiprint 自身的 getField() 一致：元素实例 → 元素类型 → tid 反查
        //（明细表格的反查结果就是从表名；基础表格未绑定时为空）
        setValue: function (value, options, printElementType) {
            var field = value
                || (printElementType && printElementType.field)
                || resolveFieldByTid(elementTid(this.printElement, printElementType));

            this.target.find('input').val(field || '');
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // 由元素类型 tid 反查数据源字段名（实现在 ea-print-hiprint-fields.js，已导出）
    function resolveFieldByTid(tid) {
        return (tid && global.EaPrintElementTypes && global.EaPrintElementTypes.resolveFieldByTid)
            ? (global.EaPrintElementTypes.resolveFieldByTid(tid) || '')
            : '';
    }

    // ── 列属性：只读 columnId ─────────────────────────────────────────────
    //
    // 列属性弹窗的项来自 tableColumn 段（hiprint.bundle.js:3857），而 setValue 的第二个参数就是
    // **列对象**（bundle:7213），所以直接读 options.columnId
    //（hiprint 的定义：columnId = e.columnId || e.field，见 bundle:1548）。
    var READONLY_COLUMN_TIP = '列标识（通常是字段名），不可修改';

    var columnIdItem = {
        name: 'eaColumnId',

        createTarget: function () {
            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="hiprint-option-item-label">columnId</div>' +
                '<div class="hiprint-option-item-field">' +
                '<input type="text" class="auto-submit" readonly="readonly" disabled="disabled" title="' + READONLY_COLUMN_TIP + '" />' +
                '</div>' +
                '</div>');
            return this.target;
        },

        getValue: function () {
        },

        setValue: function (value, options) {
            this.target.find('input').val((options && options.columnId) || '');
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // ── 表格：表脚函数（覆盖 hiprint 内置项，额外提供一个“填入合计模板”按钮）──────
    //
    // hiprint 的表脚：表格属性里的「表格脚函数」写 function(options, rows, data)，
    // 返回值就是 <tfoot> 的内容（TableExcelHelper.createTableFooter 把它 append 进 tfoot，
    // 见 hiprint.bundle.js:1589-1592），再由「表格脚重复」（tableFooterRepeat）决定
    // 每页重复 / 只在最后一页 / 不打印。
    //
    // 内置项（bundle:3197-3211）只是个光秃秃的 textarea；这里**完整保留它的行为**
    // （同样的标签、同样的 textarea 与 placeholder，值同样写回 options.footerFormatter），
    // 只在其下补一个「填入合计模板」按钮：点击把模板填进 textarea 并触发 change，
    // 借 hiprint 自己的 auto-submit 提交流程写回（bundle:7186），之后可按需修改。
    var FOOTER_TEMPLATE = [
        'function(options, rows, data){',
        '    // 表脚合计：首列显示“合计”，能转成数字的列求和（否则该格留空）',
        '    // 注意：列清单在不同调用路径下可能是 [[列…]] 或 [列…]，两种都兼容；',
        '    // 整段再包一层 try —— 表脚函数一旦抛错，hiprint 会让整张表渲染失败。',
        '    try {',
        '        var raw = options.columns || [];',
        '        // 只认数组形态：[[列…]] 取第一行，[列…] 直接用，其它形态当作没有列',
        '        var columns = Array.isArray(raw[0]) ? raw[0] : (Array.isArray(raw) ? raw : []);',
        '        var body = rows || [];',
        '        if (!columns.length) { return \'\'; }',
        '        var sumOf = function(columnId){',
        '            var total = 0, has = false;',
        '            body.forEach(function(row){',
        '                var value = parseFloat(row[columnId]);',
        '                if (isFinite(value)) { total += value; has = true; }',
        '            });',
        '            return has ? (Math.round(total * 100) / 100) : \'\';',
        '        };',
        '        var cells = columns.map(function(column, index){',
        '            var text = index === 0 ? \'合计\' : sumOf(column.columnId || column.field);',
        '            return \'<td style="text-align:\' + (column.align || column.halign || \'left\') + \';">\' + text + \'</td>\';',
        '        }).join(\'\');',
        '        return \'<tr>\' + cells + \'</tr>\';',
        '    } catch (e) {',
        '        console.warn(\'[ea-print] 表脚函数执行失败：\', e);',
        '        return \'\';',
        '    }',
        '}'
    ].join('\n');

    // 表脚函数的包装 / 拆包（实现在 ea-print-hiprint-fields.js；包装是幂等的）
    function wrapFooter(text) {
        return (global.EaPrintElementTypes
            && typeof global.EaPrintElementTypes.wrapFooterFunction === 'function')
            ? global.EaPrintElementTypes.wrapFooterFunction(text)
            : text;
    }

    function unwrapFooter(text) {
        return (global.EaPrintElementTypes
            && typeof global.EaPrintElementTypes.unwrapFooterFunction === 'function')
            ? global.EaPrintElementTypes.unwrapFooterFunction(text)
            : text;
    }

    var footerFormatterItem = {
        name: 'footerFormatter',

        createTarget: function () {
            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="hiprint-option-item-label">表格脚函数</div>' +
                '<div class="hiprint-option-item-field">' +
                '<textarea style="height:80px;" placeholder="function(options,rows,data){ return \'<tr></tr>\' };" class="auto-submit"></textarea>' +
                '<div class="ea-print-footer-actions">' +
                '<button type="button" class="ea-print-footer-template-btn">填入合计模板</button>' +
                '</div>' +
                '</div>' +
                '</div>');

            var textarea = this.target.find('textarea');
            this.target.find('.ea-print-footer-template-btn').bind('click', function () {
                textarea.val(FOOTER_TEMPLATE).trigger('change');
            });

            return this.target;
        },

        // 写回模板时**包一层 try**：hiprint 调用表脚函数时没有保护（一抛错整张表就没了），
        // 所以模板里存的是包装后的文本（hiprint eval 出来即是安全函数）；旧模板的裸函数也会被包上。
        getValue: function () {
            var text = this.target.find('textarea').val();
            if (text) {
                return wrapFooter(text);
            }
        },

        // 面板里显示**用户原文**（拆掉包装），避免反复保存时越套越深
        setValue: function (value) {
            this.target.find('textarea').val(unwrapFooter(value));
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // ── 「标题」项（覆盖 hiprint 内置项：面板显示“画布上实际显示的标题”）────────────────
    //
    // hiprint 文本元素的显示值来自 getTitle()：options.title || 元素类型的 title（bundle:6100-6102），
    // 而 updateDesignViewFromOptions 重绘时走同一口径（bundle:6096）—— 所以 options.title 一有值就优先生效。
    // 绑定了字段的文本元素：options.title 为空、显示的是元素类型的 title（字段显示名），可内置的
    // 标题项只读 options.title ⇒ 面板空白、与画布不一致。这里覆盖该项：空值时把“实际显示的标题”
    // 回填进输入框；只有用户真的改了，才写回 options.title（模板 JSON 保持干净）。
    var titleItem = {
        name: 'title',

        createTarget: function (printElement, options, printElementType) {
            this.printElement = printElement;

            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="hiprint-option-item-label">标题</div>' +
                '<div class="hiprint-option-item-field">' +
                '<input type="text" class="auto-submit" />' +
                '</div>' +
                '</div>');
            return this.target;
        },

        // 仍是回填的那个值（用户没改）→ 返回 undefined，不写 options.title
        // 注意：选项项在 hiprint 里是全局单例（项注册表），面板未渲染时 this.target 可能为空，
        // 所以取值/回填前都要判断（例如别的代码路径触发 submitOption 时会走到这里）
        getValue: function () {
            if (!this.target || !this.target.length) {
                return undefined;
            }

            var text = this.target.find('input').val() || '';
            if (this.filled && text === this.filled) {
                return undefined;
            }

            return text === '' ? undefined : text;
        },

        setValue: function (value, options, printElementType) {
            if (!this.target || !this.target.length) {
                return;
            }

            var text = value === null || value === undefined ? '' : String(value);

            // 空值时显示“实际显示的标题”（元素类型的 title），并记住它是回填的
            this.filled = text === '' ? (((printElementType && printElementType.title) || '') + '') : null;
            this.target.find('input').val(this.filled === null ? text : this.filled);
        },

        destroy: function () {
            this.target.remove();
        }
    };

    global.HIPRINT_CONFIG = global.HIPRINT_CONFIG || {};
    global.HIPRINT_CONFIG.optionItems = (global.HIPRINT_CONFIG.optionItems || [])
        .concat([fieldOptionItem, perPageRepeatItem, positionFixedItem, fieldNameItem, columnIdItem,
            footerFormatterItem, titleItem]);

    // 把「位置固定」项加进各元素类型的 supportOptions（与「层级」同一套挂载机制：
    // hiprint 的属性面板只渲染元素类型 supportOptions 里列出的项）。
    // 元素类型名单与「层级」共用（Z_INDEX_TYPES 由 ea-print-hiprint-fields.js 导出）。
    function installPositionFixedOption() {
        var config = global.HIPRINT_CONFIG;
        var types = (global.EaPrintElementTypes && global.EaPrintElementTypes.Z_INDEX_TYPES) || [];
        if (!config || types.length === 0) {
            return;
        }

        types.forEach(function (type) {
            var section = config[type];
            if (!section || !Array.isArray(section.supportOptions)) {
                // 该类型没有默认配置：不动它（配置是浅合并，制造空数组会顶掉默认项）
                return;
            }

            var exists = section.supportOptions.some(function (option) {
                return option && option.name === POSITION_FIXED_ITEM;
            });
            if (!exists) {
                section.supportOptions.push({ name: POSITION_FIXED_ITEM, hidden: false });
            }
        });
    }

    installPositionFixedOption();

    // 表格相关的只读项挂载（幂等）：
    //   · table 段：去掉 hiprint 原生的 field 项（要么被过滤、要么是可编辑下拉），
    //     把只读「字段名」放到该段**最前面**；
    //   · tableColumn 段：把只读 columnId 放到**最前面**。
    function installTableReadonlyItems() {
        var config = global.HIPRINT_CONFIG;
        if (!config) {
            return;
        }

        config.optionItems = config.optionItems || [];
        [fieldNameItem, columnIdItem].forEach(function (item) {
            if (config.optionItems.indexOf(item) < 0) {
                config.optionItems.push(item);
            }
        });

        var table = config.table;
        if (table && Array.isArray(table.supportOptions)) {
            table.supportOptions = table.supportOptions.filter(function (option) {
                return !(option && option.name === 'field');
            });
            if (!table.supportOptions.some(function (option) {
                return option && option.name === fieldNameItem.name;
            })) {
                table.supportOptions.unshift({ name: fieldNameItem.name, hidden: false });
            }
        }

        var tableColumn = config.tableColumn;
        if (tableColumn && Array.isArray(tableColumn.supportOptions)) {
            if (!tableColumn.supportOptions.some(function (option) {
                return option && option.name === columnIdItem.name;
            })) {
                tableColumn.supportOptions.unshift({ name: columnIdItem.name, hidden: false });
            }
        }
    }

    installTableReadonlyItems();

    // ── HTML文本：字段名项 + 「HTML内容」输入项 ─────────────────────────────
    //
    // hiprint 的 html 元素内容只有两个来源（bundle:6240-6246）：options.formatter（函数，优先）
    // 或 options.content（HTML 串）；而它的配置段（hiprint.config.js:684-710）默认只有
    // showInPage/unShowInPage/fixed/axis/formatter —— 既没有内容输入项、也没有字段名项，
    // 因此新拖出来的 HTML 文本既没内容、也绑不了字段。这里各补一项（只作用于 html 段）。
    // 项名必须是 content：hiprint 的 submitOption 按**项名**写回 options（bundle:1165），
    // 而 html 元素渲染时读的正是 options.content（bundle:6243-6246）。若用自定义名，
    // 值会写进自造键、渲染侧读不到（只有面板自身还能显示）。
    var HTML_CONTENT_ITEM = 'content';

    var htmlContentItem = {
        name: HTML_CONTENT_ITEM,

        createTarget: function (printElement, options, printElementType) {
            this.printElement = printElement;

            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="hiprint-option-item-label">HTML内容</div>' +
                '<div class="hiprint-option-item-field">' +
                '<textarea style="height:80px;" class="auto-submit" ' +
                'title="静态HTML；要显示字段值请在「格式化函数」里用 data（formatter 优先于本项）"></textarea>' +
                '</div>' +
                '</div>');

            // 两件事都要做：
            //   ① 设计态即时预览：hiprint 的 updateTargetHtml 只认 formatter（bundle:6230-6235），
            //      不会因为 options.content 变化而重绘 ⇒ 直接把内容刷到画布上；
            //   ② 立即写回 options.content：预览/打印是**用模板数据重新渲染**的（bundle:1203 会调
            //      createTarget，html 元素在那里读 options.content，6243-6246），而 textarea 的
            //      change 要失焦才触发（hiprint 的 auto-submit 也绑 change，7186）——不改成 input
            //      的话，敲完内容直接点预览/打印就会看不到。
            var item = this;
            this.target.find('textarea').on('input', function () {
                item.applyToCanvas();

                if (item.printElement && typeof item.printElement.submitOption === 'function') {
                    item.printElement.submitOption();
                }
            });

            return this.target;
        },

        // 把当前文本直接画到元素上（仅设计态预览；模板里存的是 options.content）
        applyToCanvas: function () {
            var element = this.printElement;
            if (!element || !element.designTarget || !element.designTarget.length) {
                return;
            }

            var content = element.designTarget.find('.hiprint-printElement-html-content');
            if (content.length > 0) {
                content.html(this.target.find('textarea').val() || '');
            }
        },

        getValue: function () {
            if (!this.target || !this.target.length) {
                return undefined;
            }

            var text = this.target.find('textarea').val() || '';
            return text === '' ? undefined : text;
        },

        setValue: function (value) {
            if (!this.target || !this.target.length) {
                return;
            }

            this.target.find('textarea').val(value === null || value === undefined ? '' : value);
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // 把「字段名」与「HTML内容」挂到 html 段（幂等）。顺序：字段名 → HTML内容 → 原生项（formatter 等）。
    function installHtmlElementItems() {
        var config = global.HIPRINT_CONFIG;
        if (!config) {
            return;
        }

        config.optionItems = config.optionItems || [];
        if (config.optionItems.indexOf(htmlContentItem) < 0) {
            config.optionItems.push(htmlContentItem);
        }

        var section = config.html;
        if (!section || !Array.isArray(section.supportOptions)) {
            // 没有 html 段默认配置：不动它（配置是浅合并，制造空数组会顶掉默认项）
            return;
        }

        var options = section.supportOptions;
        var missing = [fieldOptionItem.name, HTML_CONTENT_ITEM].filter(function (name) {
            return !options.some(function (option) {
                return option && option.name === name;
            });
        });

        if (missing.length > 0) {
            // 插到最前面，保持「字段名 → HTML内容 → 原生项」的顺序
            section.supportOptions = missing.map(function (name) {
                return { name: name, hidden: false };
            }).concat(options);
        }
    }

    installHtmlElementItems();

    // ── 多层表头：结构变换（纯函数，同时挂到 window.EaPrintMultiHeader 便于单测/复用）──────
    //
    // hiprint 里 options.columns 的**每一行就是一层表头**（bundle:4534-4541 把每一行包装成一层，
    // createTableHead 按 totalLayer 逐层生成 <tr>，bundle:1578-1588）；跨行/跨列用 rowspan/colspan
    //（getOrderdColumns 按 rowspan 分层，bundle:1739-1750，取**最后一层**作为数据列）。

    // 以已有对象为原型新建同类实例：层与列在保存时都会调用 getPrintElementOptionEntity()
    //（表格的 options 类重写了它，bundle:4561-4570），用普通对象会抛错；这里借原型，
    // 避免依赖 hiprint 内部类。
    function createLike(template, props) {
        var object = template ? Object.create(Object.getPrototypeOf(template)) : {};

        Object.keys(props || {}).forEach(function (key) {
            object[key] = props[key];
        });

        return object;
    }

    // 列的展示名
    function columnLabel(column, index) {
        if (!column) {
            return '';
        }

        return column.title || column.field || column.columnId || ('第' + (index + 1) + '列');
    }

    // 读出纯结构（供展示与判断）：[[列…], …]
    //
    // ⚠️ 运行时的 options.columns 是**层对象的数组**（每层用 .columns 放列，bundle:4534-4541），
    // 不是模板 JSON 里的 [[列…]] —— 按后者读会得到空数组，表现为“明明有很多列却说至少两列”。
    function readColumns(options) {
        var layers = options && options.columns;
        if (!Array.isArray(layers) || layers.length === 0) {
            return [];
        }

        return layers.map(function (layer) {
            return (layer && Array.isArray(layer.columns)) ? layer.columns : [];
        });
    }

    // 第一层里的“分组列”：colspan > 1
    function isGroupColumn(column) {
        return !!(column && Number(column.colspan) > 1);
    }

    // 把第一层的 [startIndex, endIndex] 这段包成一个分组（单层 → 双层）；成功返回 true
    //
    // 就地操作运行时结构：普通列复用原对象（保住原型与字段），只改 rowspan；分组标题列是新对象，
    // 必须借原型构造且 checked: true（否则保存时会被 layer.getPrintElementOptionEntity() 里的
    // filter(checked) 丢掉，bundle:4564-4566）。
    function groupColumns(options, startIndex, endIndex, title) {
        var layers = options && options.columns;
        if (!Array.isArray(layers) || layers.length === 0) {
            return false;
        }

        var first = layers[0].columns;
        if (!Array.isArray(first)
            || startIndex < 0 || endIndex >= first.length || startIndex >= endIndex) {
            return false;
        }

        // 不支持嵌套：所选范围里若已含分组列（colspan > 1）就不能再包一层。
        // 多个**并列**的分组（各覆盖不同的列段）是允许的。
        for (var i = startIndex; i <= endIndex; i++) {
            if (isGroupColumn(first[i])) {
                return false;
            }
        }

        var lowerColumns = first.slice(startIndex, endIndex + 1);

        // 其余列跨两行；被分组的列移到第二层，回落到默认的 rowspan/colspan = 1
        //
        // 注意：这里**必须设成 1，不能 delete**。hiprint 的列对象默认 rowspan/colspan = 1
        //（bundle:1548），而列宽计算靠 `for (var i = 0; i < t.rowspan; i++)` 把列逐层装上
        //（getOrderdColumns，bundle:1742）；值为 undefined 时这些列会被整层丢弃，
        // 使 rowColumns 变成 undefined，allAutoWidth 读 .forEach 直接抛 TypeError。
        // 范围外的列：普通列跨两行；**已是分组标题的列必须保持 rowspan = 1**。
        // 分组标题只占第一行，若被设成 2 会被 getOrderdColumns 复制进第二行，与第二层的列错位。
        first.forEach(function (column, index) {
            if (index < startIndex || index > endIndex) {
                column.rowspan = isGroupColumn(column) ? 1 : 2;
            }
        });
        lowerColumns.forEach(function (column) {
            column.rowspan = 1;
            column.colspan = 1;
        });

        // 分组标题列：只设 title/colspan/rowspan/halign/checked，默认表头居中。
        // 刻意**不设 columnId** —— 它在保存后会丢（加载时以 columnId = e.columnId || e.field 兜底，
        // bundle:1548，而分组列没有 field），所以“点分组表头”由 ea-print-design.js 自己接管。
        var groupColumn = createLike(first[0], {
            title: title || '分组',
            colspan: endIndex - startIndex + 1,
            rowspan: 1,
            // 表头居中：createTableHead 用 (halign || align) 设 text-align（bundle:1582）
            halign: 'center',
            checked: true
        });
        delete groupColumn.field;

        layers[0].columns = first.slice(0, startIndex)
            .concat([groupColumn])
            .concat(first.slice(endIndex + 1));

        if (layers.length < 2) {
            layers.push(createLike(layers[0], { columns: [] }));
        }

        // 这些列在第二层里的插入位置 = 该范围之前“分组列”的 colspan 之和
        //（与 ungroupColumns 同一算法：rowspan 列会被 getOrderdColumns 复制到下层、
        // 普通列不占第二层位置，bundle:1739-1750）。已有分组时按位置插入，不能整段覆盖。
        var lower = Array.isArray(layers[1].columns) ? layers[1].columns : [];
        var offset = 0;
        for (var j = 0; j < startIndex; j++) {
            if (isGroupColumn(first[j])) {
                offset += Number(first[j].colspan);
            }
        }

        layers[1].columns = lower.slice(0, offset)
            .concat(lowerColumns)
            .concat(lower.slice(offset));
        layers.length = 2;

        return true;
    }

    // 删除第 groupIndex 个分组列：其列提回第一层；若已无分组则塌回单层。成功返回 true
    function ungroupColumns(options, groupIndex) {
        var layers = options && options.columns;
        if (!Array.isArray(layers) || layers.length < 2) {
            return false;
        }

        var first = layers[0].columns;
        var column = Array.isArray(first) ? first[groupIndex] : null;
        if (!isGroupColumn(column)) {
            return false;
        }

        var lower = Array.isArray(layers[1].columns) ? layers[1].columns : [];
        var size = Number(column.colspan);

        // 该分组覆盖的列在第二层里的起点：只累计前面那些分组列的 colspan
        //（rowspan 列会被 getOrderdColumns 复制到下层，bundle:1739-1750，普通列不占第二层位置）
        var offset = 0;
        for (var i = 0; i < groupIndex; i++) {
            if (isGroupColumn(first[i])) {
                offset += Number(first[i].colspan);
            }
        }

        var lifted = lower.slice(offset, offset + size);
        var remained = lower.slice(0, offset).concat(lower.slice(offset + size));
        var head = first.slice(0, groupIndex).concat(lifted).concat(first.slice(groupIndex + 1));
        var stillGrouped = head.some(isGroupColumn);

        // 提回第一层的列：仍有两层时它们要跨两行（否则第二行会空出格子）；塌回单层时设 1
        lifted.forEach(function (item) {
            item.rowspan = stillGrouped ? 2 : 1;
            item.colspan = 1;
        });

        if (stillGrouped) {
            // 仍有别的分组：保持两层，其它列的 rowspan 不动
            layers[0].columns = head;
            layers[1].columns = remained;
            return true;
        }

        // 不再有分组：塌回单层，所有列回落到默认的 rowspan/colspan = 1
        head.forEach(function (item) {
            item.rowspan = 1;
            item.colspan = 1;
        });

        layers[0].columns = head;
        layers.length = 1;

        return true;
    }

    // 把所有层、所有列的 rowspan/colspan 补成 >= 1 的数值（就地）。
    //
    // hiprint 的列对象默认就是 1（bundle:1548）；历史版本里被 delete 过的列会让
    // getOrderdColumns 丢掉整层、rowColumns 变成 undefined（allAutoWidth 抛 TypeError）。
    // 每次结构变化后都过一遍，既保证合法，也能自愈旧模板。
    function normalizeColumnSpans(options) {
        var layers = options && options.columns;
        if (!Array.isArray(layers)) {
            return;
        }

        layers.forEach(function (layer) {
            var columns = layer && layer.columns;
            if (!Array.isArray(columns)) {
                return;
            }

            columns.forEach(function (column) {
                if (!column) {
                    return;
                }

                if (!(Number(column.rowspan) >= 1)) {
                    column.rowspan = 1;
                }

                if (!(Number(column.colspan) >= 1)) {
                    column.colspan = 1;
                }
            });
        });
    }

    global.EaPrintMultiHeader = {
        readColumns: readColumns,
        isGroupColumn: isGroupColumn,
        groupColumns: groupColumns,
        ungroupColumns: ungroupColumns,
        normalizeColumnSpans: normalizeColumnSpans,
        columnLabel: columnLabel,
        createLike: createLike
    };

    // ── 多层表头：结构改完后刷新元素 ────────────────────────────────────────
    //
    // 结构是**就地改**的（见 groupColumns/ungroupColumns），这里只负责刷新：
    // 先把跨行/跨列补成合法值（顺带自愈旧模板），再重建表格内容 + 让右侧面板重算。
    // **不调 submitOption()**：hiprint 的选项项是全局单例，且「列清单」项会把旧值写回
    // options.columns，反而覆盖刚改好的结构。
    function refreshTableElement(printElement) {
        if (!printElement || !printElement.options) {
            return;
        }

        normalizeColumnSpans(printElement.options);

        if (typeof printElement.updateDesignViewFromOptions === 'function') {
            // 表格的该方法会 html("") 重建内容（bundle:3634-3639）
            printElement.updateDesignViewFromOptions();
        }

        if (global.hinnn && global.hinnn.event) {
            global.hinnn.event.trigger(printElement.getPrintElementSelectEventKey(), {
                printElement: printElement
            });
        }
    }

    // ── 自建轻量弹窗（不依赖 bootstrap 的 JS 初始化）────────────────────────
    function openDialog(html) {
        var dialog = global.jQuery(html);
        dialog.on('click', '.ea-print-dialog-cancel', function () {
            dialog.remove();
        });

        global.jQuery('body').append(dialog);
        return dialog;
    }

    // 「新增多层表头」弹窗：选开始列、结束列、标题
    function openGroupDialog(printElement) {
        var layers = printElement && printElement.options && printElement.options.columns;
        var first = readColumns(printElement && printElement.options)[0] || [];

        // 诊断（验收后可删）：确认读到的是运行时的“层对象”结构
        console.log('[ea-print] 多层表头：层数=' + (Array.isArray(layers) ? layers.length : 'N/A')
            + '，第一层列数=' + first.length);

        if (first.length < 2) {
            global.alert('至少要有两列才能做多层表头。');
            return;
        }

        var optionsHtml = '';
        first.forEach(function (column, index) {
            optionsHtml += '<option value="' + index + '">' + (index + 1) + '. '
                + columnLabel(column, index)
                + (isGroupColumn(column) ? '（分组）' : '')
                + '</option>';
        });

        var dialog = openDialog(
            '<div class="ea-print-dialog-overlay">' +
            '<div class="ea-print-dialog">' +
            '<div class="ea-print-dialog-title">新增多层表头</div>' +
            '<div class="ea-print-dialog-body">' +
            '<div class="ea-print-dialog-row"><label>开始列</label><select class="ea-print-dialog-start">' + optionsHtml + '</select></div>' +
            '<div class="ea-print-dialog-row"><label>结束列</label><select class="ea-print-dialog-end">' + optionsHtml + '</select></div>' +
            '<div class="ea-print-dialog-row"><label>标题</label><input type="text" class="ea-print-dialog-text" placeholder="例如：金额含税" /></div>' +
            '</div>' +
            '<div class="ea-print-dialog-actions">' +
            '<button type="button" class="ea-print-dialog-ok">确定</button>' +
            '<button type="button" class="ea-print-dialog-cancel">取消</button>' +
            '</div>' +
            '</div>' +
            '</div>');

        dialog.find('.ea-print-dialog-end').val(String(first.length - 1));

        dialog.find('.ea-print-dialog-ok').on('click', function () {
            var start = Number(dialog.find('.ea-print-dialog-start').val());
            var end = Number(dialog.find('.ea-print-dialog-end').val());
            var title = global.jQuery.trim(dialog.find('.ea-print-dialog-text').val() || '');

            if (!(start < end)) {
                global.alert('开始列必须小于结束列。');
                return;
            }

            // 不支持嵌套：所选范围含分组表头时拒绝（多个并列分组是允许的）
            var current = readColumns(printElement.options)[0] || [];
            var nested = false;
            for (var k = start; k <= end; k++) {
                if (isGroupColumn(current[k])) {
                    nested = true;
                    break;
                }
            }

            if (nested) {
                global.alert('所选范围包含分组表头，不能再分组；请选择未被分组的列。');
                return;
            }

            if (!groupColumns(printElement.options, start, end, title)) {
                global.alert('列范围不合法，未做修改。');
                return;
            }

            dialog.remove();
            refreshTableElement(printElement);
        });
    }

    // ── 「分组表头」入口：只有一个「新增分组表头」按钮 ─────────────────────
    //
    // 分组列**本身**的编辑与删除走 hiprint 原生的「列属性」：点画布上的表头单元格即打开
    //（setColumnsOptions，bundle:3850-3876），前提是该列有 columnId（见 groupColumns）。
    var GROUP_HEADER_ITEM = 'eaGroupHeader';

    var groupHeaderItem = {
        name: GROUP_HEADER_ITEM,

        createTarget: function (printElement, options, printElementType) {
            this.printElement = printElement;

            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="hiprint-option-item-label">分组表头</div>' +
                '<div class="hiprint-option-item-field">' +
                '<button type="button" class="ea-print-multi-header-btn">新增分组表头</button>' +
                '</div>' +
                '</div>');

            var item = this;
            this.target.find('.ea-print-multi-header-btn').on('click', function () {
                openGroupDialog(item.printElement);
            });

            return this.target;
        },

        // 只读展示项：不参与模板数据
        getValue: function () {
        },

        setValue: function () {
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // ── 分组列的「删除分组」项（挂在 tableColumn 段，显示在「列属性」弹窗底部）──────────
    //
    // 只在分组列（colspan > 1）上显示；点击后按 columnId 反查它在第一层的下标，调用
    // ungroupColumns() 做**新增的逆向动作**（列提回第一层、清理 rowspan/colspan、已无分组则
    // 塌回单层），随后刷新表格。
    var GROUP_DELETE_ITEM = 'eaGroupDelete';

    var groupDeleteItem = {
        name: GROUP_DELETE_ITEM,

        createTarget: function (printElement, options, printElementType) {
            // 注意：列属性弹窗里第二个参数是**列对象**、没有 printElement（bundle:7213），
            // 所以删除时靠“最近选中的元素”定位所属表格（由 ea-print-design.js 记录）。
            this.column = options;

            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="hiprint-option-item-field">' +
                '<button type="button" class="ea-print-group-delete">删除分组</button>' +
                '</div>' +
                '</div>');

            var item = this;
            this.target.find('.ea-print-group-delete').on('click', function () {
                item.deleteGroup();
            });

            return this.target;
        },

        deleteGroup: function () {
            var column = this.column;
            var state = global.eaPrintDesignState;
            var element = state && state.element;
            var layers = element && element.options && element.options.columns;

            if (!isGroupColumn(column) || !Array.isArray(layers) || layers.length === 0) {
                global.alert('找不到所属表格，无法删除分组。');
                return;
            }

            var first = layers[0].columns || [];
            var index = -1;

            for (var i = 0; i < first.length; i++) {
                // 优先按 columnId 定位（分组列在建时都带唯一 columnId），再退回对象引用
                if (column.columnId && first[i].columnId === column.columnId) {
                    index = i;
                    break;
                }

                if (first[i] === column) {
                    index = i;
                    break;
                }
            }

            if (index < 0 || !ungroupColumns(element.options, index)) {
                global.alert('删除分组失败，请刷新后重试。');
                return;
            }

            refreshTableElement(element);
        },

        // 只读展示项：不参与模板数据
        getValue: function () {
        },

        setValue: function (value, options) {
            // 非分组列（普通列）不显示「删除分组」
            this.column = options;
            if (this.target) {
                if (isGroupColumn(options)) {
                    this.target.show();
                }
                else {
                    this.target.hide();
                }
            }
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // 挂载（幂等）：table 段最前放「分组表头」入口；tableColumn 段**末尾**放「删除分组」。
    function installGroupHeaderItems() {
        var config = global.HIPRINT_CONFIG;
        if (!config) {
            return;
        }

        config.optionItems = config.optionItems || [];
        [groupHeaderItem, groupDeleteItem].forEach(function (item) {
            if (config.optionItems.indexOf(item) < 0) {
                config.optionItems.push(item);
            }
        });

        var table = config.table;
        if (table && Array.isArray(table.supportOptions)) {
            if (!table.supportOptions.some(function (option) {
                return option && option.name === GROUP_HEADER_ITEM;
            })) {
                table.supportOptions.unshift({ name: GROUP_HEADER_ITEM, hidden: false });
            }
        }

        var tableColumn = config.tableColumn;
        if (tableColumn && Array.isArray(tableColumn.supportOptions)) {
            // 放在末尾 ⇒ 弹窗里显示在底部（“底部提供删除按钮”）
            if (!tableColumn.supportOptions.some(function (option) {
                return option && option.name === GROUP_DELETE_ITEM;
            })) {
                tableColumn.supportOptions.push({ name: GROUP_DELETE_ITEM, hidden: false });
            }
        }
    }

    installGroupHeaderItems();
})(window);
