/**
 * jQuery easing 扩展（jQuery UI 1.14.2 提取，Robert Penner 公式）
 * 提供 easeIn/easeOut/easeInOut + Quad/Cubic/Quart/Quint/Expo/Sine/Circ/Elastic/Back/Bounce
 * 替代 jquery.ui.js 中 effect.js 的 easing 段，供 jQuery 核心 animate 使用
 * @class $.easing
 */
(function ($) {
    "use strict";

    /* 基础缓动函数（easeIn 形态），easeOut/easeInOut 由其推导 */
    const baseEasings = {};

    $.each(["Quad", "Cubic", "Quart", "Quint", "Expo"], function (i, name) {
        baseEasings[name] = function (p) {
            return Math.pow(p, i + 2);
        };
    });

    $.extend(baseEasings, {
        Sine: function (p) {
            return 1 - Math.cos(p * Math.PI / 2);
        },
        Circ: function (p) {
            return 1 - Math.sqrt(1 - p * p);
        },
        Elastic: function (p) {
            return p === 0 || p === 1 ? p :
                -Math.pow(2, 8 * (p - 1)) * Math.sin(((p - 1) * 80 - 7.5) * Math.PI / 15);
        },
        Back: function (p) {
            return p * p * (3 * p - 2);
        },
        Bounce: function (p) {
            let pow2;
            let bounce = 4;
            while (p < ((pow2 = Math.pow(2, --bounce)) - 1) / 11) { }
            return 1 / Math.pow(4, 3 - bounce) - 7.5625 * Math.pow((pow2 * 3 - 2) / 22 - p, 2);
        }
    });

    $.each(baseEasings, function (name, easeIn) {
        $.easing["easeIn" + name] = easeIn;
        $.easing["easeOut" + name] = function (p) {
            return 1 - easeIn(1 - p);
        };
        $.easing["easeInOut" + name] = function (p) {
            return p < 0.5 ?
                easeIn(p * 2) / 2 :
                1 - easeIn(p * -2 + 2) / 2;
        };
    });

})(jQuery);
