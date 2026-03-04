/**
页面接入器，将当前页面接入整个框架管理系统中
*/
Ea.PageAccessor = {};

// 默认页面接入器，主要处理对话窗口的管理
// 目前暂不实现！！！
Ea.PageAccessor.Default = function() {

};

/**
MDI控制页面接入器
@class Ea.PageAccessor.MdiController
@constructor
@param manager {Ea.FrameManager} 帧管理器
@param mdiOpener {Object} MDI窗口打开器
**/
Ea.PageAccessor.MdiController = function (manager, mdiOpener) {

   // 页面启动，可以触发一些预设的处理
   this.start = function (frameName) {
      manager.invokePageStart(frameName);
   };

   this.getCurrentHistory = function (frameName) {
      //Ea.log(frameName);
      return manager.getCurrentHistory(frameName);
   };

   // 回退
   this.back = function (frameName, index) {
      manager.backPage(frameName, index);
   };

   // 将页面信息加入指定的帧信息路径栈
   this.add = function (frameName, pageInfo) {
      manager.addPage(frameName, pageInfo);
   };

   /**
   打开Mdi页面
   @method openMdi
   @param frameName {String} 发起打开请求的帧名称
   @param url {String} 待打开的页面地址
   */
   this.openMdi = function (frameName, url) {
      if (mdiOpener) mdiOpener.open(url, { after: frameName });
      else Ea.openMdi(url);
   };

   // 设置当前页面信息
   this.setCurrent = function (frameName, pageInfo) {
      manager.setCurrentPage(frameName, pageInfo);
   };

   // 清空指定帧的路径栈
   this.clear = function (frameName) {
      manager.clearPages(frameName);
   };

   // 恢复指定帧的最后一个出栈页面的子页面信息
   this.resumePageChildren = function (frameName) {
      manager.resumePageChildren(frameName);
   };
};

/**
MDI页面接入器
@class Ea.PageAccessor.Mdi
@constructor
**/
Ea.PageAccessor.Mdi = function () {
    var parentAccessor = (parent && parent.Ea) ? parent.Ea.Page.getAccessor() : null;
    var emptyFunction = function () { };

    /**
    页面启动，可以触发一些预设的处理（如历史页面信息的生命期处理）
    @method start
    @param frameName {String} 帧名称
    */
    this.start = parentAccessor ? function (frameName) {
        // 忽略非MDI页面，比如：在本页面打开的模式对话窗口页面
        if (Ea.isMdi(frameName))
            parentAccessor.start(frameName);
    } : emptyFunction;

    /**
    获取当前页面的历史页面信息
    @method getCurrentHistory
    @param frameName {String} 帧名称
    */
    this.getCurrentHistory = parentAccessor ? function (frameName) {
        // 忽略非MDI页面，比如：在本页面打开的模式对话窗口页面
        if (Ea.isMdi(frameName)) return parentAccessor.getCurrentHistory(frameName);
        else return null;
    } : emptyFunction;

    /**
    回退
    @method back
    @param frameName {String} 帧名称
    @param index {Number} 指定回退到的索引位置（不指定时表示回退到前一位置）
    */
    this.back = parentAccessor ? function (frameName, index) {
        // 忽略非MDI页面，比如：在本页面打开的模式对话窗口页面
        if (Ea.isMdi(frameName))
            parentAccessor.back(frameName, index);
    } : emptyFunction;

    /**
    将页面信息加入指定的帧信息路径栈
    @param frameName {String} 帧名称
    @param pageInfo {Ea.PageInfo} 待加入的页面信息
    */
    this.add = parentAccessor ? function (frameName, pageInfo) {
        // 忽略非MDI页面，比如：在本页面打开的模式对话窗口页面
        if (Ea.isMdi(frameName))
            parentAccessor.add(frameName, pageInfo);
    } : emptyFunction;

    /**
    打开MDI页面，即一个新标签页
    @method openMdi
    @param frameName {String} 发起打开请求的帧名称
    @param url {String} 待打开的页面地址
    */
    this.openMdi = function (frameName, url) {
        if (parentAccessor) parentAccessor.openMdi(frameName, url);
        else Ea.openMdi(url);
    };

    /**
    设置当前页面信息
    @method setCurrent
    @param frameName {String} 帧名称
    @param pageInfo {Ea.PageInfo} 待设置的页面信息
    */
    this.setCurrent = parentAccessor ? function (frameName, pageInfo) {
        // MDI页面，则逐级向上传递
        if (Ea.isMdi(frameName))
            parentAccessor.setCurrent(frameName, pageInfo);
        else {
            // 非MDI页面，比如：在父页面打开的模式对话窗口页面或滑出窗口，则需要处理窗口标题
            if (parent && parent.Ea) {
                parent.Ea.setModalTitle(frameName, pageInfo.title);
            }
        }
    } : emptyFunction;

    /**
    清空路径栈
    @method clear
    */
    this.clear = function () {
        throw 'Not supported!';
    };

    /**
    恢复指定帧的最后一个出栈页面的子页面信息
    @method resumePageChildren
    */
    this.resumePageChildren = function () {
        throw 'Not supported!';
    };
};