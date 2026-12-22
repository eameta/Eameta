/**
MDI页面必须引用的脚本，依赖Ea.Page
@class Mdi
@namespace Ea
@static
*/
Ea.Mdi = {
    /**
     * 反激活导航菜单，用于在收缩状态下，点击菜单后收起菜单
     * （当布局处于收缩状态，且调用项为二级菜单及之下时，反激活对应的一级菜单项）
     * @param {any} el
     */
    inactiveNavMenu: function (el) {
        el = $(el);
        // 布局未处于收缩状态或调用项不在二级菜单及之下
        if (el.parents(".navbar-collapsed").length === 0 || el.parents(".level2").length === 0) return;
        // 找到一级菜单项并激活
        el.parents(".level2").parent("li.dir").children("a").click();
    },

    /**
     * 收起收缩状态下已展开的一级导航菜单（直接操作样式，不触发点击，避免改变当前激活项）
     * @param {any} scope 限定范围，省略时为整个文档
     */
    collapseNavMenu: function (scope) {
        var selector = '.navbar-collapsed ul.ea-nav-normal > li.open';
        var opened = scope ? $(scope).find(selector) : $(selector);
        opened.each(function () {
            var li = $(this);
            var ul = li.children('ul');
            li.removeClass('open').addClass('close');
            ul.removeClass('show collapsing').addClass('collapse')
                .css({ height: '', maxHeight: '' });
            if (ul.length) ul[0].style.removeProperty('--ea-popup-shift');
        });
    }
};

(function () {
    // 父文档收不到 iframe 内容区内的 click，给同源 iframe 补 mousedown 监听
    function bindFrameClicks() {
        $('iframe').each(function () {
            try {
                var doc = this.contentDocument;
                if (!doc || doc.__eaCollapseNavBound) return;
                doc.__eaCollapseNavBound = true;
                $(doc).on('mousedown', function () { Ea.Mdi.collapseNavMenu(); });
            } catch (e) {
                // 跨域 iframe 无法访问，忽略
            }
        });
    }

    $(function () { bindFrameClicks(); });

    // 收缩状态下点击导航菜单以外的区域（含右侧内容区、标签栏、顶部导航）时收起浮层；
    // 不阻止这次点击，标签切换等原有行为不受影响
    $(document).on('click', function (event) {
        // 动态创建的 iframe 在本次点击前补绑
        bindFrameClicks();
        if ($(event.target).closest('ul.ea-nav-normal').length > 0) return;
        Ea.Mdi.collapseNavMenu();
    });

    // 点击进入 iframe 内容区时父文档收不到 click，用失焦兜底
    $(window).on('blur', function () {
        setTimeout(function () {
            if (!document.hasFocus()) Ea.Mdi.collapseNavMenu();
        }, 0);
    });
})();

