// 打印元素类型的共享定义：设计页与打印页必须用**同一套** tid ↔ 字段名映射。
//
// 为什么共享：hiprint 的模板 JSON 里元素只保留 `{tid, options}`（见 PrintTemplate.getJsonTid()），
// 元素类型（type、field、表格 columns 等）保存在“元素类型注册表”里，恢复模板时按 tid 回查
// （hiprint.bundle.js 的 initPrintElements：`n.printElementType ? … : getElementType(n.tid)`，
// 查不到的元素会被直接丢弃）。因此：
//   - 设计器用本文件注册元素类型并保存 tid 形态的 JSON；
//   - 打印页必须用本文件、按同一份字段清单注册同一套元素类型，模板里的元素才能被还原并绑到数据。
//
// 三类元素与命名口径：
//   1) 基础元素（文本/长文/图片/表格/线/矩形）—— 与字段无关；
//   2) 字段元素 —— 每个可读字段一个 text 元素，tid = `eaField.<字段名>`，字段名（Bfield.Name）即数据键；
//   3) 明细元素 —— 每个从表（子表）一个 **table** 元素，tid = `eaField.detail.<从表名>`，
//      数据源字段 = 从表名（打印数据里的明细数组就是以从表名为键，见后端 PrintDataBuilder），
//      显示名 = 可读字段里该子表 join 的属性值（如 `-#details`，只作显示，
//      含 `-`/`#` 的符号因此不会进入标识，避免影响 DOM 属性、选择器与 JSON 键）。
(function (global) {
    'use strict';

    // ===== 层级（z-index）支持 =====
    //
    // hiprint 没有“层”的概念：元素叠放由渲染顺序决定（Panel.orderPrintElements 先按 left、再按 top，
    // bundle:6994-6999），且设计态与打印态用的是同一套排序，所以单靠位置无法调层。
    // 但元素样式来自「元素类型 supportOptions 中每一项的 css(target, value)」
    // （BasePrintElement.css，bundle:1220-1234；内置 fontSize 项就是自己 target.css('font-size', ...)），
    // 于是注册一个 zIndex 项并把它加进各元素类型的 supportOptions，就能让设计器与打印页都给元素
    // 输出内联 z-index。不填该项时不输出 z-index，存量模板行为不变。
    var Z_INDEX_ITEM = 'zIndex';

    // 需要「层级」项的元素类型（没有对应默认配置的类型会自动跳过）
    var Z_INDEX_TYPES = ['text', 'longText', 'image', 'table', 'tableCustom', 'html', 'hline', 'vline', 'rect', 'oval'];

    // 层级选项项：hiprint 通过 css(target, value) 应用样式（与内置 fontSize/fontWeight 同一机制）
    var zIndexOptionItem = {
        name: Z_INDEX_ITEM,

        css: function (target, value) {
            if (!target || !target.length) {
                return null;
            }

            var zIndex = Number(value);
            if (value === undefined || value === null || value === '' || !isFinite(zIndex)) {
                // 未设置：清掉可能残留的内联样式，回到「按位置决定叠放」的原行为
                target[0].style.zIndex = '';
                return null;
            }

            target.css('z-index', String(zIndex));
            return 'z-index:' + zIndex;
        },

        createTarget: function () {
            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="hiprint-option-item-label">层级（大的在上）</div>' +
                '<div class="hiprint-option-item-field">' +
                '<input type="number" class="auto-submit" placeholder="默认（按位置）" />' +
                '</div>' +
                '</div>');
            return this.target;
        },

        getValue: function () {
            var text = this.target.find('input').val();
            if (text === undefined || text === null || text === '') {
                return undefined;
            }

            var value = Number(text);
            return isFinite(value) ? value : undefined;
        },

        setValue: function (value) {
            this.target.find('input').val(value === undefined || value === null ? '' : value);
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // 注册「层级」项并把它加进各元素类型的 supportOptions。
    // 设计页与打印页都要挂：样式是在渲染时应用的。
    // 配置通过 window.HIPRINT_CONFIG 覆盖（hiprint.bundle.js 首次使用时 $.extend(instance, HIPRINT_CONFIG)），
    // 所以本文件必须在 hiprint 首次使用之前加载（两个页面都满足）。
    // 注意：这里**不能**制造空的 supportOptions —— 配置是浅合并，空数组会把该类型的默认属性项整批顶掉。
    function installZIndexOption() {
        var config = global.HIPRINT_CONFIG;
        if (!config) {
            // 页面没引 hiprint/hiprint.config.js（即没有默认配置）：跳过，避免顶掉默认项
            return;
        }

        config.optionItems = config.optionItems || [];
        if (config.optionItems.indexOf(zIndexOptionItem) < 0) {
            config.optionItems.push(zIndexOptionItem);
        }

        Z_INDEX_TYPES.forEach(function (type) {
            var section = config[type];
            if (!section || !Array.isArray(section.supportOptions)) {
                // 该类型没有默认配置：不动它
                return;
            }

            var exists = section.supportOptions.some(function (option) {
                return option && option.name === Z_INDEX_ITEM;
            });
            if (!exists) {
                section.supportOptions.push({ name: Z_INDEX_ITEM, hidden: false });
            }
        });
    }

    installZIndexOption();

    // ===== 「位置固定」（只锁设计器里的拖动）=====
    //
    // 项的定义与挂载（supportOptions）在 ea-print-hiprint-config.js —— 那是设计期专用配置；
    // 这里只提供“应用锁定”的能力，因为设计页（ea-print-design.js）加载模板后要复用。

    // 位置固定项名 / 锁定元素上的类名（光标提示见 design.html）
    var POSITION_FIXED_ITEM = 'eaPositionFixed';
    var POSITION_FIXED_CLASS = 'ea-print-position-fixed';

    // 应用/取消「位置固定」：只禁用拖动（hidraggable），不动缩放（hireizeable），
    // 也不影响点击选中与改属性。
    //
    // 为什么用 hidraggable('disable') 而不是 onBeforeDrag 拦截：disabled 时 hiprint 不绑定
    // mousemove/mousedown（见 hiprint.bundle.js 的 $.fn.hidraggable），鼠标交互整体摘掉，
    // 因此我们的“禁止”光标不会被它清掉；而缩放走的是另一个组件（hireizeable），不受影响。
    function applyPositionFixed(printElement, locked) {
        if (!printElement) {
            return;
        }

        var target = printElement.designTarget;
        if (!target || !target.length) {
            return;
        }

        if (locked) {
            target.hidraggable('disable');
            target.addClass(POSITION_FIXED_CLASS);
            return;
        }

        target.hidraggable('enable');
        target.removeClass(POSITION_FIXED_CLASS);
    }

    // 按元素自身的选项重新应用一次（设计页加载模板后遍历元素调用）
    function applyPositionFixedByOptions(printElement) {
        if (!printElement || !printElement.options) {
            return;
        }

        applyPositionFixed(printElement, printElement.options[POSITION_FIXED_ITEM] === true);
    }

    // ===== 表格的「列」分组标题（列清单靠后）=====
    //
    // hiprint 的 columns 项就是“列选择 / 隐藏列”：复选框控制列的显示与隐藏、拖动列标题排序
    //（见 hiprint.bundle.js:2937-2991）。它本来就挂在 table 段（hiprint.config.js:429），
    // 也就是**表属性**；原本排在表格项列表末尾、紧贴“列属性”区上方，容易被误当成列属性。
    // 这里只做展示层调整：把它连同只读标题一起放到表格项列表**末尾**，让基础属性与通用项在前。
    var COLUMNS_TITLE_ITEM = 'eaColumnsTitle';

    var columnsTitleOptionItem = {
        name: COLUMNS_TITLE_ITEM,

        createTarget: function () {
            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="ea-print-columns-title">列（勾选显示 / 拖动列标题排序）</div>' +
                '</div>');
            return this.target;
        },

        // 只读标题：返回 undefined，hiprint 不会把任何键写进元素选项
        getValue: function () {
        },

        setValue: function () {
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // 把 table 段的 columns 项提到靠前位置，并在它前面插入我们的只读标题项（幂等）
    function installColumnsTitleOption() {
        var config = global.HIPRINT_CONFIG;
        var section = config && config.table;
        if (!section || !Array.isArray(section.supportOptions)) {
            // 没有 table 段默认配置：不动它（配置是浅合并，制造空数组会顶掉默认项）
            return;
        }

        config.optionItems = config.optionItems || [];
        if (config.optionItems.indexOf(columnsTitleOptionItem) < 0) {
            config.optionItems.push(columnsTitleOptionItem);
        }

        var options = section.supportOptions;
        if (options.some(function (option) {
            return option && option.name === COLUMNS_TITLE_ITEM;
        })) {
            // 已处理过（两页都会调用，幂等）
            return;
        }

        var columnIndex = -1;
        for (var i = 0; i < options.length; i++) {
            if (options[i] && options[i].name === 'columns') {
                columnIndex = i;
                break;
            }
        }

        if (columnIndex < 0) {
            // 没有 columns 项（配置被改过）：不制造它，避免偏离默认配置
            return;
        }

        // 先摘出 columns 项，再连同标题一起放到表格项列表的**末尾**：
        // 表格的基础属性（标题、行高、打印类型…）与通用项（层级、位置固定、每页重复打印）在前，
        // 列清单靠后但带着明确标题 —— 既属于表属性，又不会挡在面板最前面。
        var columnsOption = options.splice(columnIndex, 1)[0];
        options.push({ name: COLUMNS_TITLE_ITEM, hidden: false }, columnsOption);
    }

    installColumnsTitleOption();

    // ===== 表脚函数容错（包装 / 拆包）=====
    //
    // hiprint 只对 eval("footerFormatter=" + 文本) 做了保护（hiprint.bundle.js:1707），
    // 但**调用**这个函数时没有 try（createTableFooter 直接 p(options, rows, data)，bundle:1592）
    // —— 表脚函数一抛错，整张表渲染中断、表格从画布上消失。
    //
    // 做法：模板里存**包装后的文本**（hiprint eval 出来就是带 try 的安全函数，出错只 warn 并返回空），
    // 面板 textarea 里显示/编辑的仍是**用户原文**（靠标记里的 JSON 字符串还原），往返稳定、不会套娃。
    var FOOTER_WRAP_BEGIN = '/*ea-footer-wrap*/';
    var FOOTER_WRAP_END = '/*ea-footer-wrap-end*/';
    var FOOTER_SRC_MARKER = 'var src = ';

    // 把“函数表达式”文本包成带 try 的安全版本（幂等：已包装的原样返回）
    function wrapFooterFunction(text) {
        if (typeof text !== 'string' || text === '' || isWrappedFooterFunction(text)) {
            return text;
        }

        return FOOTER_WRAP_BEGIN
            + '(function(){'
            + ' var src = ' + JSON.stringify(text) + ';'
            + ' var inner = eval("(" + src + ")");'
            + ' return function(options, rows, data){'
            + ' try { return inner.call(this, options, rows, data); }'
            + ' catch (e) { console.warn("[ea-print] 表脚函数执行失败（已忽略）：", e); return ""; }'
            + ' };'
            + ' })()'
            + FOOTER_WRAP_END;
    }

    function isWrappedFooterFunction(text) {
        return typeof text === 'string' && text.indexOf(FOOTER_WRAP_BEGIN) >= 0;
    }

    // 取出包装里的用户原文（没包装的原样返回）
    function unwrapFooterFunction(text) {
        if (!isWrappedFooterFunction(text)) {
            return text;
        }

        var begin = text.indexOf(FOOTER_WRAP_BEGIN) + FOOTER_WRAP_BEGIN.length;
        var end = text.lastIndexOf(FOOTER_WRAP_END);
        if (end <= begin) {
            return text;
        }

        var body = text.slice(begin, end);
        var at = body.indexOf(FOOTER_SRC_MARKER);
        if (at < 0) {
            return text;
        }

        // 手工扫过 JSON 字符串字面量（正确处理 \" 与 \\），再用 JSON.parse 还原原文
        var start = at + FOOTER_SRC_MARKER.length;
        var scan = start + 1;
        while (scan < body.length) {
            var ch = body.charAt(scan);
            if (ch === '\\') {
                scan += 2;
                continue;
            }
            if (ch === '"') {
                break;
            }
            scan += 1;
        }

        try {
            return JSON.parse(body.slice(start, scan + 1));
        }
        catch (error) {
            return text;
        }
    }

    // ===== 表格的「图片列」=====
    //
    // 需求：列的值就是图片地址（数据里该字段存 URL），希望这一列按图片显示。
    // 机制（均在源码里核对过）：
    //   · 单元格内容用 r.html(p) 写入（bundle:1626）⇒ formatter 返回值里的 <img> 会被真正渲染；
    //   · 列的取值走 TableExcelHelper.getColumnFormatter(column)（bundle:1730-1740）：有 formatter 用它，
    //     否则用原始值；column.formatter 可以是**函数对象**（不落库），column.formatter2 是字符串（内部 eval）；
    //   · 列属性面板本来就渲染在右侧面板（buildSetting 把 customOptionsInput 追加进 settingContainer，
    //     bundle:7190-7194），列属性项的写回规则是 column[item.name] = item.getValue()（bundle:3866-3869），
    //     而 setValue(value, options) 的第二个参数**就是列对象**（bundle:7213）。
    // 因此：用「列类型」下拉记录这一列怎么渲染，状态存在列自身的 formatter2 上
    // （它是 TableColumn 白名单字段，保存与重新加载都不会丢；而列上的自定义键会被丢弃，
    //   这正是最初“勾选保存后重新加载又没勾上”的原因）。
    // 面板内部键：列对象上的临时属性。注意 hiprint 的列对象只保留白名单字段（bundle:1548），
    // 这个键不会被保存/还原，真正承载“列类型”的是列的 formatter2（见下）。
    var COLUMN_TYPE_ITEM = 'eaColumnType';

    // 列类型：默认（值当文本） / 图片（值当图片地址）
    var COLUMN_TYPE_DEFAULT = 'default';
    var COLUMN_TYPE_IMAGE = 'image';

    // 「列类型=图片」时写入列的 formatter2。
    // 为什么用它：列对象只保留白名单字段（bundle:1548 里 formatter2 在列内），
    // 而渲染列时 hiprint 会 eval("formatter=" + column.formatter2)（bundle:1732-1733），
    // 于是这段函数文本既能落库、又会在设计态与打印态都被还原成图片渲染。
    var IMAGE_COLUMN_FORMATTER_TEXT =
        'function(value,row,index,options){ return value ? \'<img style="max-width:100%;max-height:100%;" src="\' + value + \'"/>\' : \'\'; }';

    // 当前列的 formatter2 是否就是我们写的那段（用于回显，以及“切回默认”时的安全清除）
    function isImageColumnFormatter(text) {
        return typeof text === 'string' && text === IMAGE_COLUMN_FORMATTER_TEXT;
    }

    // 应用列类型：图片 → 写 formatter2；默认 → 仅当是我们写的才清空（用户手写的格式化函数不动）
    function applyColumnType(column, type) {
        if (!column) {
            return;
        }

        if (type === COLUMN_TYPE_IMAGE) {
            column.formatter2 = IMAGE_COLUMN_FORMATTER_TEXT;
            return;
        }

        if (isImageColumnFormatter(column.formatter2)) {
            column.formatter2 = undefined;
        }
    }

    // 列属性里的「列类型」项（下拉：默认 / 图片）
    //
    // 说明：列属性项只有 setValue / getValue 两个时机，而 hiprint 会把项的值回写到
    // column[item.name]（bundle:3866-3869）——那个自定义键在 TableColumn 构造时会被丢弃，
    // 所以真正的落库动作放在 getValue（提交那一刻）里，由我们写进 formatter2。
    var columnTypeOptionItem = {
        name: COLUMN_TYPE_ITEM,

        createTarget: function () {
            this.target = global.jQuery(
                '<div class="hiprint-option-item hiprint-option-item-row">' +
                '<div class="hiprint-option-item-label">列类型</div>' +
                '<div class="hiprint-option-item-field">' +
                '<select class="auto-submit">' +
                '<option value="' + COLUMN_TYPE_DEFAULT + '">默认</option>' +
                '<option value="' + COLUMN_TYPE_IMAGE + '">图片</option>' +
                '</select>' +
                '</div>' +
                '</div>');
            return this.target;
        },

        // 渲染面板时记住当前列，并从 formatter2 反推该显示哪一种（保存后重新加载能正确回显）
        setValue: function (value, options) {
            this.column = options;

            var isImage = isImageColumnFormatter(options && options.formatter2);
            if (this.target) {
                this.target.find('select').val(isImage ? COLUMN_TYPE_IMAGE : COLUMN_TYPE_DEFAULT);
            }
        },

        // 提交那一刻：读下拉当前值 → 写入/清除 formatter2；返回类型串
        //（它会被写到无用的 column.eaColumnType 上，真正生效的是 formatter2）
        getValue: function () {
            var type = this.target ? (this.target.find('select').val() || COLUMN_TYPE_DEFAULT) : COLUMN_TYPE_DEFAULT;
            applyColumnType(this.column, type);
            return type;
        },

        destroy: function () {
            this.target.remove();
        }
    };

    // 注册「列类型」列属性项（与 zIndex 同一套挂载机制：两页共用，必须在 hiprint 首次使用之前）
    function installColumnTypeOption() {
        var config = global.HIPRINT_CONFIG;
        if (!config) {
            return;
        }

        config.optionItems = config.optionItems || [];
        if (config.optionItems.indexOf(columnTypeOptionItem) < 0) {
            config.optionItems.push(columnTypeOptionItem);
        }

        var section = config.tableColumn;
        if (!section || !Array.isArray(section.supportOptions)) {
            // 没有 tableColumn 默认配置：不动它（配置是浅合并，制造空数组会顶掉默认项）
            return;
        }

        var exists = section.supportOptions.some(function (option) {
            return option && option.name === COLUMN_TYPE_ITEM;
        });
        if (!exists) {
            section.supportOptions.push({ name: COLUMN_TYPE_ITEM, hidden: false });
        }
    }

    installColumnTypeOption();

    // 元素类型模块名（设计页与打印页必须一致，tid 前缀即它）
    var MODULE_NAME = 'eaField';

    // 明细（从表）元素的 tid 前缀：eaField.detail.<从表名>
    var DETAIL_TID_PREFIX = MODULE_NAME + '.detail.';

    // 基础元素（文本/长文/图片/HTML 文本/表格/线/矩形/椭圆）的标识后缀。
    // 它们是**固定名单**，与字段元素（eaField.<字段名>）靠**精确匹配**区分：
    // 若改用“eaField.base”前缀判断，字段名恰好以 base 开头时（如 BasePrice）会被误判成基础元素、
    // 丢掉数据源绑定（打印时按 title/options 取值），所以这里必须按名单来。
    // 注意：新增基础元素类型时必须同步加进这份名单，否则它会被当成字段元素、反查出假字段名。
    var BASE_ELEMENT_NAMES = ['baseText', 'baseLongText', 'baseImage', 'baseHtml', 'baseTable',
        'baseHline', 'baseVline', 'baseRect', 'baseOval'];

    // 基础元素的 tid 集合（元素类型定义与判定共用同一份名单，避免两处不一致）
    var BASE_TIDS = BASE_ELEMENT_NAMES.reduce(function (result, name) {
        result[MODULE_NAME + '.' + name] = true;
        return result;
    }, {});

    // 字段元素的 tid 前缀：eaField.<字段名>
    function buildFieldTid(field) {
        return MODULE_NAME + '.' + field;
    }

    // 基础元素的 tid
    function baseTid(name) {
        return MODULE_NAME + '.' + name;
    }

    // 是否基础元素（与字段无关的版式元素）
    function isBaseElementTid(tid) {
        return typeof tid === 'string' && BASE_TIDS[tid] === true;
    }

    // 该字段名是否为基础元素名：历史上基础元素曾被误写入 options.field（值就是 baseImage 这类元素名），
    // 清理这种残留时用它判断，避免误删用户在下拉里合法选择的字段（如把图片元素绑到“照片”）
    function isBaseElementName(name) {
        return typeof name === 'string' && BASE_ELEMENT_NAMES.indexOf(name) >= 0;
    }

    // 从 tid 反查“数据源字段名”（打印数据里取值用的键）：
    // 字段元素 → 字段名；明细元素 → 从表名；基础元素（与字段无关）返回空。
    //
    // 注意：基础元素的 tid 形如 eaField.baseImage，如果只砍掉 “eaField.” 前缀就会得到
    // “baseImage” 这个假字段名，被设计期那个只读的“字段名”项回写进 options.field，
    // 于是静态文本/图片在打印时改为按数据取值（取不到 → 变空）。所以必须先把基础元素排除。
    function resolveFieldByTid(tid) {
        if (typeof tid !== 'string') {
            return '';
        }

        if (isBaseElementTid(tid)) {
            return '';
        }

        if (tid.indexOf(DETAIL_TID_PREFIX) === 0) {
            return tid.substring(DETAIL_TID_PREFIX.length);
        }

        var prefix = MODULE_NAME + '.';
        return tid.indexOf(prefix) === 0 ? tid.substring(prefix.length) : '';
    }

    // 基础元素类型（与字段无关的版式元素）
    function buildBaseElementTypes(fields) {
        // 表格默认列：取前几个字段，用户可再改
        var defaultColumns = (fields || []).slice(0, 3).map(function (item) {
            return { title: item.title, field: item.field, width: 100 };
        });
        if (defaultColumns.length === 0) {
            defaultColumns = [{ title: '列', field: 'field', width: 100 }];
        }

        // tid 一律用 baseTid(...)：BASE_ELEMENT_NAMES 是「定义」与「判定」共用的唯一来源
        return new global.hiprint.PrintElementTypeGroup('元素', [
            { tid: baseTid('baseText'), title: '文本', type: 'text', options: { width: 100, height: 20 } },
            { tid: baseTid('baseLongText'), title: '长文', type: 'longText', options: { width: 200, height: 60 } },
            { tid: baseTid('baseImage'), title: '图片', type: 'image', options: { width: 60, height: 60 } },
            // HTML：内容用「HTML内容」项写（或「格式化函数」返回 HTML）；绑字段后 formatter 的第一个参数 data 即字段值
            { tid: baseTid('baseHtml'), title: 'HTML', type: 'html', options: { width: 200, height: 60 } },
            { tid: baseTid('baseTable'), title: '表格', type: 'table', columns: [defaultColumns], options: { width: 300 } },
            { tid: baseTid('baseHline'), title: '横线', type: 'hline' },
            { tid: baseTid('baseVline'), title: '竖线', type: 'vline' },
            { tid: baseTid('baseRect'), title: '矩形', type: 'rect' },
            { tid: baseTid('baseOval'), title: '椭圆', type: 'oval', options: { width: 90, height: 90 } }
        ]);
    }

    // 字段元素类型：拖出即绑定该字段（字段名 = 平台字段名 Bfield.Name，编码在 tid 里）。
    //
    // 注意三点：
    // 1) **不要**给元素类型加 options（例如 options.field）——元素类型上的 options 会参与
    //    hiprint 创建元素时的状态构造，干扰拖拽位置（表现为新拖的元素丢掉 left/top、堆到页面顶部）；
    // 2) **不要**给元素类型加 field——hiprint 的 filterOptionItems 在元素类型带 field 时会把
    //    “字段名”属性项整项过滤掉，设计器右侧就看不到这个字段（见 ea-print-hiprint-config.js：
    //    只读的“字段名”项按 tid 反查显示）；
    // 3) **不要**给元素类型加 data——它是设计态的示例值：刚拖出来的元素还没有 options.field，
    //    取不到示例值、只显示标题；保存刷新后元素带上了 field，示例值就会被当成数据一起渲染，
    //    界面上变成“标题：标题”。不设示例值，两种状态都只显示标题，保持一致。
    function buildFieldElementTypes(fields) {
        var groups = [];
        var ownFields = [];
        var joinGroups = [];
        var joinIndex = {};

        (fields || []).forEach(function (item) {
            var elementType = {
                tid: buildFieldTid(item.field),
                title: item.title,
                // 图片/文件字段（后端标记 image，平台语义即 IImageBfield）：做成图片元素，
                // 拖出来就按图片渲染（值 = 文件获取地址）；其余字段仍是文本元素
                type: item.image ? 'image' : 'text'
            };

            if (!item.join) {
                ownFields.push(elementType);
                return;
            }

            // 不发散关联（如订单客户的电话）：单列成一组（分区显示），field 已带 join 前缀
            var group = joinIndex[item.join];
            if (!group) {
                group = { joinTitle: item.joinTitle || item.join, items: [] };
                joinIndex[item.join] = group;
                joinGroups.push({ order: item.join, group: group });
            }

            group.items.push(elementType);
        });

        if (ownFields.length > 0) {
            groups.push(new global.hiprint.PrintElementTypeGroup('字段', ownFields));
        }

        joinGroups.forEach(function (entry) {
            groups.push(new global.hiprint.PrintElementTypeGroup(entry.group.joinTitle, entry.group.items));
        });

        return groups;
    }

    // 明细（从表）元素类型：拖出即绑定该子表的明细数组，用 **table** + 元素类型上的列编辑开关。
    //
    // 别用 tableCustom（hiprint 的“自定义表格”）：它的 supportOptions 里**没有 columns 项**
    // （也没有 styler / footerFormatter），而 demo2 那种“右侧列清单 + 样式函数”正是靠这些项渲染的
    // —— 属性面板严格按 supportOptions 逐项渲染，用 tableCustom 列清单永远不会出现。
    // table 的 supportOptions 含 columns / styler / footerFormatter / gridColumnsFooterFormatter，
    // 因此表现与 demo2 的表格一致：
    //   · 右侧「列」清单：复选框勾选 = 显示/隐藏列；拖动列标题 = 调整顺序（候选列 = 下面的 columns）；
    //   · 点表头 → 弹出「XX-列属性」（标题 / 单元格左右对齐 / 上下对齐 / 内边距 / 格式化函数等）；
    //   · 「字段名」项因为给了 fields 而渲染成**下拉选择**（从表字段）。
    // 代价：table 的“表头右键插入/删除列”是关着的（hiprint 硬编码 false），但列清单的勾选
    // 已经覆盖了增删列的诉求 —— 候选列就是下面 columns 给出的该从表**全部字段**。
    //
    // 元素类型同样不加 options/field/data（理由见上）：
    //   - 数据源字段由设计页保存时按 tid 补进 options.field（= 从表名，即打印数据里明细数组的键）；
    //   - 列定义（含勾选与顺序）存在元素的 options.columns 里：hiprint 的模板 JSON 只存 {tid, options}，
    //     元素类型回查只给 {title, type}（丢 columns），列不能靠元素类型还原。
    // 所以这里的 columns 只是**拖出时的初始列**（该从表的全部字段）：它同时是列清单的候选集，
    // 用户取消勾选的列会从 options.columns 移除、但仍留在元素类型里，可以随时勾回来。
    // fields 是「字段名」下拉的候选（从表字段），避免手输字段名出错。
    function buildDetailElementTypes(details) {
        return new global.hiprint.PrintElementTypeGroup('明细', (details || []).map(function (item) {
            // 数据源字段 = join 片段（如 -Parent(SalesOrderLine)），与打印数据的明细数组键一致；
            // 早先用的是从表名，现在以 join 为准（同一张表可能被多个关联引用）
            var dataField = item.field || item.entityName;

            return {
                tid: DETAIL_TID_PREFIX + dataField,
                // 显示名用从表显示名（如 -#details 取不到时退回 join 片段）
                title: item.title || item.join || item.entityName,
                // 数据源字段 = join 片段（与打印数据的明细数组键一致）
                field: dataField,
                type: 'table',
                // —— 表格列的编辑能力：都必须写在**元素类型**上 ——
                // （hiprint 渲染时读的是 printElementType.*；模板 JSON 只存 {tid, options}，不会覆盖它们）
                // editable 是右侧「列」项出现的前提：hiprint 的 TablePrintElement.filterOptionItems
                // 只在 `editable && 单行表头` 时保留 name == 'columns' 这一项，否则整项被过滤掉。
                editable: true,
                // 「列」项里的勾选（显示/隐藏列）与拖动排序：hiprint 的 columns 选项项读这两个开关
                columnDisplayEditable: true,
                columnDisplayIndexEditable: true,
                // 列标题可编辑、列宽可拖、列对齐可编辑（选中列时的“单元格对齐方式”等列属性）
                columnTitleEditable: true,
                columnResizable: true,
                columnAlignEditable: true,
                // 「字段名」下拉的候选（hiprint 取 printElementType.fields，项形如 {field, text}）
                fields: buildDetailFields(item),
                columns: [buildDetailColumns(item)]
            };
        }));
    }

    // 明细「字段名」下拉的候选字段
    function buildDetailFields(detail) {
        return (detail && detail.columns ? detail.columns : []).map(function (column) {
            return { field: column.field, text: column.title };
        });
    }

    // 明细表格的列（二维写法：一行表头）
    function buildDetailColumns(detail) {
        var columns = (detail && detail.columns ? detail.columns : []).map(function (column) {
            // 跨关联取来的列（field 形如 +Material.Std）在列清单里容易与本表同名字段混淆：
            // title 保持纯字段名（画布表头、列属性都用它），另给 descTitle 带关联后缀
            //（hiprint 的「列」清单优先取 descTitle，见 hiprint.bundle.js 的 columns 项渲染）。
            var field = column.field || '';
            var dot = field.lastIndexOf('.');
            var joinTag = dot > 0 ? '（' + field.substring(0, dot) + '）' : '';

            return {
                title: column.title,
                descTitle: joinTag ? String(column.title) + joinTag : column.title,
                field: column.field,
                width: 100
            };
        });
        if (columns.length === 0) {
            columns = [{ title: '列', field: 'field', width: 100 }];
        }
        return columns;
    }

    // 可读字段清单（来自打印操作的 fieldsUrl）：设计期给「元素」分组里的图片/文本等
    // 提供“可选字段”下拉的候选；由 createProvider 在注册元素类型时一并记下。
    var fieldItems = [];

    function setFieldItems(fields) {
        fieldItems = (fields || []).slice();
    }

    function getFieldItems() {
        return fieldItems;
    }

    // 基础元素里**能绑字段**的那几个（图片/文本/长文/表格/HTML）——与 BASE_ELEMENT_NAMES 同源，
    // 避免“哪些元素名单”与“能绑字段的元素”两处不一致。
    // 线/矩形/椭圆等与字段无关，仍然不显示「字段名」项。
    // HTML：绑了字段后，「格式化函数」的第一个参数 data 就是该字段值
    //（getField/getData 见 bundle:1105-1106、1247-1248；渲染时传入见 6230-6235）。
    var BINDABLE_BASE_NAMES = ['baseText', 'baseLongText', 'baseImage', 'baseTable', 'baseHtml'];

    var BINDABLE_BASE_TIDS = BINDABLE_BASE_NAMES.reduce(function (result, name) {
        result[MODULE_NAME + '.' + name] = true;
        return result;
    }, {});

    // 该基础元素是否允许绑定字段
    function isFieldBindableBaseTid(tid) {
        return typeof tid === 'string' && BINDABLE_BASE_TIDS[tid] === true;
    }

    // hiprint 的 provider 约定：providers 里必须是「带 addElementTypes(context) 的对象」
    // （hiprint 内部直接 provider.addElementTypes(instance)，不会替你实例化工厂函数）
    function createProvider(fields, details) {
        return {
            addElementTypes: function (context) {
                // 双保险：若本文件加载时页面还没引入 hiprint 的默认配置，
                // 这里（hiprint.init 时）再挂一次「层级」与「列类型」项（幂等）
                installZIndexOption();
                installColumnTypeOption();
                installColumnsTitleOption();

                // 记下可读字段清单：设计期「字段名」下拉（可绑字段的基础元素）要用
                setFieldItems(fields);

                var groups = [buildBaseElementTypes(fields)]
                    .concat(buildFieldElementTypes(fields));
                // 没有明细时不注册空分组（避免在设计器里出现一个空的分组标题）
                if (details && details.length > 0) {
                    groups.push(buildDetailElementTypes(details));
                }
                context.addPrintElementTypes(MODULE_NAME, groups);
            }
        };
    }

    global.EaPrintElementTypes = {
        MODULE_NAME: MODULE_NAME,
        DETAIL_TID_PREFIX: DETAIL_TID_PREFIX,
        buildFieldTid: buildFieldTid,
        // 供设计期配置（「字段名」项）与 ea-print-api.js（清理旧模板里的假字段）复用
        isBaseElementTid: isBaseElementTid,
        // 字段名是否为基础元素名（baseText/baseImage…）——识别历史上被误写进 options.field 的残留
        isBaseElementName: isBaseElementName,
        // 「字段名」项用：哪些基础元素可以绑字段（图片/文本/长文/表格），以及可选字段清单
        isFieldBindableBaseTid: isFieldBindableBaseTid,
        getFieldItems: getFieldItems,
        // 设计期「层级」「位置固定」项共用的元素类型名单（它们按它挂 supportOptions）
        Z_INDEX_TYPES: Z_INDEX_TYPES,
        // 「位置固定」项名与应用锁定（项定义在 ea-print-hiprint-config.js，设计页按选项应用）
        POSITION_FIXED_ITEM: POSITION_FIXED_ITEM,
        applyPositionFixed: applyPositionFixed,
        applyPositionFixedByOptions: applyPositionFixedByOptions,
        // 表脚函数容错：包装 / 拆包（ea-print-api.js 与 ea-print-hiprint-config.js 共用）
        wrapFooterFunction: wrapFooterFunction,
        unwrapFooterFunction: unwrapFooterFunction,
        isWrappedFooterFunction: isWrappedFooterFunction,
        resolveFieldByTid: resolveFieldByTid,
        createProvider: createProvider
    };
})(window);
