/**
注销控件
@class $.logout
*/
(function ($) {
    $.fn.logout = function (confirmMessage, options) {
        options = options || {};
        var logout = this;

        // 注销后续动作
        function followupFn() {
            // 关闭beforeunload退出页面提醒
            Ea.beforeUnload(false);
            switch (options.followupAction) {
                case 'Reload':
                    document.location.reload();
                    break;

                case 'Close':
                    top.close();
                    break;

                case 'Jump':
                    window.location.replace((options.jumpUrl === '' ? './' : options.jumpUrl));
                    break;

                default:
                    break;
            }
        };

        function ajaxLogout() {
            $.get(Ea.$.Authentication.logoutUrl, followupFn);
        }

        function cancel() {
            log.debug('cancel');
        }

        logout.click(function () {
            if (confirmMessage) Ea.confirm(confirmMessage, ajaxLogout, cancel);
            else ajaxLogout();
        });

        return logout;
    };
})(jQuery);
