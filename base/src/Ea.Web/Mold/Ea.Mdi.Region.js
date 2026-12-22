/**
MDI页面区域切换器
@class Ea.Mdi.RegionNav
@constructor
@param center {Ea.Mdi.Center} MDI页面中央控制器
@param container {String} 呈现容器标识
@param options {Object} 选项
**/
Ea.Mdi.RegionNav = function (center, container, options) {
    //var _this = this;
    container = $('#' + container);
    var items = container.find('.nav-item');
    var links = items.find('a.nav-link');
    links.on('click', function () {
        var link = $(this);
        var region = link.attr('ea-region');
        center.getRegionManager().to(region);
        items.each(function () { $(this).removeClass('active'); });
        link.parent().addClass('active');
    });
    items.first().addClass('active');
};

/**
MDI页面区域管理器
@class Ea.Mdi.Region
@constructor
@param center {Ea.Mdi.Center} MDI页面中央控制器
@param container {String} 呈现容器标识
@param options {Object} 选项
**/
Ea.Mdi.Regions = function (center, container, options) {
    var _this = this;
    var regionMap = {};
    var currentRegion = null;

    $(function () {
        container = $('#' + container);
    });
    center.registerRegionManager(_this);

    /**
     * 注册区域
     * @param {any} region
     */
    this.registerRegion = function (region) {
        regionMap[region.id] = region;
        // 第一个注册的区域为当前区域
        if (!currentRegion) currentRegion = region.id;
    };

    /**
     * 切换到指定区域
     * @param {string} id
     */
    this.to = function (id) {
        var region = regionMap[id];
        container.scrollLeft(region.offset().left - container.offset().left + container.scrollLeft());
        currentRegion = id;
    };

    $(window).resize(function () {
        _this.to(currentRegion);
    });
};

/**
MDI页面区域
@class Ea.Mdi.Region
@constructor
@param center {Ea.Mdi.Center} MDI页面中央控制器
@param container {String} 呈现容器标识
@param options {Object} 选项
**/
Ea.Mdi.Region = function (center, container, options) {
    let _this = this,
        id = options.id;
    this.id = id;

    container = $('#' + container);
    center.registerRegion(id, _this);
    center.initialHome(id, options.homeUrl);

    /*
     * 获取容器偏移
     **/
    this.offset = function () { return container.offset(); };

    /**
     * 切换导航菜单的折叠状态
     */
    this.toggleNavbarCollapsed = function () {
        if (container.hasClass('navbar-collapsed')) {
            container.removeClass('navbar-collapsed');
        } else {
            // 确保一层菜单关闭（直接收起，不依赖 dir 类与点击事件，避免误开未展开的菜单）
            container.find('ul.ea-nav-normal > li.open').each(function () {
                let li = $(this);
                let ul = li.children('ul');
                li.removeClass('open').addClass('close');
                ul.removeClass('show collapsing').addClass('collapse')
                    .css({ height: '', maxHeight: '' });
                if (ul.length) ul[0].style.removeProperty('--ea-popup-shift');
            });
            container.toggleClass('navbar-collapsed');
        }
    };
};