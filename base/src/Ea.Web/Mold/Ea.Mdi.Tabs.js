/**
MDI页面标签管理器
@namespace Ea.Mdi
@class Ea.Mdi.Tabs
@constructor
@param center {Ea.Mdi.Center} MDI页面控制器
@param rootContainer {String} 承载标签的根容器标识
@param tabsOptions {Object} 选项
**/
Ea.Mdi.Tabs = function (center, rootContainer, tabsOptions) {
    var region = tabsOptions.region;
    center.registerTabs(region, this);
    rootContainer = $('#' + rootContainer);

    // 标签集合
    var tabs = {};
    // 标签容器
    var tabsContainer = rootContainer.find('.tabs');
    // 标签可滚动容器，位于标签容器之下，长度很长，确保所有标签在一个水平线上
    var tabsScrollableContainer = tabsContainer.find('.tabs-scrollable').css({ transform: 'translateX(0)' });
    // 当前滚动位置（内容相对可视区左移的像素数）；CSS transition 无队列，仅保留最后一次滚动回调
    let currentScrollX = 0;
    let pendingScrollCallback = null;

    // 滚动动画结束（transitionend）后触发完成回调与状态检查
    tabsScrollableContainer.on('transitionend', function (e) {
        if (e.target !== this || e.originalEvent.propertyName !== 'transform') return;
        const cb = pendingScrollCallback;
        pendingScrollCallback = null;
        if (cb) cb();
        check();
    });
    // 存放标签的Ul
    var tabsUl = tabsContainer.find('ul');
    // 最近激活的三个标签帧名称
    var activeFrameName1, activeFrameName2, activeFrameName3;
    // 卡片悬停时联动标签的样式名（平铺模式下鼠标位于卡片上时使用）
    var cssCardHover = 'ea-mditabs-card-hover';

    // 桌面图标容器
    var homeContainer = rootContainer.find('.home');
    // 左滚动按钮
    var controlLeftContainer = rootContainer.find('.control-left');
    // 右滚动按钮
    var controlRightContainer = rootContainer.find('.control-right');
    // 工具栏
    var toolbarContainer = rootContainer.find('.toolbar');
    // 检查器，确保状态正确
    var check;

    // 加入最近激活标签帧名
    function addLatestActiveFrame(frameName) {
        if (activeFrameName1 === frameName) return;
        activeFrameName3 = activeFrameName2;
        activeFrameName2 = activeFrameName1;
        activeFrameName1 = frameName;
    }

    // 桌面帧名
    var homeFrameName = center.newFrameName();
    // 激活桌面
    function activeHome() {
        homeContainer.addClass('active');
        addLatestActiveFrame(homeFrameName);
    }
    // 取消激活桌面
    function unactiveHome() {
        homeContainer.removeClass('active');
    }

    /**
    确保桌面图标已准备
    @method ensureHome
    **/
    this.ensureHome = function () {
        return homeFrameName;
    };

    /**
    创建新的帧标签，并返回帧名
    @method create
    @param options {Object} 选项，frameName帧名称、title标签标题、after在此帧之后插入、before在此帧之前插入。
    **/
    this.create = function (options) {
        options = options || {};
        var frameName = options.frameName;
        var title = options.title || '';
        var li, icon;

        var loading;
        li = $('<li/>', {
            'class': 'tab',
            'onselectstart': 'return false;',
            // 鼠标单击时激活当前标签
            click: function () {
                center.active(frameName);
            }
        })
            .append( $('<a/>', {
                    href: 'javascript:void(0);'
                    })
                    .append(
                        loading = $('<i/>', {
                            'class': 'loading',
                            src: Ea.$.spaceGif
                        }))
                    .append(
                        $('<span/>', {
                            'class': 'title',
                            text: title||'..'
                        }))
                    .append(
                        icon = $('<button/>', {
                            type: 'button',
                            'class': 'delete',
                            mouseout: function () {
                                icon.removeClass('partial');
                            }
                        }).append($('<span>&times;</span>')))
            );

        // 悬停提示放在整个标签上，保证鼠标位于标签任意位置都能显示
        if (options.subtitle) li.attr('title', options.subtitle);

        var inserted = false;
        if (options.after) {
            // 插入到指定标签之后
            var afterLi = tabs[options.after];
            if (afterLi) {
                li.insertAfter(afterLi.li);
                inserted = true;
            }
        } else if (options.before) {
            // 插入到指定标签之前
            var beforeLi = tabs[options.before];
            if (beforeLi) {
                li.insertBefore(beforeLi.li);
                inserted = true;
            }
        }
        // 默认插入到最后
        if (!inserted) li.appendTo(tabsUl);

        // 绑定关闭按钮
        icon.bind('click', function (event) {
            event.stopPropagation();
            center.close(frameName);
        });

        // 注册标签与帧名称的对应关系
        li.attr('frame-name', frameName);
        tabs[frameName] = {
            li: li,
            active: function () {
                li.addClass('active');
                ensureVisible(frameName);
                addLatestActiveFrame(frameName);
            },
            unactive: function () {
                li.removeClass('active');
            },
            // 设置页面信息
            setPageInfo: function (pageInfo) {
                var span = li.find('span.title');
                span.text(pageInfo.title || ' ! ');
                loading.css('display', 'none');
                // 历史路径栈写入标签悬停提示
                if (pageInfo.pathStack && pageInfo.pathStack.length > 0) {
                    li.attr('title', pageInfo.pathStack.join(' > '));
                } else if (pageInfo.subtitle) {
                    li.attr('title', pageInfo.subtitle);
                }
            },
            // 销毁
            remove: function (callback) {
                // 先打上删除标记，因为实际的删除以动画方式延迟执行，
                // 对于有些需要马上判断的功能，需要通过删除标记来排除已删除标签
                li.attr('ea-deleted', '1');
                li.animate({ width: 0 }, 150, function () {
                    li.remove();
                    delete tabs[frameName];
                    if (callback) callback();
                });
            }
        };
        return frameName;
    };

    /**
    激活标签
    @method active
    @param frameName {String} 帧名称
    **/
    this.active = function (frameName) {
        var tab = tabs[frameName];
        if (!tab && frameName != homeFrameName) return;

        $.each(tabs, function (key, value) { value.unactive(); });
        unactiveHome();

        if (frameName === homeFrameName) activeHome();
        else tab.active();
    };

    /**
    设置指定帧的当前页面信息
    @method setCurrentPage
    @param frameName {String} 帧名称
    @param pageInfo {Ea.PageInfo} 页面信息
    @param activeFrameName {String} 当前活动帧名称，以便在设置页面信息后确保当前活动帧可见（因为设置页面信息后标签长度可能变化，可能导致当前帧不可见）
    **/
    this.setCurrentPage = function (frameName, pageInfo, activeFrameName) {
        var tab = tabs[frameName];
        if (!tab) return;

        tab.setPageInfo(pageInfo);
        afterChange(function () {
            if (activeFrameName) ensureVisible(activeFrameName);
        });
    };

    /**
    设置指定帧对应标签的悬停状态（平铺模式下鼠标位于该帧卡片上时调用，通过样式名联动标签外观）
    @method setFrameHover
    @param frameName {String} 帧名称
    @param hover {Boolean} 是否处于悬停状态
    **/
    this.setFrameHover = function (frameName, hover) {
        var tab = tabs[frameName];
        if (!tab) return;

        tab.li.children('a').toggleClass(cssCardHover, !!hover);
        // 标签可能处于滚动区之外而被遮挡，悬停联动时确保其可见
        if (hover) ensureVisible(frameName);
    };

    /**
    找出当前标签的下一个标签的帧名（用于关闭时接替高亮），
    如果最近打开的标签是上一个或下一个标签，则优先采用；否则采用下一个标签；如果没有下标签，则采用上一个标签。
    @method getSubstitute
    @param frameName {String} 帧名称
    **/
    this.getSubstitute = function (frameName) {
        //debugger;
        var tab = tabs[frameName];
        if (!tab) return null;

        var currentLi = tab.li,
            nextLi = currentLi.nextAll('li[ea-deleted!="1"]').first(),
            nextFrameName = nextLi.attr('frame-name'),
            // prevAll 按“由近及远”返回，取相邻的前一个标签须用 first()（last() 会取到最左的标签）
            previousLi = currentLi.prevAll('li[ea-deleted!="1"]').first(),
            previousFrameName = previousLi.attr('frame-name');

        // 首先最近打开的标签是上一个或下一个标签，则优先采用
        //（加真值判断，避免两者皆为 undefined 时把未定义的帧名当成接替目标）
        if (nextFrameName && nextFrameName === activeFrameName2) return nextFrameName;
        if (previousFrameName && previousFrameName === activeFrameName2) return previousFrameName;

        // 其次用下一个标签，再次用上一个标签，最后用Home标签
        return nextFrameName || previousFrameName || homeFrameName;
    };

    /**
    关闭标签
    @method close
    @param frameName {String} 帧名称
    **/
    this.close = function (frameName) {
        var tab = tabs[frameName];
        if (!tab) return;

        tab.remove(function () {
            afterChange();
        });
    };

    // 获取滚动信息，包括标签总长度，当前位置
    function getScrollInfo() {
        var visibleWidth = tabsContainer.width(),
            scrollWidth,
            scrollX,
            firstLiWidth,
            lastLiWidth;

        var lastLi = tabsUl.children('li:last-child');
        if (lastLi.length === 0) {
            scrollWidth = scrollX = lastLiWidth = 0;
        } else {
            lastLiWidth = lastLi.outerWidth();
            scrollWidth = lastLi.position().left + lastLiWidth;
            scrollX = currentScrollX;
        }

        var firstLi = tabsUl.children('li:first-child');
        firstLiWidth = firstLi.width();

        return {
            visibleWidth: visibleWidth,
            scrollWidth: scrollWidth,
            scrollX: scrollX,
            fixTarget: function (targetX) {
                // 修正目标位置
                // 末端位置，滚动不能超过本位置
                var endX = scrollWidth - visibleWidth;
                //log.debug(endX, (targetX + visibleWidth) > scrollWidth, lastLiWidth);
                // 避免滚动位置超出末端位置
                if ((targetX + visibleWidth) > scrollWidth) targetX = endX;
                // 避免滚动位置超出起始位置
                if (targetX < 0) targetX = 0;
                // 继续修正滚动位置，当滚动位置到最后一个标签中时，修正以便显示出最后的标签
                if (targetX !== 0 && targetX !== endX) {
                    // 剩余位置小于末标签宽度，直接滚动到末尾
                    if ((scrollWidth - (targetX + visibleWidth)) < lastLiWidth) targetX = endX;
                    // 剩余位置小于首标签宽度，应直接滚动到开始
                    if (targetX < firstLiWidth) targetX = 0;
                }
                return targetX;
            },
            // 判断指定标签是否完全可见
            isVisible: function (target) {
                if ($.type(target) === 'string')
                    target = tabs[target].li;

                var liStart = target.position().left,
                    liEnd = liStart + target.outerWidth();
                //log.debug(liStart, liEnd, scrollX, (scrollX + visibleWidth));
                return liStart >= scrollX && liEnd <= (scrollX + visibleWidth);
            }
        };
    }

    // 向前或向后滚动指定像素
    function scroll(offset, callback) { scrollTo(currentScrollX + offset, callback); }
    // 滚动到指定位置
    function scrollTo(targetX, callback) {
        //log.debug(targetX);
        var scrollInfo = getScrollInfo();
        //log.debug(scrollInfo);
        targetX = scrollInfo.fixTarget(targetX);
        //log.debug('scroll to: ' + targetX);
        if (targetX === currentScrollX) return;
        // 记录目标与回调；连续滚动时 CSS transition 自动从中断位置续接，仅最后一次完成触发回调
        currentScrollX = targetX;
        pendingScrollCallback = callback;
        tabsScrollableContainer.css('transform', 'translateX(' + (-targetX) + 'px)');
    }

    /**
    确保当前标签可见，即将当前标签滚动到可见的位置。
    @method ensureVisible
    @param frameName {String} 标签的帧名称
    */
    function ensureVisible(frameName) {
        var tab = tabs[frameName];
        if (!tab) return;

        var li = tab.li,
            scrollInfo = getScrollInfo();
        if (!scrollInfo.isVisible(li)) {
            //log.debug(frameName, scrollInfo, li.position().left);
            var left = li.position().left,
                offset = left - scrollInfo.scrollX - (scrollInfo.visibleWidth - li.outerWidth()) / 2;
            scroll(offset);
        }
    }

    // 在标签发生任何变化后调用，如：标签增删、标签长度变化等
    function afterChange(callback) {
        var scrollInfo = getScrollInfo();
        //log.debug(scrollInfo);

        // 当前滚动位置不为零，可能存在需要自动调整滚动位置的情况
        if (scrollInfo.scrollX !== 0) {
            // 标签总宽度小于可视宽度，应确保所有标签可见
            if (scrollInfo.scrollWidth < scrollInfo.visibleWidth) {
                scrollTo(0, callback);
                return;
            } else if ((scrollInfo.scrollWidth - scrollInfo.scrollX) < (scrollInfo.visibleWidth / 2)) {
                scroll(scrollInfo.visibleWidth - (scrollInfo.scrollWidth - scrollInfo.scrollX), callback);
                return;
            }
        }

        if (callback) callback();
        check();
    }

    // 初始化（工作台图标、工具栏）
    (function () {
        // 工作台图标
        var startIcon = '<svg class="icon" style="width:1em;height:1em;fill:currentColor;" viewBox="0 0 1024 1024" version="1.1" xmlns="http://www.w3.org/2000/svg"><path d="M244.075854 0.025868A241.463168 241.463168 0 0 0 0.025869 244.156691 237.448213 237.448213 0 0 0 242.539932 485.053993h242.514062V242.539931a237.529051 237.529051 0 0 0-240.951194-242.514063z m-188.622048 244.130823a194.873522 194.873522 0 0 1 188.622048-192.66395A192.125029 192.125029 0 0 1 431.16198 242.539931v188.622048H242.539932a188.622049 188.622049 0 0 1-187.086126-187.005288zM779.897202 0.025868A237.502105 237.502105 0 0 0 538.946008 242.539931v242.514062h242.514063a237.448213 237.448213 0 0 0 242.514062-240.897302A241.463168 241.463168 0 0 0 779.897202 0.025868zM781.460071 431.161979h-188.622049V242.539931a189.996295 189.996295 0 0 1 187.05918-187.005289 192.79868 192.79868 0 0 1 188.622049 188.622049A189.996295 189.996295 0 0 1 781.460071 431.161979zM242.539932 538.946007a237.448213 237.448213 0 0 0-242.514063 240.897302A241.436222 241.436222 0 0 0 244.075854 1023.974132 237.529051 237.529051 0 0 0 485.053994 781.460069v-242.514062H242.539932z m1.535922 429.519351a192.771734 192.771734 0 0 1-188.622048-188.622049A190.023241 190.023241 0 0 1 242.539932 592.838021h188.622048v188.622048a190.023241 190.023241 0 0 1-187.086126 187.005289zM781.460071 538.946007h-242.514063v242.514062a237.502105 237.502105 0 0 0 240.897302 242.514063A241.490114 241.490114 0 0 0 1023.974133 779.843309 237.448213 237.448213 0 0 0 781.460071 538.946007z"></path></svg>';
        if (tabsOptions.startIcon) startIcon = tabsOptions.startIcon;
        $('<a>', {
            href: 'javascript:void(0);',
            click: function () {
                center.active(homeFrameName);
            }
        })
            .append($('<i class="icon"/>').append($(startIcon)))
            .appendTo(homeContainer);

        // 左滚动
        var controlLeftIcon = $('<svg class="icon" style="width:1em;height:1em;vertical-align:middle;fill:currentColor;overflow:hidden;" viewBox="0 0 1024 1024" version="1.1" xmlns="http://www.w3.org/2000/svg"><path d="M691.908486 949.511495l75.369571-89.491197c10.963703-12.998035 10.285251-32.864502-1.499144-44.378743L479.499795 515.267417 757.434875 204.940602c11.338233-12.190647 11.035334-32.285311-0.638543-44.850487l-80.46666-86.564541c-11.680017-12.583596-30.356378-12.893658-41.662889-0.716314L257.233596 494.235404c-11.332093 12.183484-11.041474 32.266891 0.657986 44.844348l80.46666 86.564541c1.772366 1.910513 3.706415 3.533476 5.750981 4.877077l306.620399 321.703933C662.505829 963.726242 680.945807 962.528973 691.908486 949.511495z"></path></svg>')
            .bind('click', function () {
                if (!controlLeftIcon.hasClass('disabled'))
                    scroll(-tabsContainer.width() * 0.8);
            })
            .appendTo(controlLeftContainer);
        // 右滚动
        var controlRightIcon = $('<svg class="icon" style="width:1em;height:1em;vertical-align:middle;fill:currentColor;overflow:hidden;" viewBox="0 0 1024 1024" version="1.1" xmlns="http://www.w3.org/2000/svg"><path d="M332.091514 74.487481l-75.369571 89.491197c-10.963703 12.998035-10.285251 32.864502 1.499144 44.378743l286.278095 300.375162L266.565125 819.058374c-11.338233 12.190647-11.035334 32.285311 0.638543 44.850487l80.46666 86.564541c11.680017 12.583596 30.356378 12.893658 41.662889 0.716314l377.434212-421.426145c11.332093-12.183484 11.041474-32.266891-0.657986-44.844348l-80.46666-86.564541c-1.772366-1.910513-3.706415-3.533476-5.750981-4.877077L373.270379 71.774697C361.493148 60.273758 343.054193 61.470003 332.091514 74.487481z"></path></svg>')
            .bind('click', function () {
                if (!controlRightIcon.hasClass('disabled'))
                    scroll(tabsContainer.width() * 0.8);
            })
            .appendTo(controlRightContainer);

        var toolbarIcon = $('<svg fill="currentColor" class="icon bi bi-grid" viewBox="0 0 16 16" id="grid" xmlns="http://www.w3.org/2000/svg"><path d="M1 2.5A1.5 1.5 0 012.5 1h3A1.5 1.5 0 017 2.5v3A1.5 1.5 0 015.5 7h-3A1.5 1.5 0 011 5.5v-3zM2.5 2a.5.5 0 00-.5.5v3a.5.5 0 00.5.5h3a.5.5 0 00.5-.5v-3a.5.5 0 00-.5-.5h-3zm6.5.5A1.5 1.5 0 0110.5 1h3A1.5 1.5 0 0115 2.5v3A1.5 1.5 0 0113.5 7h-3A1.5 1.5 0 019 5.5v-3zm1.5-.5a.5.5 0 00-.5.5v3a.5.5 0 00.5.5h3a.5.5 0 00.5-.5v-3a.5.5 0 00-.5-.5h-3zM1 10.5A1.5 1.5 0 012.5 9h3A1.5 1.5 0 017 10.5v3A1.5 1.5 0 015.5 15h-3A1.5 1.5 0 011 13.5v-3zm1.5-.5a.5.5 0 00-.5.5v3a.5.5 0 00.5.5h3a.5.5 0 00.5-.5v-3a.5.5 0 00-.5-.5h-3zm6.5.5A1.5 1.5 0 0110.5 9h3a1.5 1.5 0 011.5 1.5v3a1.5 1.5 0 01-1.5 1.5h-3A1.5 1.5 0 019 13.5v-3zm1.5-.5a.5.5 0 00-.5.5v3a.5.5 0 00.5.5h3a.5.5 0 00.5-.5v-3a.5.5 0 00-.5-.5h-3z"></path></svg>')
            .bind('click', function () {
                center.toDecks(region);
            })
            .appendTo(toolbarContainer);

        // 检查当前位置，调整按钮状态
        check = function () {
            var scrollInfo = getScrollInfo();
            if (scrollInfo.scrollWidth > scrollInfo.visibleWidth) {
                // 可滚动
                controlLeftContainer.addClass('control-enabled');
                controlRightContainer.addClass('control-enabled');
                tabsContainer.addClass('tabs-control-enabled');
            } else {
                // 不可滚动
                controlLeftContainer.removeClass('control-enabled');
                controlRightContainer.removeClass('control-enabled');
                tabsContainer.removeClass('tabs-control-enabled');
            }

            scrollInfo = getScrollInfo();
            controlLeftIcon.toggleClass('disabled', scrollInfo.scrollX === 0);
            controlRightIcon.toggleClass('disabled', scrollInfo.scrollX + scrollInfo.visibleWidth >= scrollInfo.scrollWidth);
        };
    })();
};