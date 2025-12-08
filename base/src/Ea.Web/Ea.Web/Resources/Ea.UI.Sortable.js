/**
可排序的Ul控件
@class $.reorderable
*/
(function ($) {

   $.fn.eaSortable = function () {

      return this.each(function () {

         var $this = $(this),
             ordinalsInput = $('#' + $this.attr('data-ordinals'));

         var ordinals = [];
         $this.children('li').each(function (i) {
            $(this).attr('data-index', i);
            ordinals.push(i);
         });
         ordinalsInput.val(Ea.stringify(ordinals));

         function recalcOrdinals() {
            ordinalsInput.val(Ea.stringify($.map($this.children('li').toArray(), function (li) {
               return parseInt($(li).attr('data-index'), 10);
            })));
         }

         $this.sortable({
            stop: recalcOrdinals
         });
         $this.disableSelection();
      });
   };

})(jQuery);
