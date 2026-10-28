/**
页面接入器，将当前页面接入整个框架管理系统中
*/
Ea.PageAccessor = {};

/**
MDI控制页面接入器
@class Ea.PageAccessor.MdiController
@constructor
@param manager {Ea.FrameManager} 帧管理器
@param mdiOpener {Object} MDI窗口打开器
**/
Ea.PageAccessor.MdiController = function (manager, mdiOpener) {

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
};
