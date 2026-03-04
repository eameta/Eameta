/**
表单提交器，主要用于路径栈回退时，发送FORM数据。
@class Ea.FormSubmit
@constructor
@param formElementId {String} 用于POST的FORM元素的标识
*/
Ea.FormSubmit = function (formElementId) {

   // 清空
   function clear() {
      document.getElementById(formElementId).innerHTML = '';
   }

   /**
   发送指定的页面信息
   @method submit
   @param pageInfo {Ea.PageInfo} 待发送的页面信息
   */
   this.submit = function (pageInfo) {
      if (!pageInfo) return;

      var frame = Ea.findFrame(pageInfo.frameName);
      if (!frame)
         throw 'Not found frame:' + pageInfo.frameName;

      var formElement = document.getElementById(formElementId);
      let iframe = $('iframe[name=' + pageInfo.frameName + ']');;
      let iframeWin = iframe.get(0).contentWindow || iframe.get(0).contentDocument.parentWindow;

      // Form键值对集合为空时，采用GET方式
      var isEmptyForm = $.isEmptyObject(pageInfo.form);
      if (isEmptyForm) {
         iframeWin.Ea.to(pageInfo.url);
         return;
      }

      // 否则采用POST方式
      clear();

      formElement.action = pageInfo.url;
      formElement.target = pageInfo.frameName;

      // 插入给定名称和值的Input元素
      function createInput($name, $value) {
         var input = document.createElement('input');
         input.type = 'hidden';
         input.name = $name;
         input.value = $value;
         formElement.appendChild(input);
      }

      var form = pageInfo.form;
      for (var name in form) {
         var value = form[name];
         if ($.isArray(value)) {
            // 数组方式
            for (var i = 0, length = value.length; i < length; i++)
               createInput(name, value[i]);
         } else {
            // 单值方式
            createInput(name, value);
         }
      }

      // 考虑调用所在页面的提交
      iframeWin.Ea.post(formElement.action, $(formElement).serialize());
   };

   /**
   提交指定页面信息的所有子页面
   @method submitChildren
   @param pageInfo {Ea.PageInfo} 待回发子页面的主页面信息
   **/
   this.submitChildren = function (pageInfo) {
      var pageInfos = pageInfo.children;
      for (var i = 0, length = pageInfos.length; i < length; i++)
         this.submit(pageInfos[i]);
   };
};