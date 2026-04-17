/**
MDI页面Iframe管理器
@class Ea.Mdi.Iframes
@constructor
@param center {Ea.Mdi.Center} MDI页面中央控制器
@param container {String} 呈现容器标识
@param iframesOptions {Object} 选项
**/
Ea.Mdi.Iframes = function (center, container, iframesOptions) {
    var _this = this;
    var region = iframesOptions.region;
    center.registerIframes(region, this);
    container = $('#' + container);
    var iframes = {};
    var currentIframeName;

    // 创建窗口管理器工具栏
    (function () {
        var selectAllButton = $('<button/>', {
            type: 'button',
            text: '全选',
            'class': 'btn btn-info btn-sm',
            click: function () {
                $.each(iframes, function (i, n) { if (n.checkbox) n.checkbox.get(0).checked = true; });
            }
        });

        var selectReverseButton = $('<button/>', {
            type: 'button',
            text: '反选',
            'class': 'btn btn-warning btn-sm',
            click: function () {
                $.each(iframes, function (i, n) {
                    if (n.checkbox) {
                        var raw = n.checkbox.get(0);
                        raw.checked = !raw.checked;
                    }
                });
            }
        });

        var closeCheckedButton = $('<button/>', {
            type: 'button',
            text: '关闭已选',
            'class': 'btn btn-danger mx-1',
            click: function () {
                $.each(iframes, function (i, n) {
                    if (n.checkbox && n.checkbox.get(0).checked) {
                        center.close(n.name);
                    }
                });
                center.toNormal(region);
            }
        });

        // 退出窗口管理并返回
        var exitButton = $('<button/>', {
            type: 'button',
            text: '返回',
            'class': 'btn btn-secondary mx-1',
            click: function () {
                center.toNormal(region);
            }
        });

        // 选择/反选按钮组
        let selectBtns = $('<div/>', { 'class': 'btn-group mx-5' }).append(selectAllButton, selectReverseButton);
        // 标题
        let title = $('<div/>', { 'class': 'title' }).append($('<h2/>', { text: '窗口管理' }));
        let head = $('<div/>', { 'class': 'ea-mdihead' })
            .append(title)
            .append($('<div/>', { 'class': 'right' }).append(selectBtns, closeCheckedButton, exitButton));

        $('<div/>', {
            'class': 'ea-mdi-toolbar'
        })
            .append(head)
            .appendTo(container);
    })();


    // 创建蒙版，并返回
    function createMask() {
        return {
            show: function () { },
            hide: function () { },
            destroy: function () { }
        };
    }

    /**
    创建新Iframe，隐藏其它Iframe，显示新的Iframe，并加载指定页面。
    @method create
    @param frameName {String} 帧名称
    @param url {String} 页面地址
    **/
    this.create = function (frameName, url) {

        var iframe = (function () {
            var iframeWrapper = $('<div/>', { 'class': 'ea-mdi-card' }).appendTo(container);

            // 卡片显示时的栏头
            var header = $('<div/>', { 'class': 'ea-mdi-card-header' }).appendTo(iframeWrapper);
            var checkbox = null;
            if (!center.isHome(frameName)) {
                checkbox = $('<input/>', { type: 'checkbox', value: frameName }).appendTo(header);
                // 关闭按钮
                $('<button/>', {
                    type: 'button',
                    'class': 'btn-close text-danger float-end',
                    click: function () {
                        center.close(frameName);
                    }
                })
                    .appendTo(header);
            } else {
                header.html('&emsp;');
            }

            // 这里特别将name属性单独处理，是为了兼容IE67
            //（由于IE67不允许运行时修改name属性，jquery就把name属性处理为submitName，导致iframe中的页面无法获取正确的window.name）
            var element = $('<iframe name="' + frameName + '"/>')
                .attr({
                    src: 'about:blank',
                    frameBorder: 0
                })
                .appendTo(iframeWrapper);

            // 绑定onload事件，避免在页面加载失败时无法取消蒙板的错误
            //Ea.log(element, element.get());
            var iframeWindow = element.get(0).contentWindow || element.get(0).contentDocument.parentWindow;
            element.bind('load', function () {
                try {
                    // 正常加载时不进行特殊处理
                    if (iframeWindow.Ea) return;
                } catch (e) {
                    // 加载的页面可能是外部页面，也可能是出错页面
                }

                // 帧路径就是空白页面时，可能是页面正在加载中，也可能是当前页面就是空白页面
                var pageInfo;
                try {
                    if ('about:blank' === iframeWindow.location.href) {
                        // 当前目标就是空白页面时，进行特殊处理
                        if ('about:blank' === url) {
                            pageInfo = new Ea.PageInfo();
                            pageInfo.title = frameName || '..';
                            center.setCurrentPage(frameName, pageInfo);
                        }
                        return;
                    }

                    // 页面载入出错，设置当前页面信息
                    pageInfo = new Ea.PageInfo();
                    pageInfo.title = iframeWindow.document.title;
                    center.setCurrentPage(frameName, pageInfo);
                } catch (e) {
                    // 加载的页面可能是外部页面
                    pageInfo = new Ea.PageInfo();
                    pageInfo.title = '..';
                    //Ea.log([frameName, pageInfo]);
                    center.setCurrentPage(frameName, pageInfo);
                }
            });

            // 蒙版
            var mask = createMask();

            return {
                element: element,
                mask: mask,
                name: frameName,
                checkbox: checkbox,
                active: function () {
                    // 显示蒙版
                    mask.show();
                    iframeWrapper.removeClass('ea-mdi-hidden');
                    //debugger;
                    requestAnimationFrame(() => {
                        let scrollTop = iframeWrapper.get(0).offsetTop - container.offset().top;
                        container.scrollTop(scrollTop);
                        //console.log({ 'name': frameName, 'scrollTop': scrollTop });
                    });
                },
                // 确保当前滚动位置正确（容器变化会导致滚动位置出错，通知本方法修正）
                ensureScroll: function () {
                    if (iframeWrapper.hasClass('ea-mdi-hidden')) {
                        // 当前帧为隐藏状态，不处理
                        return;
                    }
                    let scrollOffset = iframeWrapper.offset().top - container.offset().top;
                    if (scrollOffset >= 1 || scrollOffset <= -1) {
                        container.scrollTop(container.scrollTop() + scrollOffset);
                    }
                },
                unactive: function () {
                    iframeWrapper.addClass('ea-mdi-hidden');
                    mask.hide();
                },
                destroy: function () {
                    iframeWrapper.addClass('ea-mdi-hidden');
                    element.attr('src', 'about:blank');
                    iframeWrapper.remove();
                    delete iframes[frameName];
                    mask.destroy();
                },
                load: function () {
                    element.attr('src', url);
                }
            };
        })();

        iframes[frameName] = iframe;
        Ea.delay(iframe.load, 10);
    };

    /**
    激活指定帧窗口
    @method active
    @param frameName {String} 帧名称
    **/
    this.active = function (frameName) {
        var iframe = iframes[frameName];
        if (!iframe) return;

        this.toNormal();
        // 反激活所有其它帧
        $.each(iframes, function (key, value) { value.unactive(); });
        // 激活指定帧
        currentIframeName = frameName;
        iframe.active();
    };

    /**
     * 确保指定帧滚动位置正确
     * @param {String} frameName 帧名称
     */
    this.ensureScroll = function (frameName) {
        var iframe = iframes[frameName];
        if (!iframe) return;
        iframe.ensureScroll();
    };

    /**
    关闭（彻底销毁）指定帧窗口
    @method close
    @param frameName {String} 帧名称
    **/
    this.close = function (frameName) {
        var iframe = iframes[frameName];
        if (!iframe) return;

        iframe.destroy();
    };

    /**
    切换为平铺模式
    @method toDecks
    **/
    this.toDecks = function () {
        if (container.hasClass('ea-mdi-card-decks')) return;

        var height = container.height(), width = container.width();
        $.each(iframes, function (i, n) { n.element.css({ width: width, height: height }); });
        container.addClass('ea-mdi-card-decks');
    };

    /**
    切换为正常模式
    @method toNormal
    **/
    this.toNormal = function () {
        if (!container.hasClass('ea-mdi-card-decks')) return;

        $.each(iframes, function (i, n) { n.element.css({width:'', height: ''}); });
        container.removeClass('ea-mdi-card-decks');
    };

    $(window).resize(function () {
        _this.active(currentIframeName);
    });
};

/*
$(window).bind('load', function () {
   for(var i = 0; i < 30; i++)
      if (window.c3) window.c3.open('about:blank');
});*/