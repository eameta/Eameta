/* 标签面板 */
$.extend(Ea.UI, {
   Tabs: function (container) {
      var links = $('#' + container).find('.nav-tabs>li>a');
      var panes = $('#' + container).find('.tab-content>.tab-pane');
      //log.debug(links, panes);
      var count = links.length;
      if (count !== panes.length) return;

      var fn = function (tabIndex) {
         //log.debug(tabIndex);
         return function () {
            panes.each(function (index) {
               //log.debug($(this));
               if (index === tabIndex) $(this).addClass('active');
               else $(this).removeClass('active');
            });

            links.each(function (link, index) {
               //log.debug($(this));
               if (index === tabIndex) $(this).parent().addClass('active');
               else $(this).parent().removeClass('active');
            });
         };
      };

      links.each(function (i) {
         $(this).bind('click', fn(i));
      });
   }
});