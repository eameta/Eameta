/**
@class Ea
*/
$.extend(Ea, {

    /**
    弹出窗口
    窗口大小：full（全屏）,
    large（大-工作区大小）,
    middle（中-屏幕一半大小）,
    small（小-屏幕1/4大小）,
    custom（自定义大小{width:<number>, height:<height>}）
    @method open
    @static
    @param url {String} 页面地址
    @param size {String} 页面大小，也可以是Object类型
    @param jsOnClosing {String} 窗口关闭时调用的脚本
    @param features {Object} 弹出窗口的参数
    **/
    open: function (url, size, jsOnClosing, features) {

        // 获取窗口大小
        size = (function ($size) {
            if ($size === 'full') return { width: window.screen.availWidth - 10, height: window.screen.availHeight - 44 };
            else if ($size === 'large') return { width: window.screen.availWidth - 200, height: window.screen.availHeight - 100 };
            else if ($size === 'middle') return { width: Math.floor(window.screen.width / 2), height: Math.floor(window.screen.height / 2) };
            else if ($size === 'small') return { width: Math.floor(window.screen.width / 4), height: Math.floor(window.screen.height / 4) };
            else return { width: Math.floor($size.width), height: Math.floor($size.height) };
        })(size);

        var featureBuilder = ['width=', size.width, ',height=', size.height, ',left=', Math.floor((window.screen.availWidth - 10 - size.width) / 2), ',top=', Math.floor((window.screen.availHeight - 44 - size.height) / 2)];
        features = features || {};
        if (features.scrollbars) featureBuilder.push(',scrollbars=', features.scrollbars);
        featureBuilder.push(',location=', features.location || 'no', ',menubar=', features.menubar || 'no', ',resizable=', features.resizable || 'yes', ',titlebar=', features.titlebar || 'yes', ',toolbar=', features.toolbar || 'no', ',status=', features.status || 'yes');
        //log.debug(featureBuilder.join(''));
        return window.open(url, '_blank', featureBuilder.join(''));
    },

    /**
    打开MDI窗口（带顶部路径栈）,无法打开MDI页面时降级为弹出全尺寸窗口
    @method openMdi
    @param url {String} 页面地址
    **/
    openMdi: function (url) {
        return Ea.modal(url, 'Full');
    }
});