
/**
树形控件
@class $.treeView
*/
(function ($) {
   $.fn.treeView = function (options) {
      options = options || {};
      var treeView = this,
          ownerId = treeView.attr('id');

      // 保存节点开合状态
      function setStatus(coord, isOpen) {
         var status = Ea.Pages.getRunStat(ownerId, 'status') || {};
         status[coord] = isOpen;
         Ea.Pages.setRunStat(ownerId, 'status', status);
         //#if DEBUG
         log.debug('$.treeView ' + ownerId + ' set status : ' + Ea.stringify(status) + '.');
         //#endif
      }

      // 切换树形控件状态
      function toggle(coord, icon, div) {
         if (div.hasClass('c')) {
            // 显示
            div.show('fast', function () {
               div.removeClass('c');
               icon.removeClass('c');
            });
            setStatus(coord, true);
         } else {
            // 隐藏
            div.hide('fast', function () {
               div.addClass('c');
               icon.addClass('c');
            });
            setStatus(coord, false);
         }
      }

      // 侦听鼠标单击事件，采用事件上提的方式
      treeView.click(function (event) {
         //log.debug(event);
         // 仅响应在切换图标上的单击事件
         // 向上找到节点所在的table
         var toggleIcon = $(event.target),
             table = toggleIcon.parents('td.trl-i').parents('table[ea-coord]');
         //#if DEBUG
         //log.debug(event.srcElement);
         //#endif
         if (table.length === 0) return;
         var coord = table.attr('ea-coord'),
             div = table.next();
         if (div.prop('tagName') !== 'DIV') return;
         toggle(coord, toggleIcon, div, null);
      });

      // 初始化开合状态
      (function (status) {
         if (!status) return;

         //#if DEBUG
         log.debug('$.treeView ' + ownerId + ' initialize status : ' + Ea.stringify(status) + '.');
         //#endif
         $.each(status, function (coord, isOpen) {
            var table = treeView.find("table[ea-coord='" + coord + "']");
            if (table.length === 0) return;
            var icon = table.find('td.trl-i>img'),
                div = table.next();
            if (div.length === 0 || icon.length === 0) return;

            if (isOpen) {
               div.removeClass('c');
               icon.removeClass('c');
            } else {
               div.addClass('c');
               icon.addClass('c');
            }
         });

         //
         Ea.Pages.setRunStat(ownerId, 'status', status);

      })(Ea.Pages.getHistoryRunStat(ownerId, 'status'));

      return treeView;
   };
})(jQuery);
