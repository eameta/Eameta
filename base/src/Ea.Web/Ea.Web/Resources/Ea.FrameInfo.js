/*
帧信息，包含页面信息路径栈，其中有多个页面信息
@class Ea.FrameInfo
@constructor
@param name {String} 帧名称
@param startUrl {String} 起始链接
@param options {Object} 其它选项
*/
Ea.FrameInfo = function (name, startUrl, options) {
    var pages = [],
        // 页面是否正在启动（及是否处于页面启动到页面信息注册之间的时段）
        starting = false,
        latestPop = null,
        lastCurrent = null,
        options = options || {},
        region = options.region;

    /**
    帧名称
    @property name
    **/
    this.name = name;

    /**
    区域
    @property region
    **/
    this.region = region;

    /**
    起始链接，用于判断激活已有帧，减少打开重复页面
    @property name
    **/
    this.startUrl = startUrl;

    /**
    其它选项
    @property options
    **/
    this.options = options || {};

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
    备用页面信息，当路径栈回退为空栈时使用的备用页面信息
    @property standby {Ea.PageInfo}
    **/
    this.standby = null;

    /**
    触发页面启动处理
    @method invokePageStart
    */
    this.invokePageStart = function () {
        starting = true;
    };

    /**
    获取适合当前页面的历史记录（优先用最后出栈页信息，其次采用上一次的当前页信息）
    @method getCurrentHistory
    */
    this.getCurrentHistory = function () {
        return latestPop || (starting ? this.current : lastCurrent);
    };

    /**
    设置当前页面
    @method setCurrent
    @param pageInfo {Ea.PageInfo} 页面信息
    **/
    this.setCurrent = function (pageInfo) {
        lastCurrent = this.current;
        starting = false;
        //#if DEBUG
        //去掉本行，因为在IE中会报错误：不能执行已释放 Script 的代码
        //Ea.log('Ea.FrameInfo.setCurrent lastCurrent : ' + Ea.stringify(lastCurrent) + '.');
        //Ea.log('Ea.FrameInfo.setCurrent current : ' + Ea.stringify(pageInfo) + '.');
        //#endif
        this.current = pageInfo;
        if (!this.standby) this.standby = pageInfo;
    };

    /**
    加入页面信息到路径栈，采用id来避免重复入栈
    @method add
    @param pageInfo {Ea.PageInfo}
    **/
    this.add = function (pageInfo) {
        // 避免重复入栈
        var lastPage = Ea.getLast(pages);
        if (lastPage && lastPage.id === pageInfo.id) {
            //#if DEBUG
            //Ea.log('Ea.FrameInfo.add PageInfo ' + pageInfo.id + ' is existed.');
            //#endif
            return;
        }

        pages.push(pageInfo);
        latestPop = null;
        //#if DEBUG
        //Ea.log('Ea.FrameInfo.add push PageInfo : ' + Ea.stringify(pageInfo) + '.');
        //Ea.log('Ea.FrameInfo.add empty latestPop.');
        //#endif
    };

    /**
    出栈到指定位置（索引），或没有指定位置时出栈最后一个
    @method pop
    @param position {Number} 索引
    **/
    this.pop = function (position) {
        if (arguments.length === 0 || position === undefined || position === null || position < 0)
            return latestPop = pages.pop();

        if (position >= pages.length)
            $.error('position:' + position + ' >= pages.length:' + pages.length + '.');

        var result = latestPop = pages[position];
        pages.splice(position, pages.length - position);
        return result;
    };

    /**
    查看指定位置（索引）的页面信息，没有指定位置时查看最后一个
    @method peep
    @param position {Number} 索引
    **/
    this.peep = function (position) {
        if (arguments.length === 0 || position === undefined || position === null || position < 0)
            return Ea.getLast(pages);

        // 超出索引范围
        if (position >= pages.length)
            $.error('position:' + position + ' >= pages.length:' + pages.length + '.');

        return pages[position];
    };

    /**
    清空路径栈
    @method clear
    **/
    this.clear = function () {
        pages = [];
    };

    /**
    获取相邻信息，默认用下一个，如果没有下一个则用上一个
    @method getSibling
    **/
    this.getSibling = function () {
        return this.next || this.previous;
    };

    /**
    路径栈是否为空
    @method isEmpty
    **/
    this.isEmpty = function () {
        return pages.length === 0;
    };

    /**
    获取路径栈中的页面数
    @method count
    **/
    this.count = function () {
        return pages.length;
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
    获取所有帧信息
    @param values {Array}
    **/
    this.values = function () {
        return array;
    };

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
    @method get
    @param name {String} 帧名称
    **/
    this.tryGet = function (name) {
        return dictionary[name];
    };

    /**
    获取第一个页面信息
    @method first
    **/
    this.first = function () {
        return array.length ? array[0] : null;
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