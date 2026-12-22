
$.extend(Ea, {
    // 创建模态窗口，仅供内部使用
    $modal: (function () {
        let modals = {},
            defaultOptions = {
                'onReturn': 'None'
            };

        // 调用模态窗口结果处理函数
        function invokeResultFn(options, result) {
            let fn = options['on' + result];
            switch (fn) {
                case 'None':
                    break;

                case 'RefreshOpener':
                    Ea.pb(options.invoker);
                    break;

                default:
                    if (typeof fn === 'function') fn();
                    else eval(fn);
                    break;
            }
        }

        // 对话框中的页面（含嵌套帧）打开以来是否发生过页面级请求（回发、刷新、跳转等）
        function pageRequested(win) {
            try {
                if (win.Ea && win.Ea.Pages && typeof win.Ea.Pages.hasRequested === 'function' && win.Ea.Pages.hasRequested()) {
                    return true;
                }
            }
            catch (e) {
                // 无法读取（如跨域）时忽略
            }
            try {
                for (let i = 0; i < win.frames.length; i++) {
                    if (pageRequested(win.frames[i])) return true;
                }
            }
            catch (e) {
                // 无法读取（如跨域）时忽略
            }
            return false;
        }

        // 创建对话框请求判定：首次加载不算，二次及以后的加载视为对话框内发生过原生跳转
        function createRequestChecker(iframe) {
            let loadCount = 0;
            return {
                // 登记一次 iframe 加载
                loaded: function () { loadCount++; },
                // 对话框打开以来是否发生过请求（原生跳转或页面级请求）
                isRequested: function () {
                    if (loadCount > 1) return true;
                    try {
                        let win = iframe.get(0).contentWindow;
                        return !!win && pageRequested(win);
                    }
                    catch (e) {
                        return false;
                    }
                }
            };
        }

        let close = function (name, result) {
            let modal = modals[name];
            if (modal) {
                let options = modal.data('modalOptions');

                // 未显式指定结果时，只要对话框中的页面发生过请求（回发、刷新、跳转等），
                // 关闭对话框就等同“回退到尽头再回退”
                if (options && !result && typeof options.isRequested === 'function' && options.isRequested()) {
                    result = 'Return';
                }

                // 容错处理，屏蔽可能的错误
                try {
                    if (modal.attr("ea-is-offcanvas")) {
                        bootstrap.Offcanvas.getInstance(modal.get(0)).hide();
                    } else {
                        bootstrap.Modal.getInstance(modal.get(0)).hide();
                    }
                }
                catch (e) { }

                // 先关闭对话框再执行结果动作，避免结果动作直接刷新页面导致对话框关闭时找不到目标而出错
                // hide后的销毁通过setTimetou延时了155ms,所以这里动作结果也需要延时执行
                if (options && result) {
                    // 已结算返回动作，hidden事件不再重复执行
                    options.returnHandled = true;
                    setTimeout(function () { invokeResultFn(options, result); }, 300);
                }

                // 容错修正机制
                // 恢复body（页面局部刷新机制导致model关闭执行中断，body上的样式没有清理干净，导致主页面无法滚动）
                let thisBody = $(document.body);
                if (thisBody.hasClass('modal-open')) {
                    thisBody.removeClass('modal-open');
                    thisBody.css({ "overflow": "", "padding-right": "" });
                }

                return true;
            } else {
                return false;
            }
        };

        let setTitle = function (name, title) {
            let modal = modals[name];
            if (modal) {
                let options = modal.data('modalOptions');
                options.titleEl.text(title);
            }
        };

        let open = function (invokeWindow, url, size, options) {
            if (size === 'OffcanvasRight' || size === 'OffcanvasBottom' || size === 'OffcanvasLeft' || size === 'OffcanvasTop') {
                Ea.$modal.openOffcanvas(invokeWindow, url, size, options);
                return;
            }

            options = $.extend({}, defaultOptions, options);

            let name = (invokeWindow === top ? '' : (invokeWindow.name + '.')) + Ea.uniqueId();

            let modal = $('<div class="modal fade modal-iframe hide"/>');
            let modalDialog = $('<div class="modal-dialog modal-dialog-centered modal-dialog-scrollable" role="document">').appendTo(modal);
            let modalContent = $('<div class="modal-content">').appendTo(modalDialog);

            // 创建一个全屏透明遮罩层，专门用来挡住 iframe
            let dragMask = $('<div class="drag-mask"/>').css({
                position: 'fixed',
                top: 0,
                left: 0,
                width: '100vw',
                height: '100vh',
                zIndex: 99999, // 保证层级最高，能盖住所有元素
                background: 'transparent', // 保持透明，不影响视觉
                display: 'none', // 默认隐藏
                cursor: 'move'
            }).appendTo('body');

            // header
            let iframe;
            let toolbar = $('<div class="modal-toolbar" />');

            // 在新标签、新窗口中打开（打开方式参照 Ea.LinkMenu）
            ['mdi', 'blank'].forEach(function (kind) {
                let button = createOpenButton(kind);
                if (button) toolbar.append(button);
            });

            // 放大和恢复窗口
            toolbar.append($('<button/>', {
                'type': 'button',
                'class': 'btn-resize',
                //html: resizeToFull,
                click: function () {
                    var _this = $(this);
                    if (_this.attr('ea-resized')) {
                        // 恢复
                        modalDialog.removeClass('modal-full');
                        modalDialog.addClass('modal-dialog-resizable');
                        setSize(size);
                        _this.removeAttr('ea-resized');
                    } else {
                        // 全屏
                        modalDialog.css({ 'position': '', 'left': '', 'top': '', 'transform': '', 'margin': '', 'width': '', 'height': '' });
                        modalDialog.addClass('modal-full');
                        modalDialog.removeClass('modal-dialog-resizable');
                        _this.attr('ea-resized', '1');
                    }
                }
            }));

            toolbar.append($('<button type="button" class="modal-toolbar-item btn-close" data-bs-dismiss="modal" arial-label="Close"></button>'));
            let titleEl;
            let header = $('<div class="modal-header"/>')
                .append(titleEl = $('<h5/>', { 'class': "modal-title" }).append($('<span/>', { 'class': 'modal-title-text', text: options.title || '对话框' })))
                .append(toolbar)
                .appendTo(modalContent);

            // body
            let modalBody = $('<div class="modal-body"/>')
                .append(iframe = $('<iframe/>', {
                    src: url,
                    name: name,
                    scrolling: 'auto',
                    frameborder: 0
                }))
                .appendTo(modalContent);

            const urlCompressed = Ea.truncateString(url);
            let iframeLoading = $('<div class="iframe-loading"/>')
                .html(`<div class="content"><p>正在加载</p><p title="${url}">${urlCompressed}</p><p>请稍候 ...</p></div>`)
                .append($('<button/>', {
                    type: 'button',
                    'class': 'btn-close',
                    'aria-label': 'Close',
                    click: function () {
                        iframeLoading.hide();
                    }
                }))
                .appendTo(modalBody);

            // 对话框打开以来是否发生过请求（原生跳转或页面级请求）
            let requestChecker = createRequestChecker(iframe);
            iframe.on('load', function () {
                requestChecker.loaded();
                iframeLoading.hide();
            });

            // 对话框中的当前页面地址：优先取 iframe 的实际地址（同源时可读），否则用打开时传入的地址
            function currentUrl() {
                try {
                    let href = iframe.get(0).contentWindow.location.href;
                    if (href && href !== 'about:blank') return href;
                }
                catch (e) {
                    // 无法读取（如跨域、尚未加载）时忽略
                }
                return url;
            }

            // 创建“在新标签中打开”“在新窗口中打开”按钮，打开方式见 Ea.LinkMenu
            function createOpenButton(kind) {
                let linkMenu = window.Ea && window.Ea.LinkMenu;
                // 不支持的打开方式（或被全局开关关闭）时，不创建按钮
                if (!linkMenu || !linkMenu.isEnabled(kind)) return null;

                let text = linkMenu.getText(kind) || (kind === 'mdi' ? '在新标签中重新打开' : '在新窗口中重新打开');
                return $('<button/>', {
                    'type': 'button',
                    'class': 'btn-open-' + kind,
                    'title': text,
                    'aria-label': text,
                    click: function () {
                        // 不关闭当前对话框，避免丢失对话框中的未保存内容
                        linkMenu.open(kind, currentUrl());
                    }
                });
            }

            function setSize(s) {
                if (s === 'ExtraLarge') {
                    modalDialog.addClass('modal-xl');
                } else if (s === 'Large') {
                    modalDialog.addClass('modal-lg');
                } else if (s === 'NarrowLarge') {
                    modalDialog.addClass('modal-nrlg');
                } else if (s === 'Middle') {
                    // 缺省值
                    modalDialog.addClass('modal-m');
                } else if (s === 'Small') {
                    modalDialog.addClass('modal-sm');
                } else if (s === 'Full') {
                    // 铺满（仅留少量边距）
                    modalDialog.addClass('modal-full');
                } else {
                    // 自定义高度和宽度
                    modalDialog.css({
                        width: s.width,
                        height: s.height
                    });
                }
            }
            setSize(size);

            // 启动窗口
            $('main[ea-page]').append(modal);
            options.titleEl = titleEl;
            options.isRequested = requestChecker.isRequested;
            modals[name] = modal.data('modalOptions', options);
            let el = modal.get(0);

            modal.on('shown.bs.modal', function () {
                // 1. 获取实际的 dialog 元素（此时它已经处于正确的位置）
                let $dialog = modal.find('.modal-dialog');

                $dialog.addClass('modal-dialog-resizable');

                // 2. 定义拖拽状态变量
                let isDragging = false;
                let offsetX = 0, offsetY = 0;

                header.find('.modal-toolbar button').on('mousedown', function (e) {
                    e.stopPropagation(); // 阻止冒泡
                });

                // 3. 鼠标按下：在 header 上开始拖拽
                header.off('mousedown.drag').on('mousedown.drag', function (e) {
                    if (e.target !== this) return; // 仅当点击 header 背景时触发

                    isDragging = true;
                    // 拖拽开始时，显示全屏遮罩层挡住 iframe
                    dragMask.show();

                    // 计算鼠标在对话框内的相对位置
                    let dialogOffset = $dialog.offset();
                    offsetX = e.clientX - dialogOffset.left;
                    offsetY = e.clientY - dialogOffset.top;
                    //console.debug([offsetX, offsetY]);

                    // 防止选中文本
                    e.preventDefault();
                });

                // 4. 鼠标移动：全局监听
                $(document).off('mousemove.drag').on('mousemove.drag', function (e) {
                    if (!isDragging) return;

                    // 计算新位置
                    let newX = e.clientX - offsetX;
                    let newY = e.clientY - offsetY;

                    // 边界限制
                    let maxX = $(window).width() - $dialog.outerWidth();
                    let maxY = $(window).height() - $dialog.outerHeight();
                    newX = Math.max(10, Math.min(newX, maxX - 10));
                    newY = Math.max(10, Math.min(newY, maxY - 10));

                    // 应用样式：强制使用绝对定位，取消 Bootstrap 的 transform 居中
                    $dialog.css({
                        'position': 'absolute',
                        'left': newX + 'px',
                        'top': newY + 'px',
                        'transform': 'none',
                        'margin': 0,
                        'width': $dialog.width() + 'px'
                    });
                });

                // 5. 鼠标松开：结束拖拽
                $(document).off('mouseup.drag').on('mouseup.drag', function () {
                    isDragging = false;
                    // 拖拽结束时，移除遮罩层，恢复页面正常交互
                    dragMask.hide(); 
                });
            });


            el.addEventListener('hidden.bs.modal', function () {
                // 在清空 iframe 前取状态：用户关闭（X、Esc等）时若对话框中的页面发生过请求，
                // 关闭对话框等同“回退到尽头再回退”，执行返回动作
                let returnResult = (!options.returnHandled && !options.skipReturn && options.isRequested()) ? 'Return' : null;
                if (returnResult) options.returnHandled = true;

                // 移除绑定的拖拽事件，防止内存泄漏
                $(document).off('mousemove.drag').off('mouseup.drag');
                header.off('mousedown.drag');

                // 移除遮罩层
                dragMask.remove();

                iframe.src = 'about:blank';
                modal.remove();

                if (returnResult) invokeResultFn(options, returnResult);
            });
            new bootstrap.Modal(el, { backdrop: 'static' }).show();
        };

        // 开启滑出式对话框
        let openOffcanvas = function (invokeWindow, url, size, options) {
            options = $.extend({}, defaultOptions, options);
            let name = (invokeWindow === top ? '' : (invokeWindow.name + '.')) + Ea.uniqueId();

            let offcanvasCss = 'offcanvas offcanvas-iframe ';
            // 确定滑出方向
            if (size === 'OffcanvasRight') {
                offcanvasCss += 'offcanvas-end';
            } else if (size === 'OffcanvasBottom') {
                offcanvasCss += 'offcanvas-bottom';
            } else if (size === 'OffcanvasLeft') {
                offcanvasCss += 'offcanvas-start';
            } else if (size === 'OffcanvasTop') {
                offcanvasCss += 'offcanvas-top';
            } else {
                offcanvasCss += 'offcanvas-end';
            }

            let offcanvas = $('<div/>', { 'class': offcanvasCss, "ea-is-offcanvas": "on" });

            // header
            let titleEl;
            $('<div class="offcanvas-header"/>')
                .append(titleEl = $('<h5/>', { 'class': "offcanvas-title", text: options.title || '对话框' }))
                .append($('<button type="button" class="btn-close text-reset" data-bs-dismiss="offcanvas" arial-label="Close"></button>'))
                .appendTo(offcanvas);

            // body
            let iframe;
            $('<div class="offcanvas-body"/>')
                .append(iframe = $('<iframe/>', {
                    src: url,
                    name: name,
                    scrolling: 'auto',
                    frameborder: 0
                }))
                .appendTo(offcanvas);

            // 启动滑出
            $('main[ea-page]').append(offcanvas);
            let requestChecker = createRequestChecker(iframe);
            iframe.on('load', function () {
                requestChecker.loaded();
            });
            options.titleEl = titleEl;
            options.isRequested = requestChecker.isRequested;
            modals[name] = offcanvas.data('modalOptions', options);
            let el = offcanvas.get(0);
            el.addEventListener('hidden.bs.offcanvas', function () {
                // 在清空 iframe 前取状态：关闭时若对话框中的页面发生过请求，等同“回退到尽头再回退”
                let returnResult = (!options.returnHandled && !options.skipReturn && options.isRequested()) ? 'Return' : null;
                if (returnResult) options.returnHandled = true;

                // 触发页面的window.onunload事件
                iframe.src = 'about:blank';
                offcanvas.remove();

                if (returnResult) invokeResultFn(options, returnResult);
            });
            new bootstrap.Offcanvas(el).show();
        };

        return {
            close: close,
            open: open,
            setTitle: setTitle,
            openOffcanvas: openOffcanvas
        };
    })(),

    setModalSize: function (modal, size) {
        //let viewportWidth = $(window).width(), viewportHeight = $(window).height();
        if (size === 'ExtraLarge') {
            modal.addClass('modal-xl');
        } else if (size === 'Large') {
            modal.addClass('modal-lg');
        } else if (size === 'NarrowLarge') {
            modalDialog.addClass('modal-nrlg');
        } else if (size === 'Middle') {
            // 默认值
        } else if (size === 'Small') {
            modal.addClass('modal-sm');
        } else {
            // 自定义高度和宽度
            modal.css({
                width: size.width,
                height: size.height
            });
        }
    },

    /**
    在最顶级帧中创建模态窗口
    @method modal
    @param url {String} 页面地址
    @param size {String} 页面大小：ExtraLarge, Large, NarrowLarge, Middle, Small, Full, {width: n, height: n}
    @param options {Object} 选项：title - 页面标题
    */
    modalTop: function (url, size, options) {
        return (top.Ea || Ea).$modal.open(window, url, size, options);
    },

    /**
    在当前帧创建模态窗口
    @method modal
    @param url {String} 页面地址
    @param size {String} 页面大小：ExtraLarge, Large, NarrowLarge, Middle, Small, Full, {width: n, height: n}
    @param options {Object} 选项：title - 页面标题
    */
    modal: function (url, size, options) {
        return Ea.$modal.open(window, url, size, options);
    },

    /**
     * 设置模态窗口标题
     * @param {String} windowName
     * @param {String} title
     */
    setModalTitle: function (windowName, title) { Ea.$modal.setTitle(windowName, title);}
});