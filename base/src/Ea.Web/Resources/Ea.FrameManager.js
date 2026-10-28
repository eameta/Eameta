/**
帧管理器
@class Ea.FrameManager
@constructor
@param options {Object} 选项

    options = {
       // 是否将顶页面的标题与当前页标题保持一致
       syncTopTitle: true,
       // 当前页面设置后触发事件
       afterSetCurrentPage : function(){},
    }
**/
Ea.FrameManager = function (options) {
    // 帧集合
    var frames = new Ea.FrameInfoCollection();
    var variableName = Ea.uniqueId();

    options = options || {};

    /**
    添加补充参数
    @method appendOptions
    @param value {Object} 补充参数
    **/
    this.appendOptions = function (value) {
        $.extend(options, value);
    };

    /**
    创建帧信息
    @method create
    @param frameName {String} 帧名称
    @param frameStartUrl {String} 帧起始页链接
    **/
    this.create = function (frameName, frameStartUrl, options) {
        options = options || { };
        if (!options.region) options.region = '00000000000000000000000000000000';
        var frameInfo = new Ea.FrameInfo(frameName, frameStartUrl, options);
        frames.add(frameInfo);
        return frameInfo;
    };

    /**
    关闭指定帧
    @method close
    @param frameName {String} 帧名称
    */
    this.close = function (frameName) {
        frames.remove(frameName);
    };

    /**
     * 获取帧所属区域
     * @param {String} frameName 帧名
     */
    this.getRegion = function (frameName) {
        return frames.get(frameName).region;
    };

    /**
    设置指定页面为当前页面，没有帧信息时默认创建
    @method setCurrentPage
    @param frameName {String} 帧名称
    @param pageInfo {Ea.PageInfo} 页面信息
    **/
    this.setCurrentPage = function (frameName, pageInfo) {
        let frameInfo = frames.tryGet(frameName);
        // 找不到时忽略
        if (!frameInfo) return;

        frameInfo.setCurrent(pageInfo);
        // 当前页面是模式对话窗口，设置窗口标题
        if (!Ea.isMdi(window.name) && parent !== self && parent.Ea) {
            parent.Ea.setModalTitle(window.name, pageInfo.title);
        }
        if (options.afterSetCurrentPage) options.afterSetCurrentPage(frameName, pageInfo);
    };

    /**
    激活指定帧
    @method active
    @param frameName {String} 帧名称
    **/
    this.active = function (frameName) {
        return !!frames.tryGet(frameName);
    };

    /**
     * 根据url查找，返回找到的匹配的第一个frameInfo
     * @method findByUrl
     * @param {any} url
     */
    this.findByUrl = function (url) {
        return frames.findByUrl(url);
    };

    /**
     * 根据name查找frameInfo
     * @param {any} name
     */
    this.findByName = function (name) {
        return frames.get(name);
    };

    //
    window[variableName] = this;
};
