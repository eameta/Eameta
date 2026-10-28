// 打印前端与平台的接口层：静态页只依赖本文件访问平台 API。
//
// 页面地址参数（由平台在打开页面时注入，页面不硬编码任何 API 路径）：
//   设计页：
//     t            : 打印模板标识
//     fieldsUrl    : 取字段元数据的 API 地址
//     templateUrl  : 取模板 JSON 的 API 地址
//     saveUrl      : 保存模板 JSON 的 API 地址
//   打印页（按打印操作打开，页面内切换模板）：
//     op           : 打印操作标识
//     templatesUrl : 取该操作下模板清单的 API 地址（清单里每个模板自带 dataUrl）
//     dataUrl      : 取打印数据的 API 地址（清单缺失时的兜底：按该地址直接取数）
//     dk / keys    : 数据标识（打印页自行回传给接口，见 ea-print-print.js）
//
// 平台 API 的返回体统一为 { data, errId, errMsg, errDetail }（见平台 AbstractApiHandler）。
(function (global) {
    'use strict';

    // 解析页面地址参数
    function params() {
        var result = {};
        var query = global.location.search.replace(/^\?/, '');
        if (!query) {
            return result;
        }

        query.split('&').forEach(function (pair) {
            if (!pair) {
                return;
            }
            var index = pair.indexOf('=');
            var name = index < 0 ? pair : pair.substring(0, index);
            var value = index < 0 ? '' : pair.substring(index + 1);
            try {
                result[decodeURIComponent(name)] = decodeURIComponent(value.replace(/\+/g, ' '));
            }
            catch (e) {
                result[name] = value;
            }
        });
        return result;
    }

    // 在页面顶部显示可见提示（静态页没有平台的消息区，出错时必须自己给出线索）
    function showMessage(text, isError) {
        var id = 'ea-print-message';
        var element = global.document.getElementById(id);
        if (!element) {
            element = global.document.createElement('div');
            element.id = id;
            element.setAttribute('style', 'padding:10px 16px;font-family:sans-serif;border-bottom:1px solid #eee;');
            global.document.body.insertBefore(element, global.document.body.firstChild);
        }
        element.textContent = text;
        element.style.color = isError ? '#a00' : '#333';
    }

    // 取平台 API 返回体里的错误信息（字段名大小写不敏感地取）
    function errorMessage(response, body) {
        if (body) {
            var message = body.errMsg || body.ErrMsg || body.errDetail || body.ErrDetail;
            if (message) {
                return message;
            }
        }
        return 'HTTP ' + response.status;
    }

    function request(url, options) {
        options = options || {};
        options.credentials = 'same-origin';

        return global.fetch(url, options).then(function (response) {
            return response.text().then(function (text) {
                var body = null;
                try {
                    body = text ? JSON.parse(text) : null;
                }
                catch (e) {
                    body = null;
                }

                if (!response.ok) {
                    throw new Error(errorMessage(response, body));
                }
                if (!body) {
                    throw new Error('服务端返回了非预期的内容。');
                }

                var message = body.errMsg || body.ErrMsg;
                if (message) {
                    throw new Error(message);
                }
                return body.data !== undefined ? body.data : body.Data;
            });
        });
    }

    // 模板载荷里 hiprint 会参与算术的属性（打印渲染用它们累加纸张位置）。
    // 注意：设计器从 HTML 量取尺寸时会写成数字字符串（如 "9.75"），
    // 而 hiprint 计算下一个元素位置时用的是 `上一个 top + height`——
    // 字符串会退化成拼接（"127.989.75"），导致后续元素的 top 变成无效值被浏览器丢弃，
    // 表现为元素跑到纸张顶部。所以设计器保存前与打印页渲染前都要规范化一次。
    var NUMERIC_OPTION_NAMES = ['left', 'top', 'width', 'height'];

    function isNumericText(value) {
        return typeof value === 'string' && value.trim() !== '' && isFinite(Number(value));
    }

    // 是否基础元素（与字段无关的版式元素）：判定只用 ea-print-hiprint-fields.js 里那份固定名单。
    // 拿不到那份判定时不作清理 —— 宁可漏清一个旧模板里的假字段，也不能把名字以 base 开头的
    // 正常字段（如 BasePrice）误判成基础元素、删掉它的数据源绑定。
    function isBaseElementTid(tid) {
        return !!(global.EaPrintElementTypes
            && typeof global.EaPrintElementTypes.isBaseElementTid === 'function'
            && global.EaPrintElementTypes.isBaseElementTid(tid));
    }

    // 该字段名是否为基础元素名（baseText/baseImage…）：用来识别历史上被误写进 options.field 的残留
    function isBaseElementName(name) {
        return !!(name
            && global.EaPrintElementTypes
            && typeof global.EaPrintElementTypes.isBaseElementName === 'function'
            && global.EaPrintElementTypes.isBaseElementName(name));
    }

    // 表脚函数的容错包装（包装/拆包的实现在 ea-print-hiprint-fields.js，幂等）
    function wrapFooterFunction(text) {
        return (global.EaPrintElementTypes
            && typeof global.EaPrintElementTypes.wrapFooterFunction === 'function')
            ? global.EaPrintElementTypes.wrapFooterFunction(text)
            : text;
    }

    // 规范化模板 JSON 中元素的 left/top/width/height（只碰这四个属性，避免误改标题等文本）
    function normalizeTemplate(json) {
        if (!json || !Array.isArray(json.panels)) {
            return json;
        }

        json.panels.forEach(function (panel) {
            if (!panel || !Array.isArray(panel.printElements)) {
                return;
            }

            panel.printElements.forEach(function (element) {
                var options = element && element.options;
                if (!options) {
                    return;
                }

                // 基础元素（文本/图片/线…）曾被误写入 options.field，写入的是**元素名**（baseText/baseImage…，
                // 来源见 ea-print-hiprint-config.js）：它会盖掉静态内容（图片按 field 取值 → 取不到 → src 空，
                // 文本同理），这里只清掉这种“字段名恰好就是基础元素名”的残留。
                // 不能按 isBaseElementTid 一刀切：图片/文本等基础元素可以用「字段名」下拉绑定平台字段
                //（例如把图片元素绑到“照片”），那种合法绑定必须保留，否则加载与打印时都会丢字段。
                if (element.tid && isBaseElementTid(element.tid) && isBaseElementName(options.field)) {
                    delete options.field;
                }

                // 表格的「图片列」（列类型=图片）由列自身的 formatter2 承载（见 ea-print-hiprint-fields.js）：
                // hiprint 渲染列时会自行 eval formatter2，这里不需要再注入任何东西

                // 表脚函数容错：hiprint 只对 eval 做了保护，**调用** footerFormatter 时没有 try
                //（createTableFooter 直接调用，bundle:1592）—— 函数一抛错，整张表渲染中断、
                // 表格从画布上消失。这里把它的函数文本包一层 try（幂等），于是表脚出错最多是
                // 没有合计行、不会再影响表格本身；旧的、未包装的模板也会在打开时被自动包上。
                if (options.footerFormatter) {
                    options.footerFormatter = wrapFooterFunction(options.footerFormatter);
                }

                // HTML文本的「HTML内容」项早期用了自定义键名（值写进 options.eaHtmlContent，
                // 而 html 元素渲染读的是 options.content，bundle:6243-6246）——这里做一次幂等迁移：
                // 仅在 content 为空时搬过去，无论是否迁移都删掉旧键（下次保存即落成 content）。
                if (!options.content && options.eaHtmlContent) {
                    options.content = options.eaHtmlContent;
                }

                delete options.eaHtmlContent;

                NUMERIC_OPTION_NAMES.forEach(function (name) {
                    if (isNumericText(options[name])) {
                        options[name] = Number(options[name]);
                    }
                });
            });
        });

        return json;
    }

    global.EaPrint = {
        params: params,

        // 规范化模板载荷里的位置/尺寸类型（打印与保存前各调用一次）
        normalizeTemplate: normalizeTemplate,

        // 取数据（GET）
        get: function (url) {
            return request(url, { headers: { 'Accept': 'application/json' } });
        },

        // 提交表单（POST，用于把设计结果回传给平台保存）
        postForm: function (url, form) {
            var body = [];
            Object.keys(form).forEach(function (name) {
                body.push(encodeURIComponent(name) + '=' + encodeURIComponent(form[name]));
            });
            return request(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded;charset=UTF-8',
                    'Accept': 'application/json'
                },
                body: body.join('&')
            });
        },

        message: showMessage,
        error: function (text) {
            showMessage(text, true);
        }
    };
})(window);
