/**
页面信息，本类型在写法上必须要注意，因为必须可以跨页面传递。
@class Ea.PageInfo
@constructor
@param id {String} 页面信息唯一标识
**/
Ea.PageInfo = function (id) {
   /**
   唯一标识，可以用来避免重复入栈
   @property id {String}
   **/
   this.id = id;
   /**
   页面标题
   @property title {String}
   **/
   this.title = null;
   /**
   页面副标题
   @property subtitle {String}
   **/
   this.subtitle = null;
   /**
   页面描述
   @property detial {String}
   **/
   this.detail = null;
   /**
   历史页面路径（由早到晚，含当前页面），用于标签悬停提示
   @property pathStack {Array}
   **/
   this.pathStack = [];
   /**
   帧窗口名称，用于回退时回发到正确的帧窗口
   @property frameName {String}
   **/
   this.frameName = null;
   /**
   页面地址（包括路径和请求参数）
   @property url {String}
   **/
   this.url = null;
   /**
   是否隐藏，隐藏的页面仅用于回退时执行预定回发请求的动作（如：弹出选择页面新增后自动选中刚新增的数据）
   @property hidden {String}
   **/
   this.hidden = false;
   /**
   父页面
   @property parent {Ea.PageInfo}
   **/
   this.parent = null;
   /**
   滚动位置，格式为{x, y}
   @property scroll {Object}
   **/
   this.scroll = null;
   /**
   时间戳记
   @property timestamp {Date}
   */
   this.timestamp = new Date();
   /**
   Form键值对集合
   @property form {Object}
   **/
   this.form = {};

   /**
   加入键值到Form集合，如果已有相同键，则以数组方式增加到最后
   @method add
   @param name {String} 数据名
   @param value {String} 值
   **/
   this.a = this.add = function (name, value) {
      if (!name) return this;

      var form = this.form;
      var existed = form[name];
      // 该键的第一个值
      if (existed === undefined) {
         form[name] = value;
         return this;
      }

      // 已有多个相同键值
      if ($.isArray(existed)) {
         existed.push(value);
         return this;
      } else {
         // 已有一个相同键值
         form[name] = [existed, value];
         return this;
      }
   };

   /**
   设置键值到Form集合，覆盖已有相同键的值
   @method set
   @param name {String} 数据名
   @param value {String} 值
   **/
   this.set = function (name, value) {
      if (name) this.form[name] = value;
      return this;
   };

   /**
   子页面信息数组（Ea.PageInfo数组）
   @property children {Array}
   **/
   this.children = [];

   /**
   加入子页面信息
   @method addChild
   @param child {Ea.PageInfo} 子页面信息
   **/
   this.addChild = function (child) {
      if (child) this.children.push(child);
      return this;
   };
};