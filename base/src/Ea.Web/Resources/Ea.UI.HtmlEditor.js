/**

@class $.htmlEditor
*/
(function ($) {

    $.fn.htmlEditor = function (options) {

        options = options || {};

        // 创建Html编辑
        function create(editor) {
            //
            var toolbar = editor.children('.htmleditor-toolbar'),
                editContainer = editor.children('.htmleditor-edit'),
                textarea = editContainer.find('textarea');

            // 创建用于编辑的iframe
            var iframe = $('<iframe frameborder="0" width="100%" />').appendTo(editContainer);
            var iframeElement = iframe.get(0),
                iframeDocument = iframeElement.contentDocument || iframeElement.contentWindow.document;
            iframeDocument.designMode = "on";
            iframeDocument.open();
            iframeDocument.write(buildInitHtml());
            iframeDocument.close();

            // 赋值
            iframeElement.contentWindow.onblur = function () { textarea.val(simplifyHtml(iframeDocument.body.innerHTML)); };

            var context = {
                editor: editor,
                toolbar: toolbar,
                edit: editContainer,
                iframe: iframe,
                iframeElement: iframeElement,
                iframeDocument: iframeDocument,
                textarea: textarea,
                mode: options.InitialMode || 'Html'
            };

            // 填充工具栏
            fillToolbar(context);

            // 初始模式切换
            if (context.mode === 'Source') toSourceMode(context);
            else toHtmlMode(context);

            // 调整编辑区的初始高度
            var editHeight = editor.height() - toolbar.outerHeight() - (editContainer.outerHeight() - editContainer.height());
            iframe.height(editHeight);
            textarea.height(editHeight);

            $(window).resize(function () {
                setFullscreen(context, !!context.fullscreen);
            });
        }

        // 根据配置构建出编辑页面的初始HTML
        function buildInitHtml() {
            var builder = [];
            builder.push('<!doctype html><html><head>');

            if (options.styleSheets) {
                $.each(options.styleSheets, function (i, src) {
                    builder.push('<link href="');
                    builder.push(src);
                    builder.push('" rel="stylesheet" />');
                });
            }

            builder.push('</head><body>\n</body></html>');
            return builder.join('');
        }

        // 切换为Source模式
        function toSourceMode(context) {
            context.textarea.val(simplifyHtml(context.iframeDocument.body.innerHTML));
            context.textarea.show();
            context.iframe.hide();
            context.mode = 'Source';
        }

        // 切换为HTML编辑模式
        function toHtmlMode(context) {
            context.iframeDocument.body.innerHTML = simplifyHtml(context.textarea.val());
            context.iframe.show();
            context.textarea.hide();
            context.mode = 'Html';
        }

        // 执行格式化命令
        function format(context, command, arg) {
            // 修正firefox对背景色处理的bug
            if ('backcolor' === command)
                command = ! +'\v1' ? 'backcolor' : 'hilitecolor';

            try {
                context.iframe.focus();
                context.iframeDocument.execCommand(command, false, arg);
            } catch (e) {
            }
        }

        // 插入HTML
        function insertHtml(context, html) {
            context.iframeElement.contentWindow.focus();

            if (! +"\v1") {
                // IE方式
                context.iframeDocument.selection.createRange().pasteHTML(html);
            } else {
                var selection = context.iframeElement.contentWindow.getSelection();
                var range;
                if (selection) {
                    range = selection.getRangeAt(0);
                } else {
                    range = iframeDocument.createRange();
                }
                var oFragment = range.createContextualFragment(html),
                    oLastNode = oFragment.lastChild;
                range.insertNode(oFragment);
                range.setEndAfter(oLastNode);
                range.setStartAfter(oLastNode);
                selection.removeAllRanges();
                selection.addRange(range);
            }
        }

        // 插入链接
        function insertHyperlink(context) {
            getHyperlink(context, function (html) {
                insertHtml(context, html);
            });
        }

        // 插入图片
        function insertImage(context) {
            getImage(context, function (url) {
                format(context, "insertimage", url);
            });
        }

        // 插入表格
        function insertTable(context) {
            createTable(context, function (html) {
                insertHtml(context, html);
            });
        }

        /*
        填充工具栏
        */
        function fillToolbar(context) {

            // 加粗
            createFormatButton('bold', null);
            // 斜体
            createFormatButton('italic', null);
            // 下划线
            createFormatButton('underline', null);
            // 清除格式
            createFormatButton('removeformat', null);

            $('<div class="separator" />').appendTo(context.toolbar);

            // 居左
            createFormatButton('justifyleft', null);
            // 居中
            createFormatButton('justifycenter', null);
            // 居右
            createFormatButton('justifyright', null);

            $('<div class="separator" />').appendTo(context.toolbar);

            // 增加缩进
            createFormatButton('indent', null);
            // 减少缩进
            createFormatButton('outdent', null);

            $('<div class="separator" />').appendTo(context.toolbar);

            // 格式化块
            createMenuButton('formatblock', [
                ['标题一', 'h1'],
                ['标题二', 'h2'],
                ['标题三', 'h3'],
                ['标题四', 'h4'],
                ['标题五', 'h5'],
                ['标题六', 'h6'],
                ['段落', 'p']], function (tagName) {
                    format(context, 'formatblock', '<' + tagName + '>');
                });
            // 有序列表
            createFormatButton('insertorderedlist', null);
            // 无序列表
            createFormatButton('insertunorderedlist', null);

            $('<div class="separator" />').appendTo(context.toolbar);

            // 插入链接
            createFormatButton('createlink', insertHyperlink);
            // 插入图片
            createFormatButton('insertimage', insertImage);
            // 插入表格
            createFormatButton('inserttable', insertTable);

            // 切换编辑模式
            $('<div class="tool-button" />')
                .append($('<div/>', {
                    'class': 'tool-button-text',
                    text: context.mode === 'Html' ? '转源码模式' : '转高级模式',
                    click: function () {
                        var $this = $(this);
                        if (context.mode === 'Html') {
                            $this.text('转高级模式');
                            toSourceMode(context);
                        } else {
                            $this.text('转源码模式');
                            toHtmlMode(context);
                        }
                    }
                }))
                .appendTo(context.toolbar);

            // 切换全屏
            $('<div class="tool-button" />')
                .append($('<img>', {
                    src: Ea.$.spaceGif,
                    'class': 'tool-icon tool-icon-fullscreen',
                    border: 0
                }))
                .append($('<div/>', {
                    'class': 'tool-button-text',
                    text: context.fullscreen ? '取消全屏' : '全屏'
                }))
                .click(function () {
                    var $this = $(this),
                        buttonText = $this.find('.tool-button-text');
                    if (context.fullscreen) {
                        buttonText.text('全屏');
                        $this.removeClass('tool-button-active');
                        setFullscreen(context, false);
                    } else {
                        buttonText.text('取消全屏');
                        $this.addClass('tool-button-active');
                        setFullscreen(context, true);
                    }
                })
                .appendTo(context.toolbar);


            // 创建格式化按钮，绑定格式化命令
            function createFormatButton(command, arg) {
                createButton(command).click(function () {
                    if (typeof arg === 'function') arg(context);
                    else format(context, command, arg);
                });
            }

            // 创建带菜单的按钮
            function createMenuButton(command, menuItems, callback) {
                var menus = $('<div/>', {
                    'class': 'tool-button-menus',
                    css: {
                        display: 'none',
                        width: 100
                    },
                    mouseout: function (event) {
                        var offset = menus.offset(),
                            width = menus.width(),
                            height = menus.height();
                        if ((event.pageX - offset.left) >= 0 && (event.pageY - offset.top) >= 0
                            && (offset.left + width - event.pageX) >= 0 && (offset.top + height - event.pageY) >= 0) {
                            return;
                        } else {
                            menus.hide();
                        }
                    }
                }).appendTo(context.toolbar);

                createButton(command).click(function (event) {
                    menus.show().offset({ left: event.pageX - 10, top: event.pageY - 10 });
                });

                // 加入菜单项，并绑定回调事件
                $.each(menuItems, function (i, menuItem) {
                    $('<div/>', {
                        'class': 'tool-button-menu-item',
                        text: menuItem[0],
                        click: function () {
                            callback(menuItem[1]);
                        }
                    }).appendTo(menus);
                });
            }

            // 创建按钮
            function createButton(command) {
                return $('<div/>', {
                    'class': 'tool-button tool-button-' + command
                })
                    .append($('<img>', {
                        src: Ea.$.spaceGif,
                        'class': 'tool-icon tool-icon-' + command,
                        border: 0
                    }))
                    .appendTo(context.toolbar);
            }
        }

        return this.each(function () {
            create($(this));
        });
    };

    ////////////////////////
    // 获取链接，可以直接填入地址，也可以选择系统的一些特殊地址
    function getHyperlink(context, callback) {

        var modal = $('<div class="modal hide"/>');
        var modalDialog = $('<div class="modal-dialog modal-dialog-centered" role="document">').appendTo(modal);
        var modalContent = $('<div class="modal-content">').appendTo(modalDialog);

        // header
        $('<div class="modal-header"/>')
            .append($('<h5/>', { text: '链接' }))
            .append($('<button type="button" class="btn-close" data-bs-dismiss="modal" arial-label="Close"></button>'))
            .appendTo(modalContent);

        // body
        var body = $('<div class="modal-body"/>').appendTo(modalContent),
            tabs = $('<ul class="nav nav-tabs"/>').appendTo(body),
            tabContent = $('<div class="tab-content"/>').appendTo(body),
            handlers = [];

        // 直接链接
        handlers.push((function () {
            var tabId = Ea.uniqueId();
            tabs.append($('<li class="nav-item"/>')
                .append($('<a/>', {
                    'class': 'nav-link active',
                    text: '直接链接',
                    href: '#' + tabId,
                    'data-bs-toggle': 'tab'
                })));
            var tabPane = $('<div class="tab-pane active" id="' + tabId + '"/>').appendTo(tabContent),
                urlInput = $('<input type="text" class="form-control" />');
            tabPane.append($('<label/>').text('链接地址'))
                .append($('<div class="input-container"/>').append(urlInput.val('http://')));

            return function () {
                var url = urlInput.val();
                return '<a href="' + url + '" target="_blank">' + url + '</a>';
            };
        })());

        // footer
        $('<div class="modal-footer"/>')
            .append(
                $('<div class="buttons"/>')
                    .append($('<button/>', {
                        'class': 'btn btn-primary',
                        text: Ea.$$.OK,
                        click: function () {
                            var activeIndex = tabs.find('.nav-link').index(tabs.find('a.active'));
                            callback(handlers[activeIndex]());
                            bootstrap.Modal.getInstance(modal.get(0)).hide();
                        }
                    }))
                    .append($('<button/>', {
                        'class': 'btn btn-secondary ms-2',
                        text: Ea.$$.CANCEL,
                        click: function () {
                            bootstrap.Modal.getInstance(modal.get(0)).hide();
                        }
                    }))
        ).appendTo(modalContent);

        // 启动对话框
        $('main[ea-page]').append(modal);
        bootstrap.Modal.getOrCreateInstance(modal.get(0)).show();
    }

    ///////////////////////////////////////////////////
    // 获取图片，可以直接填入地址、上传或从文件库中选择
    function getImage(context, callback) {

        var modal = $('<div class="modal hide"/>');
        var modalDialog = $('<div class="modal-dialog modal-dialog-centered" role="document">').appendTo(modal);
        var modalContent = $('<div class="modal-content">').appendTo(modalDialog);

        // header
        $('<div class="modal-header"/>')
            .append($('<h5/>', { text: '图片' }))
            .append($('<button type="button" class="btn-close" data-bs-dismiss="modal" arial-label="Close"></button>'))
            .appendTo(modalContent);

        // body
        var body = $('<div class="modal-body"/>').appendTo(modalContent),
            tabs = $('<ul class="nav nav-tabs"/>').appendTo(body),
            tabContent = $('<div class="tab-content"/>').appendTo(body),
            handlers = [];

        // 网络图片
        handlers.push((function () {
            var tabId = Ea.uniqueId();
            tabs.append($('<li class="nav-item"/>')
                .append($('<a/>', {
                    'class': 'nav-link active',
                    text: '网络图片',
                    href: '#' + tabId,
                    'data-bs-toggle': 'tab'
                })));
            var tabPane = $('<div class="tab-pane active" id="' + tabId + '"/>').appendTo(tabContent),
                srcInput = $('<input type="text" class="form-control" />');
            tabPane.append($('<label/>').text('图片地址'))
                .append($('<div class="input-container"/>').append(srcInput.val('http://')));

            return function () { return srcInput.val(); };
        })());

        // footer
        $('<div class="modal-footer"/>')
            .append(
                $('<div class="buttons"/>')
                    .append($('<button/>', {
                        'class': 'btn btn-primary',
                        text: Ea.$$.OK,
                        click: function () {
                            var activeIndex = tabs.find('.nav-link').index(tabs.find('a.active'));
                            callback(handlers[activeIndex]());
                            bootstrap.Modal.getInstance(modal.get(0)).hide();
                        }
                    }))
                    .append($('<button/>', {
                        'class': 'btn btn-secondary ms-2',
                        text: Ea.$$.CANCEL,
                        click: function () {
                            bootstrap.Modal.getInstance(modal.get(0)).hide();
                        }
                    }))
        ).appendTo(modalContent);

        // 启动对话框
        $('main[ea-page]').append(modal);
        bootstrap.Modal.getOrCreateInstance(modal.get(0)).show();
    }

    /////////////////////////////////
    // 创建表格，指定行、列和基本样式
    function createTable(context, callback) {

        var modal = $('<div class="modal hide"/>');
        var modalDialog = $('<div class="modal-dialog modal-dialog-centered" role="document">').appendTo(modal);
        var modalContent = $('<div class="modal-content">').appendTo(modalDialog);

        // header
        $('<div class="modal-header"/>')
            .append($('<h5/>', { text: '创建表格' }))
            .append($('<button type="button" class="btn-close" data-bs-dismiss="modal" arial-label="Close"></button>'))
            .appendTo(modalContent);

        // body
        var body = $('<div class="modal-body"/>').appendTo(modalContent),
            rowsInput = $('<input type="text" class="form-control" style="width:6em" />'),
            colsInput = $('<input type="text" class="form-control" style="width:6em" />'),
            includeHeadCheckBox = $('<input type="checkbox" checked />');
        body.append($('<label/>').text('表格行数'))
            .append(rowsInput.val('3'))
            .append($('<label/>').text('表格列数'))
            .append(colsInput.val('3'))
            .append($('<label class="checkbox"/>').text(' 创建表头').prepend(includeHeadCheckBox));

        // 组装Html
        function buildHtml(rows, cols, includeHead) {
            var builder = [];
            builder.push('<table class="table table-bordered table-sm">');
            // 表头
            if (includeHead) {
                builder.push('<thead><tr>');
                for (var headCol = 0; headCol < cols; headCol++) {
                    builder.push('<td>&nbsp;</td>');
                }
                builder.push('</tr></thead>');
            }

            // 表体
            builder.push('<tbody>');
            for (var row = 0; row < rows; row++) {
                builder.push('<tr>');
                for (var col = 0; col < cols; col++) {
                    builder.push('<td>&nbsp;</td>');
                }
                builder.push('</tr>');
            }
            builder.push('</tbody>');

            builder.push('</tabl>');
            return builder.join('');
        }

        // footer
        $('<div class="modal-footer"/>')
            .append(
                $('<div class="buttons"/>')
                    .append($('<button/>', {
                        'class': 'btn btn-primary',
                        text: Ea.$$.OK,
                        click: function () {
                            var rows = parseInt(rowsInput.val(), 10),
                                cols = parseInt(rowsInput.val(), 10);
                            callback(buildHtml(rows, cols, includeHeadCheckBox.attr('checked')));
                            bootstrap.Modal.getInstance(modal.get(0)).hide();
                        }
                    }))
                    .append($('<button/>', {
                        'class': 'btn btn-secondary ms-2',
                        text: Ea.$$.CANCEL,
                        click: function () {
                            bootstrap.Modal.getInstance(modal.get(0)).hide();
                        }
                    }))
        ).appendTo(modalContent);

        // 启动对话框
        $('main[ea-page]').append(modal);
        new bootstrap.Modal(modal.get(0)).show();
    }

    ////////////////////////
    // 简化HTML
    function simplifyHtml(html) {
        // 替换支持标签的标签为特殊标签，以便区别出所有不支持的标签
        html = html.replace(/<(a|blockquote|br|dd|div|dl|dt|em|h1|h2|h3|h4|h5|h6|i|img|li|ol|p|pre|strong|table|tbody|td|tfoot|thead|tr|ul)(\s*|\s[^>]*)>/ig, '[[[$1$2]]]');
        html = html.replace(/<\/(a|blockquote|dd|div|dl|dt|em|h1|h2|h3|h4|h5|h6|i|img|li|ol|p|pre|strong|table|tbody|td|tfoot|thead|tr|ul)>/ig, '[[[/$1]]]');
        // 清除所有不支持的标签
        // 清除注释
        html = html.replace(/<!--(\n|.)*?-->/ig, '');
        // 清除整个标签，包括内容
        html = html.replace(/<(head|script|style|textarea|button|select|option|iframe)[^>]*>(\n|.)*?<\/\1>/ig, '');
        // 清除所有不支持的标签（仅去掉标签本身，保留内容）
        html = html.replace(/<[^>]*?>/ig, '');
        html = html.replace(/<[^>]*?\/>/ig, '');
        html = html.replace(/<\/[^>]*?>/ig, '');
        // 把之前替换为特殊标签的标签还原为正常标签
        html = html.replace(/[\[]{3}(a|blockquote|br|dd|div|dl|dt|em|h1|h2|h3|h4|h5|h6|i|img|li|ol|p|pre|strong|table|tbody|td|tfoot|thead|tr|ul)(\s*?|\s(\n|.)*?)[\]]{3}/ig, "<$1$2>");
        html = html.replace(/[\[]{3}\/(a|blockquote|dd|div|dl|dt|em|h1|h2|h3|h4|h5|h6|i|img|li|ol|p|pre|strong|table|tbody|td|tfoot|thead|tr|ul)[\]]{3}/ig, "</$1>");
        // 去掉链接属性中的脚本
        html = html.replace(/ href="javascript:[^"]*"/ig, '');
        // 修正Word文档粘贴产生的链接（Chrome有这个问题）
        // Chrome中的链接以文档本地地址开头（file:///开头），也应进行替换处理
        html = html.replace(/ href="file:\/\/\/[^#]*(#[^"]*)"/ig, ' href="$1"');
        // IE中的链接以本页地址开头（http://wwww.domain.com/page.aspx?p1=v1），也应进行替换处理
        html = html.replace(new RegExp(Ea.escapeRegExp(' href="' + window.location.href) + '(#[^"]*)"', 'ig'), ' href="$1"');
        // 去掉不支持的属性
        html = clearProperties(html, 'a', 'class|href|target|name');
        html = clearProperties(html, 'b', 'class');
        html = clearProperties(html, 'blockquote', 'class');
        html = clearProperties(html, 'div', 'class');
        html = clearProperties(html, 'em');
        html = clearProperties(html, 'h1');
        html = clearProperties(html, 'h2');
        html = clearProperties(html, 'h3');
        html = clearProperties(html, 'h4');
        html = clearProperties(html, 'h5');
        html = clearProperties(html, 'h6');
        html = clearProperties(html, 'i');
        html = clearProperties(html, 'img', 'class|src|height|width');
        html = clearProperties(html, 'p');
        html = clearProperties(html, 'td', 'colspan|rowspan');
        html = clearProperties(html, 'tr');
        html = clearProperties(html, 'table', 'class');

        // 删除空标签
        html = html.replace(/<(b|blockquote|div|em|i|p|pre|strong)[^>]*>(\s)*?<\/\1>/ig, "");

        // 清除指定标签多余的属性
        function clearProperties(input, tagName, properties) {
            var regex;
            if (properties) regex = new RegExp('(' + tagName + '(?:\\s+|\\s+[^>]*\\s))(?!' + properties + ')(?:[^\\s]+)=(?:"[^"]*"|\\w+)\\s?', 'ig');
            else regex = new RegExp('(' + tagName + '(?:\\s+|\\s+[^>]*\\s))(?:[^\\s]+)=(?:"[^"]*"|\\w+)\\s?', 'ig');
            var len;
            do {
                len = input.length;
                input = input.replace(regex, "$1");
            } while (len != input.length);
            return input;
        }

        return html;
    }

    /////////////////////
    // 全屏调整
    function setFullscreen(context, fullscreen) {
        if (fullscreen) {
            // 调整前，记录原值
            if (!context.fullscreen) {
                context.fullscreenBackup = {
                    'htmlOverflow': document.documentElement.style.overflow,
                    'bodyOverflow': document.body.style.overflow,
                    'scrollTop': Math.max(document.documentElement.scrollTop, document.body.scrollTop),
                    'textareaHeight': context.textarea.height(),
                    'cssText': context.editor.get(0).style.cssText
                };
            }
            document.documentElement.style.overflow = 'hidden';
            document.body.style.overflow = 'hidden';
            var viewportHeight = $(window).height(),
                viewportWidth = $(window).width(),
                editHeight = viewportHeight - context.toolbar.outerHeight() - (context.edit.outerHeight() - context.edit.height());
            context.iframe.height(editHeight);
            context.textarea.height(editHeight);
            context.editor.css({
                border: 0,
                position: 'fixed',
                left: 0,
                top: 0,
                width: viewportWidth,
                height: viewportHeight,
                'z-index': 1039
            });
            context.fullscreen = true;
        } else {
            // 恢复原值
            var fullscreenBackup = context.fullscreenBackup;
            if (fullscreenBackup) {
                context.editor.get(0).style.cssText = fullscreenBackup.cssText;
                document.documentElement.style.overflow = fullscreenBackup.htmlOverflow;
                document.body.style.overflow = fullscreenBackup.bodyOverflow;
                context.textarea.height(fullscreenBackup.textareaHeight);
                context.iframe.height(fullscreenBackup.textareaHeight);
                window.scrollTo(0, fullscreenBackup.scrollTop);
            }
            context.fullscreen = false;
        }
    }

})(jQuery);