/*
帧信息
@class Ea.FrameInfo
@constructor
@param name {String} 帧名称
@param startUrl {String} 起始链接
@param options {Object} 其它选项
*/
Ea.FrameInfo = function (name, startUrl, options) {
    options = options || {};

    /**
    帧名称
    @property name
    **/
    this.name = name;

    /**
    区域
    @property region
    **/
    this.region = options.region;

    /**
    起始链接，用于判断激活已有帧，减少打开重复页面
    @property name
    **/
    this.startUrl = startUrl;

    /**
    其它选项
    @property options
    **/
    this.options = options;

    /**
    前一帧信息
    @property previous {Ea.FrameInfo}
    **/
    this.previous = null;
    /**
    后一帧信息
    @property next {Ea.FrameInfo}
    **/
    this.next = null;
    /**
    当前页面
    @property current {Ea.PageInfo}
    **/
    this.current = null;

    /**
    设置当前页面
    @method setCurrent
    @param pageInfo {Ea.PageInfo} 页面信息
    **/
    this.setCurrent = function (pageInfo) {
        this.current = pageInfo;
    };
};

/**
帧信息集合，用于多帧窗口管理。记录帧信息的加入顺序，维护一个链表和字典。
@class Ea.FrameInfoCollection
@constructor
**/
Ea.FrameInfoCollection = function () {
    var dictionary = {};
    var array = [];

    /**
    加入帧信息
    @param add {Ea.FrameInfo} 帧信息
    **/
    this.add = function (frameInfo) {
        var last = Ea.getLast(array);
        if (last) {
            frameInfo.previous = last;
            last.next = frameInfo;
        }
        array.push(frameInfo);
        dictionary[frameInfo.name] = frameInfo;
    };

    /**
    获取指定名称的帧信息
    @method get
    @param name {String} 帧名称
    **/
    this.get = function (name) {
        let frameInfo = dictionary[name];
        if (frameInfo) return frameInfo;
        else $.error('Not found frame : ' + name + '.');
    };

    /**
    尝试获取指定名称的帧信息
    @method tryGet
    @param name {String} 帧名称
    **/
    this.tryGet = function (name) {
        return dictionary[name];
    };

    /**
    删除指定名称的帧信息
    @method remove
    @param name {String} 帧名称
    **/
    this.remove = function (name) {
        var frameInfo = dictionary[name];
        if (!frameInfo) return;

        delete frameInfo;
        var index = array.indexOf(frameInfo);
        if (index > -1) {
            array.splice(index, 1);
        }

        var previous = frameInfo.previous;
        var next = frameInfo.next;
        if (previous) previous.next = next;
        if (next) next.previous = previous;
    };

    /**
     * 根据url查找，返回找到的匹配的第一个frameInfo
     * @method findByUrl
     * @param {String} url
     */
    this.findByUrl = function (url) {
        for (var i = 0; i < array.length; i++) {
            var frameInfo = array[i];
            if (frameInfo && frameInfo.startUrl === url) {
                return frameInfo;
            }
        }
        return null;
    };
};
