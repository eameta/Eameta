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
    // 表单提交器，用于回退页面
    var formSubmit;
    var currentFrame;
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
    设置表单提交器
    @method registerForm
    @param formElementId {String} HTMLFormElement的标识
    **/
    this.registerForm = function (formElementId) {
        formSubmit = new Ea.FormSubmit(formElementId);
        return this;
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
        //Ea.log(frameInfo);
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
    将指定页面信息压入路径栈
    @method addPage
    @param frameName {String} 帧名称
    @param pageInfo {Ea.PageInfo} 页面信息
    **/
    this.addPage = function (frameName, pageInfo) {
        frames.get(frameName).add(pageInfo);
    };

    /**
    触发页面启动处理，进入新页面时调用，触发进行一些预设的处理
    @method invokePageStart
    @param frameName {String} 帧名称
    */
    this.invokePageStart = function (frameName) {
        frames.get(frameName).invokePageStart();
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
    将指定帧回退到指定索引处的页面，没有指定索引或索引小于0时，回退到上一页
    @method backPage
    @param frameName {String} 帧名称
    @param index {Number} 索引
    **/
    this.backPage = function (frameName, index) {
        try {
            // 尝试调用指定帧页面的loading
            window.frames[frameName].PageLoading.show();
        } catch (e) { }
        // 提交方式切换
        formSubmit.submit(frames.get(frameName).pop(index));
    };

    /**
    恢复指定帧的最后一个出栈页面的子页面信息
    @method resumePageChildren
    @param frameName {String} 帧名称
    **/
    this.resumePageChildren = function (frameName) {
        formSubmit.submitChildren(frames.get(frameName).latestPop);
    };

    /**
    清空指定帧的路径栈
    @method clearPages
    @param frameName {String} 帧名称
    **/
    this.clearPages = function (frameName) {
        var frameInfo = frames.get(frameName);
        if (frameInfo) frameInfo.clear();
    };

    /**
    激活指定帧
    @method active
    @param frameName {String} 帧名称
    **/
    this.active = function (frameName) {
        var frameInfo = frames.get(frameName);
        if (frameInfo) {
            currentFrame = frameInfo;
            return true;
        }
        return false;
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

    /**
    获取当前页面的历史信息（仅当页面回退时有效，用于恢复页面的一些状态，如：滚动位置）
    @method getCurrentHistory
    @param frameName {String} 帧名称
    **/
    this.getCurrentHistory = function (frameName) {
        var frameInfo = frames.get(frameName);
        return frameInfo ? frameInfo.getCurrentHistory() : null;
    };

    //
    window[variableName] = this;
};