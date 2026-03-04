/**
Eameta框架的Javascript基类，提供最常用的工具方法。
@module Ea
@class Ea
@static
*/
var Ea = {
    /**
    全局插件型常量别名
    @property $ {String}
    */
    $: window.$Ea || {},
    /**
    全局元数据型常量别名
    @property $m {String}
    */
    $m: window.$Eam || {},
    /**
    全局数据型常量别名
    @property $d {String}
    */
    $d: window.$Ead || {},
    /**
    全局多语言常量别名
    @property $$ {String}
    */
    $$: $$Ea,
    /**
    全局元数据型多语言常量别名
    @property $$m {String}
    */
    $$m: window.$$Eam || {},
    /**
    全局数据型多语言常量别名
    @property $$d {String}
    */
    $$d: window.$$Ead || {},

    /**
    写入日志信息
    @method log
    @param arguments {any} 可以传入一个或多个参数，多个参数处理为数组
    */
    log: function () {
        var console = window.console,
            length = arguments.length,
            content = length === 0 ? null : (length === 1 ? arguments[0] : arguments),
            now = new Date();
        //debugger;
        if (console && console.log) {
            if (typeof content === 'string') {
                var nowString = (now.toLocaleTimeString() + '-' + now.getMilliseconds());
                console.log(nowString + ' > ' + content);
            } else {
                console.log(content);
            }
        }
    },

    /**
    获取数据型常量
    @method md
    @param names {Array} 常量全名
    @param hash {String} 常量Hash值，用于判断常量内容是否发生改变
    @param callback {Function} 回调函数，以常量值作为参数
    */
    dc: function (names, hash, callback) {

    },

    /**
     * 获取指定标识的页面Url
     * @param {any} id
     */
    page: function (id) {
        return $Ea.pages[id];
    },

    /**
    组装控件名称
    @method buildUniqueId
    @param parentUniqueId {string} 父级名称
    @param name {string} 本级名称
    @return {string} 组装完成的控件名称
    */
    buildUniqueId: function (parentUniqueId, name) { return parentUniqueId + Ea.$.uniqueIdSplitter + name; },

    /**
    组装控件名称
    @method buildClientId
    @param parentClientId {string} 父级名称
    @param name {string} 本级名称
    @return {string} 组装完成的控件名称
    */
    buildClientId: function (parentClientId, name) { return parentClientId + Ea.$.clientIdSplitter + name; },

    /**
    HTML编码
    @method encodeHTML
    @param text {string} 待编码文本
    */
    encodeHTML: function (text) {
        return text ? text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;') : text;
    },

    /**
    HTML解码
    @method decodeHTML
    @param text {string} 待解码文本
    */
    decodeHTML: function (text) {
        return text ? text.stripTags().replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&amp;/g, '&') : text;
    },

    /**
    排版，将换行转换为&lt;br&gt;，将空格转换为&amp;nbsp;
    @method typeset
    @param text {string} 待排版文本
    @return 排版后文本
    */
    typeset: function (text) {
        if (!text) return text;
        return Ea.encodeHTML(text).replace(/(\r\n)|\n|\r|(\u0085)|(\u2028)|(\u2029)/g, "<br>")
            .replace(/ /g, '&nbsp;');
    },

    /**
    HTMLElement的属性值文本编码
    @method escapeAttr
    @param text {string} 待编码文本
    */
    escapeAttr: function (text) {
        return text ? text.replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;').replace(/>/g, '&gt;') : text;
    },

    // Credit: XRegExp 0.6.1 (c) 2007-2008 Steven Levithan &lt;http://stevenlevithan.com/regex/xregexp/ &gt; MIT License
    /**
    正则文本编码
    @method escapeRegExp
    @param string {string} 待编码文本
    */
    escapeRegExp: function (string) {
        return string.replace(/([.*+?^=!:${}()|[\]\/\\])/g, '\\$1');
    },

    /**
    文本格式化，类似于.NET中的String.Format()
    @method format
    @param text {string} 待格式化文本
    @param argN {string} 参数多个
    @return {string} 格式化后的文本
    */
    format: function (text) {
        if (arguments.length === 1) return text;

        var result = text;
        for (var i = 1, length = arguments.length; i < length; i++) {
            var argument = arguments[i];
            //Ea.log(argument);
            result = result.replace(new RegExp('\\{' + (i - 1) + '\\}'), argument);
        }
        return result;
    },

    /**
    对象成员计数，适合数组
    @method count
    @param object {object} 待计数的数组或类数组对象
    @return {Number} 数量
    */
    count: function (object) {
        if ($.isArray(object)) return object.length;
        if ($.isPlainObject(object)) {
            var counter = 0;
            for (var key in object) counter++;
            return counter;
        }
        return 0;
    },

    /**
    生成唯一标识
    @method uniqueId
    @return {String} 唯一标识
    */
    uniqueId: (function () {
        var uid = new Date();
        return function () { return (uid++).toString(36); };
    })(),

    /**
    获取数组最后一个成员，数组为空时返回空
    @method getLast
    @param array {Array} 目标数组
    @return 数组的最后一个成员
    */
    getLast: function (array) {
        var length = array.length;
        return length ? array[length - 1] : null;
    },

    /**
    ES5-bind 标准绑定方法
    @method bind
    @param fn {Function} 待绑定函数
    @param that {Object} 要绑定到fn的上下文对象
    @return {Function} 绑定后的函数对象
    */
    bind: (function () {
        var slice = Array.prototype.slice;
        return function (fn, that) {
            //Ea.log(arguments);
            // arguments是一个类数组，它可以用arguments[index]的方式来取元素，但是又不支持array的slice方法，
            // 所以才用Array.prototype.slice.call的方法来实现slice的操作。
            // 可见slice里面用的是this[index]这种形式来遍历元素的，而这种形式正好也是arguments所支持的。
            // 所以这样是可以模拟arguments的slice方法。
            var self = fn,
                args = arguments.length > 2 ? slice.call(arguments, 2) : null,
                f = function () {
                };

            var bound = function () {
                var context = that, length = arguments.length;
                if (this instanceof bound) {
                    f.prototype = self.prototype;
                    context = new f;
                }
                var result = (!args && !length)
                    ? self.call(context)
                    : self.apply(context, args && length ? args.concat(slice.call(arguments, 0)) : args || arguments);
                return context == that ? result : context;
            };
            return bound;
        };
    })(),

    /**
    传递参数，传递多个参数时，要以数组方式传递
    // myFunction.pass('hello');
    // myFunction.pass(['peach', 'apple', 'orange']);
    @method pass
    @param fn {Function} 待绑定参数的函数
    @param args 数组参数（多参数）或单个参数
    @param bind {Object} 待绑定给fn的上下文对象
    @return {Function} 绑定后的函数对象
    */
    pass: function (fn, args, bind) {
        if (args != null) args = $.makeArray(args);
        //Ea.log(fn);
        return function () {
            return fn.apply(bind, args || arguments);
        };
    },

    /**
    延迟执行
    @method delay
    @param fn {Function} 待延迟执行的函数
    @param delay {Number} 延迟毫秒数
    @param bind {Object} 待绑定到fn的上下文对象
    @param args 待绑定到fn上的参数
    */
    delay: function (fn, delay, bind, args) {
        return setTimeout(Ea.pass(fn, (args == null ? [] : args), bind), delay);
    },

    /**
    序列化Json格式对象为字符串
    @method stringify
    @param obj {Object} 待序列化对象
    @return {string} 序列化后的字符串
    */
    stringify: (function () {
        // 默认采用浏览器内置支持
        return JSON.stringify;
    })(),

    /**
    判断对象是否是可枚举对象
    @method isEnumerable
    @param item
    */
    isEnumerable: (function () {
        var toString = Object.prototype.toString;
        return function (item) {
            return (item != null && typeof item.length == 'number' && toString.call(item) != '[object Function]');
        };
    })(),

    /**
    格式化文件大小
    @method formatFileSize
    @param bytesLength {Number} 字节长度
    @return {String} 格式化后的友好显示文本
    */
    formatFileSize: function (bytesLength) {
        return (bytesLength / 1000) + 'k';
    },

    /**
    从数组中移除指定项，item可以是数据，也可以是一个判断函数
    @method removeArray
    @param array {Array} 数组
    @param item 待移除的成员或判断成员是否移除的函数
    @return {Array} 移除后的数组
    */
    removeArray: function (array, item) {
        var i = array.length;
        if (typeof item === 'function') {
            for (; i--;) {
                if (item(array[i])) array.splice(i, 1);
            }
        } else {
            for (; i--;) {
                if (array[i] === item) array.splice(i, 1);
            }
        }
        return array;
    },

    /**
    在当前页面中查找指定名称的内嵌帧，找不到时返回null。
    @method findFrame
    @param name {String} 帧名称
    @return {HTMLElement} 找到的内嵌帧，找不到时返回null
    */
    findFrame: function (name) {

        // 递归查找指定名称的内嵌帧

        function recursiveFind(frames) {
            if (!frames) return null;

            var frame = frames[name];
            if (frame) return frame;

            var length = frames.length;
            for (var i = 0; i < length; i++) {
                frame = recursiveFind(frames[i].frames);
                if (frame) return frame;
            }

            return null;
        }

        return (top.name === name ? top : recursiveFind(top.frames, name));
    },

    /**
    转换字符串为整数，默认为10进制
    @method toInt
    */
    toInt: function (string, base) {
        return parseInt(string, base || 10);
    },

    /**
     * 截短字符串的中间部分，前后各保留指定字符数
     * @param {any} str
     * @param {any} beginLen
     * @param {any} endLen
     * @returns
     */
    truncateString: function (str, beginLen = 50, endLen = 10) {
        // 先处理非字符串/空值情况
        if (typeof str !== 'string' || str.length === 0) return str || '';

        const totalKeep = beginLen + endLen;
        // 字符串长度 ≤ 总保留长度，直接返回原字符串
        if (str.length <= totalKeep) return str;

        // 截取前beginLen个字符 + 省略号 + 后endLen个字符
        const prefix = str.slice(0, beginLen);
        const suffix = str.slice(-endLen);
        return `${prefix}...${suffix}`;
    },

    /**
     * 随机打乱顺序，支持数组或字符串
     * @param {any} arg
     */
    shuffle: function (arg) {
        if (arg === null || arg === undefined) return arg;

        let array;
        let isArray = false;
        if (typeof arg === 'string') {
            array = arg.split('');
        } else if (typeof arg === 'array') {
            array = arg;
            isArray = true;
        } else {
            throw 'Ea.shuffle isn\'t support ' + (typeof arg) + '.';
        }

        for (let i = array.length - 1; i > 0; i--) {
            const j = Math.floor(Math.random() * (i + 1));
            [array[i], array[j]] = [array[j], array[i]];
        }

        return isArray ? array : array.join('');
    }
};


/**
 * 调用系统API接口
 * @param {any} options {type,url,data,apiSuccess,apiError}
 */
Ea.api = function (options) {
    var ajaxOptions = {
        dataType: 'json',

        // 
        success: function (data, textStatus, xhr) {
            if (options.success) {
                options.success(data, textStatus, xhr);
                return;
            }

            if (data.HasErr) {
                if (options.apiError) options.apiError(data, textStatus, xhr);
                else {
                    if (!options.silent) {
                        Ea.alert({ html: '<code class="pre-wrapable">' + data.ErrMsg + '</code><p>' + (data.ErrId || '') + '</p>'});
                    }
                }
                return;
            }

            if (options.apiSuccess) options.apiSuccess(data.Data);
        },

        error: function (xhr, textStatus, errorThrown) {
            if (options.error) {
                options.error(xhr, textStatus, errorThrown);
                return;
            }

            if (!options.silent) {
                Ea.alert({ html: '<code class="pre-wrapable">' + errorThrown + '</code>' });
            }
        }
    };
    ajaxOptions = $.extend({}, options, ajaxOptions);
    return $.ajax(ajaxOptions);
}
