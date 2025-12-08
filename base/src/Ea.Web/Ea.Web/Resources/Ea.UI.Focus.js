/**
回车处理，回车不提交表单，而是跳转到下一个可聚焦控件
@class Ea.UI.Focus
@static
*/
Ea.UI.Focus = {

    /**
    跳转到下一个控件
    */
    next: function (current) {
        Ea.UI.Focus.focusAccessObject().next(parseInt($(current).attr('ea-focus'), 10));
    },

    /**
    */
    keyup: function (event) {
        event = $.event.fix(event || window.event);
        // 仅处理回车键
        if (event.which !== 13) return;

        //debugger;
        event.preventDefault();
        Ea.UI.Focus.focusAccessObject().next(parseInt($(event.target).attr('ea-focus'), 10));
    },

    /**
    */
    keydown: function (event) {

    },

    /**
    焦点信息存取对象
    */
    focusAccessObject: (function () {

        this.cache = null;

        function init() {

            var elements = [];
            $('input,select,textarea,button').each(function (index, elem) {
                var element = $(elem), focusIndexString = element.attr('ea-focus');
                if (focusIndexString) elements[parseInt(focusIndexString, 10)] = element;
            });

            var elementCount = elements.length;

            // 查找当前位置的下一个可用目标，并返回索引数，找不到时返回-1
            function findNext(index) {
                for (var i = index + 1; i < elementCount; i++) {
                    if (elements[i]) return i;
                }
                return -1;
            }

            // 激活当前位置的下一个可激活目标
            function next(index) {
                var nextIndex = index;
                while ((nextIndex = findNext(nextIndex)) !== -1) {
                    elements[nextIndex].focus();
                    return;
                }
            }

            // 聚焦指定序数的控件
            function current(ordinal) {
                if (ordinal === 0) return;
                //debugger;
                if (ordinal > 0) {
                    // 正序
                    if (ordinal < elements.length) {
                        elements[ordinal].focus();
                    }
                } else {
                    // 逆序
                    if (Math.abs(ordinal) < elements.length) {
                        elements[elements.length + ordinal].focus();
                    }
                }
            }

            return {
                next: next,
                current: current
            };
        }

        var $this = this;
        return function () { return $this.cache || ($this.cache = init()); };
    })(),

    /**
    强制注册控件为可聚焦控件
    */
    register: function (element) {

    },

    /**
     * 聚焦到第n个控件，负数则逆序数。序数从1开始，0表示不聚焦
     * @param {Number} ordinal
     */
    focusTo: function (ordinal) {
        Ea.UI.Focus.focusAccessObject().current(ordinal);
    }
};

/**
*/
var $fd = Ea.UI.Focus.keydown;
var $fu = Ea.UI.Focus.keyup;