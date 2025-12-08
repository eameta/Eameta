/**
带false和true两个标签的switch开关控件
@class $.reorderable
*/
(function ($) {

    $.fn.eaSwitch = function () {

        return this.each(function () {

            var $this = $(this),
                switchType = $this.attr('ea-switch-type'),
                falseLabel = $('#' + $this.attr('ea-switch-false-label')),
                trueLabel = $('#' + $this.attr('ea-switch-true-label'));

            if (switchType !== 'two' || !falseLabel || !trueLabel) {
                return;
            }

            function toggle(checked) {
                if (checked) {
                    falseLabel.removeClass('active');
                    trueLabel.addClass('active');
                } else {
                    falseLabel.addClass('active');
                    trueLabel.removeClass('active');
                }
            }

            $this.on('click', function () { toggle($this.get(0).checked); });
            $(function () { toggle($this.get(0).checked); });
        });
    };

})(jQuery);
