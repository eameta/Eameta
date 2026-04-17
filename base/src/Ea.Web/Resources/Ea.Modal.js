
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

        let close = function (name, result) {
            let modal = modals[name];
            if (modal) {
                let options = modal.data('modalOptions');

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

            // header
            let toolbar = $('<div class="modal-toolbar" />')
                // 放大和恢复窗口
                .append($('<button/>', {
                    'type': 'button',
                    'class': 'btn-resize',
                    //html: resizeToFull,
                    click: function () {
                        var _this = $(this);
                        if (_this.attr('ea-resized')) {
                            // 恢复
                            modalDialog.removeClass('modal-full');
                            setSize(size);
                            _this.removeAttr('ea-resized');
                        } else {
                            // 全屏
                            modalDialog.addClass('modal-full');
                            _this.attr('ea-resized', '1');
                        }
                    }
                }))
                .append($('<button type="button" class="modal-toolbar-item btn-close" data-bs-dismiss="modal" arial-label="Close"></button>'));
            let titleEl;
            let header = $('<div class="modal-header"/>')
                .append(titleEl = $('<h5/>', { 'class': "modal-title", text: options.title || '对话框' }))
                .append(toolbar)
                .appendTo(modalContent);

            // body
            let iframe;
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

            iframe.on('load', function () {
                iframeLoading.hide();
            });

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
            modals[name] = modal.data('modalOptions', options);
            let el = modal.get(0);
            el.addEventListener('hidden.bs.modal', function () {
                // 触发页面的window.onunload事件
                iframe.src = 'about:blank';
                modal.remove();
            });
            new bootstrap.Modal(el, { backdrop: 'static' }).show();
        };

        // 开启滑出式对话框
        let openOffcanvas = function (invokeWindow, url, size, options) {
            options = $.extend({}, options);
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
            options.titleEl = titleEl;
            modals[name] = offcanvas.data('modalOptions', options);
            let el = offcanvas.get(0);
            el.addEventListener('hidden.bs.offcanvas', function () {
                // 触发页面的window.onunload事件
                iframe.src = 'about:blank';
                offcanvas.remove();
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