/**
MDI页面中央控制器
@class Center
@namespace Ea.Mdi
@constructor
@param frameManager {Ea.FrameManager} 帧管理器
**/
Ea.Mdi.Center = function (frameManager, centerOptions) {
    // 标签管理器
    var tabsMap = {};
    // Iframe管理器
    var iframesMap = {};
    // 区域管理器
    var regionManager;
    var regionMap = {};
    // 当前帧
    var activeFrameNameMap = {};
    // 桌面帧
    var homeFrameNameMap = {};
    // 帧名前缀
    var frameNamePrefix = centerOptions.frameNamePrefix;
    // 帧计数器
    var frameCounter = 0;

    /**
     * 新帧名
     **/
    function newFrameName() {
        return frameNamePrefix + (frameCounter++);
    }
    this.newFrameName = newFrameName;

    /**
    注册页标签管理器
    @method registerTabs
    @param region {String} 所属区域
    @param value {Ea.Mdi.Tabs} 页标签管理器
    **/
    this.registerTabs = function (region, value) {
        tabsMap[region] = value;
    };

    /**
    注册Iframe管理器
    @method registerIframes
    @param region {String} 所属区域
    @param value {Ea.Mdi.Iframes} Iframe管理器
    **/
    this.registerIframes = function (region, value) {
        iframesMap[region] = value;
    };

    /**
    注册区域管理器
    @method registerRegionManager
    @param value {Ea.Mdi.RegionManager} Region管理器
    **/
    this.registerRegionManager = function (value) {
        regionManager = value;
    };

    /**
    获取区域管理器
    **/
    this.getRegionManager = function () { return regionManager; };

    /**
    获取区域
    **/
    this.getRegion = function (regionId) { return regionMap[regionId]; };

    /**
    注册区域
    @method registerRegion
    @param region {String} 所属区域
    @param value {Ea.Mdi.Region} 区域
    **/
    this.registerRegion = function (region, value) {
        regionMap[region] = value;
        if (regionManager) regionManager.registerRegion(value);
    };

    // 注册控制器，并跳过启动动作
    Ea.Page.start(new Ea.PageAccessor.MdiController(frameManager, this));

    // 为帧管理器绑定事件
    frameManager.appendOptions({
        // 设置当前页面信息后调用
        afterSetCurrentPage: function (frameName, pageInfo) {
            let region = frameManager.getRegion(frameName);
            let activeFrameName = activeFrameNameMap[region];
            tabsMap[region].setCurrentPage(frameName, pageInfo, activeFrameName);
        }
    });

    /**
    智能打开，根据情况可能打开新帧，也可能激活已有帧
    @method open
    @param url {String} 页面路径
    @param options {Object} 选项，{frameName 新页面的帧名称, title 新页面标签标题, method 打开方式}
    **/
    this.open = function (url, options) {
        options = options || { region: '00000000000000000000000000000000' };
        var region = options.region;
        var activeFrameName = activeFrameNameMap[region];

        if (options.method === 'New') {
            // 新建
            this.createFrame(url, options);
        } else if (options.method === 'Active') {
            // 仅激活
            var existed = frameManager.findByUrl(url);
            if (existed) {
                this.active(existed.name);
            }
        } else if (options.method === 'Singleton') {
            // 单例：已有窗口则激活，没有则新建
            var existed = frameManager.findByUrl(url);
            if (existed) {
                this.active(existed.name);
            } else {
                this.createFrame(url, options);
            }
        } else {
            // ActiveNew
            // 已有窗口则激活，没有则新建；另外如果当前窗口激活窗口正好匹配url，也新建
            if (activeFrameName) {
                var activeFrameInfo = frameManager.findByName(activeFrameName);
                if (activeFrameInfo.startUrl === url) {
                    // 新建
                    this.createFrame(url, options);
                    return;
                }
            }

            var existed = frameManager.findByUrl(url);
            if (existed && existed.region === region) {
                this.active(existed.name);
            } else {
                this.createFrame(url, options);
            }
        }
    };

    /**
    创建新的帧
    @method createFrame
    @param url {String} 页面路径
    @param options {String} 选项，{frameName 帧名称, title 标签标题}
    **/
    this.createFrame = function (url, options) {
        var frameName = newFrameName();
        options.frameName = frameName;
        var region = options.region;
        if (!region) {
            region = frameManager.getRegion(options.after);
        }

        tabsMap[region].create(options);
        frameManager.create(frameName, url, { region: region});
        iframesMap[region].create(frameName, url);
        // 激活当前帧
        this.active(frameName);
    };

    /**
    初始化桌面页
    @method initialHome
    @param region {String} 区域
    @param url {String} 桌面页面路径
    **/
    this.initialHome = function (region, url) {
        homeFrameName = tabsMap[region].ensureHome();
        frameManager.create(homeFrameName, url, {home: true, region: region});
        iframesMap[region].create(homeFrameName, url);
        // 激活当前帧
        this.active(homeFrameName);
    };

    /**
    指定名称的帧是否是桌面
    @method isHome
    @param frameName {String} 帧名称
    **/
    this.isHome = function (frameName) {
        return frameName === homeFrameName;
    };

    /**
    关闭指定名称的帧（区别于销毁）
    @method close
    @param frameName {String} 要关闭的帧名称
    **/
    this.close = function (frameName) {
        // 如果关闭当前激活状态的标签，则需要找到接替的标签来激活。
        // 关闭时由标签管理器返回下一个需要激活的帧，如果没有返回，否则激活当前标签（被关闭标签为非激活状态）。
        var region = frameManager.getRegion(frameName);
        var activeFrameName = activeFrameNameMap[region];
        var substituteFrameName = (frameName === activeFrameName ? tabsMap[region].getSubstitute(frameName) : null);
        // 关闭前记录是否处于窗口管理（平铺）模式，关闭后需要保持在该界面
        var inDecks = iframesMap[region].isDecks();
        //log.debug(substituteFrameName);
        tabsMap[region].close(frameName);
        iframesMap[region].close(frameName);
        frameManager.close(frameName);

        //debugger;
        var targetFrameName = substituteFrameName || activeFrameName;
        if (inDecks) {
            // 窗口管理模式下关闭窗口（含关闭当前活动窗口），仍停留在窗口管理界面
            this.activeInDecks(targetFrameName);
        } else {
            this.active(targetFrameName);
        }
    };

    /**
    激活指定帧
    @method active
    @param frameName {String} 要激活的帧名称
    **/
    this.active = function (frameName) {
        var region = frameManager.getRegion(frameName);
        activeFrameNameMap[region] = frameName;
        frameManager.active(frameName);
        tabsMap[region].active(frameName);
        iframesMap[region].active(frameName);
    };

    /**
    在窗口管理（平铺）界面内切换当前活动窗口，不退出该界面
    @method activeInDecks
    @param frameName {String} 要激活的帧名称
    **/
    this.activeInDecks = function (frameName) {
        if (!frameName) return;

        var region = frameManager.getRegion(frameName);
        var iframes = iframesMap[region];
        // 不处于窗口管理模式时，按普通的激活逻辑处理
        if (!iframes || !iframes.isDecks()) {
            this.active(frameName);
            return;
        }

        // 只更新活动帧的记录与标记，不切换页面显示（不退出窗口管理界面）
        activeFrameNameMap[region] = frameName;
        frameManager.active(frameName);
        // 同步顶部标签的激活状态（并确保该标签可见）
        tabsMap[region].active(frameName);
        // 同步卡片上的激活标记
        iframes.markActive(frameName);
    };

    /**
    设置当前页面，正常页面不会调用本方法，只有加载异常时才会调用
    @method setCurrentPage
    @param frameName {String} 帧名称
    @param pageInfo {Ea.PageInfo} 页面信息
    **/
    this.setCurrentPage = function (frameName, pageInfo) {
        var region = frameManager.getRegion(frameName);
        tabsMap[region].setCurrentPage(frameName, pageInfo, activeFrameNameMap[region]);
    };

    /**
    设置指定帧对应标签的悬停状态（平铺模式下，鼠标位于该帧卡片上时联动标签的样式）
    @method setFrameHover
    @param region {String} 所属区域
    @param frameName {String} 帧名称
    @param hover {Boolean} 是否处于悬停状态
    **/
    this.setFrameHover = function (region, frameName, hover) {
        var tabs = tabsMap[region];
        if (tabs) tabs.setFrameHover(frameName, hover);
    };

    /**
    切换到平铺模式
    @method toDecks
    @param region {string} 区域
    **/
    this.toDecks = function (region) {
        // 传递当前激活帧，以便在卡片上区分当前激活窗口
        iframesMap[region].toDecks(activeFrameNameMap[region]);
    };

    /**
    切换到正常模式
    @method toNormal
    @param region {string} 区域
    **/
    this.toNormal = function (region) {
        var activeFrameName = activeFrameNameMap[region];
        if (activeFrameName) {
            iframesMap[region].toNormal();
            this.active(activeFrameName);
        }
    };
};