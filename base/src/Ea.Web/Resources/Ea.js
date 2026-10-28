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
     * 获取指定标识的页面Url（用JavacriptKeyPageAttribute标记的页面）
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
    HTML转义
    @method escapeHtml
    @param text {string} 待转义文本
    */
    escapeHtml: function (text) {
        if (text == null) return '';
        return String(text).replace(/[&<>"']/g, function (ch) {
            return {
                '&': '&amp;',
                '<': '&lt;',
                '>': '&gt;',
                '"': '&quot;',
                "'": '&#39;'
            }[ch];
        });
    },

    /**
    排版，将换行转换为&lt;br&gt;，将空格转换为&amp;nbsp;
    @method typeset
    @param text {string} 待排版文本
    @return 排版后文本
    */
    typeset: function (text) {
        if (!text) return text;
        return Ea.escapeHtml(text).replace(/(\r\n)|\n|\r|(\u0085)|(\u2028)|(\u2029)/g, "<br>")
            .replace(/ /g, '&nbsp;');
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

        let result = text;
        for (let i = 1, length = arguments.length; i < length; i++) {
            let argument = arguments[i];
            //log.debug(argument);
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
            let counter = 0;
            for (let key in object) counter++;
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
            //log.debug(arguments);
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
        //log.debug(fn);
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
    },

    /**
     * 参数为布尔值时，在body上设置beforeunload的标记属性；无参数时，返回布尔值，判断body上的属性值是否为1，否则为假
     */
    beforeUnload: function (on) {
        // 无参数时，作为 Getter，返回布尔值
        if (on === undefined) {
            return $(document.body).attr('ea-beforeunload') === '1';
        }

        // 有参数时，作为 Setter，根据布尔值设置属性
        if (on) {
            $(document.body).attr('ea-beforeunload', '1');
        } else {
            $(document.body).removeAttr('ea-beforeunload');
        }
    },

    /**
     * 注册待清理对象
     * @param {any} inst
     */
    addDestroy: function (inst) {
        if (!window.ea_destories) {
            window.ea_destories = new Set();
        }
        if (!inst || (typeof inst.destroy !== 'function')) {
            console.warn('[addDestroy] 对象未实现destroy方法，注册无效');
            return;
        }
        window.ea_destories.add(inst);
    },

    /**
     * 从注册表中移除单个对象（供实例自身调用）
     * @param {any} inst
     */
    removeDestroy: function (inst) {
        if (window.ea_destories) {
            window.ea_destories.delete(inst);
        }
    },

    /**
     * 调用页面的清理动作，清理已注册的需要清理的对象
     */
    destroy: function () {
        if (!window.ea_destories) return;

        // 使用 Array.from 复制一份，防止遍历时删除影响迭代
        const items = Array.from(window.ea_destories);
        for (const item of items) {
            try {
                if (item && typeof item.destroy === 'function') {
                    item.destroy();
                }
                // 如果对象已清理，建议从集合中移除（但 destroy/stop 内部可能自己调用 removeDestroy）
            } catch (e) {
                console.warn('[cleanup ea_destories] 清理实例失败:', e);
            }
        }
        // 清空集合
        window.ea_destories.clear();
    }
};
