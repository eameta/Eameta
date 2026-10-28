/**
引用表单选快捷下拉组件，供引用表输入控件与动态表格引用列共用
@namespace Ea.Data
@class Ea.Data.CiteDropdown
@constructor
@param menuElement {jQuery} 下拉菜单容器（ul.dropdown-menu）
@param settings {Object} 配置
@param settings.onSelect {Function} 选中回调，参数为 (id, token)
@param settings.query {Function} 关键词查询回调，参数为 (keyword)
@param settings.keywordGetter {Function} 获取当前关键词
@param settings.currentIdGetter {Function} 获取当前选中数据Id（用于标记已选项）
*/
Ea.Data.CiteDropdown = function (menuElement, settings) {

    settings = $.extend({
        onSelect: null,
        query: null,
        keywordGetter: null,
        currentIdGetter: null
    }, settings);

    var self = this,
        container = $(menuElement),
        previousKeyword = null,
        current = -1,
        count = 0,
        input = null,
        dropdown = null;

    /**
    当前是否允许展开下拉（不可编辑时为假）
    */
    this.enabled = true;

    // 点击选项即选中
    container.addClass('ea-cite-dropdown').on('click', function (event) {
        if (event.target.tagName === 'LI') {
            var li = $(event.target), token = li.attr('data-token');
            self.select(li.attr('data-id'), token === undefined ? li.text() : token);
        }
    });

    // 当前选中数据Id
    function currentId() {
        return settings.currentIdGetter ? settings.currentIdGetter() : null;
    }

    // 高亮当前项
    function toCurrent() {
        if (current === -1) {
            // 指向本身
            return;
        }
        var lis = container.find('li'),
            li = lis.get(current);
        lis.each(function () { $(this).removeClass('hover'); });
        $(li).addClass('hover');
    }

    /**
    选中指定项
    @method select
    @param id {String} 数据Id
    @param token {String} 数据标志
    */
    this.select = function (id, token) {
        if (settings.onSelect) settings.onSelect(id, token);
    };

    /**
    清空选项并显示提示文本
    @method empty
    @param text {String} 提示文本
    */
    this.empty = function (text) {
        container.empty();
        $('<h6/>', {
            'class': 'dropdown-header',
            text: text || '<没有匹配的数据>'
        }).appendTo($('<li/>').appendTo(container));
        count = 0;
        current = -1;
    };

    /**
    应用查询结果
    @method update
    @param data {Object} 查询结果（Count、Items、Comment）
    */
    this.update = function (data) {
        if (data.Count > 0) {
            container.empty();
            $.each(data.Items, function () {
                var liOptions = {
                    'class': 'dropdown-item' + (this.Id === currentId() ? ' actived' : ''),
                    'data-id': this.Id,
                    'data-token': this.Token
                };
                if (this.TokenHtml) liOptions.html = this.TokenHtml;
                else liOptions.text = this.Token;

                $('<li/>', liOptions).appendTo(container);
            });
        } else {
            self.empty(data.Comment);
        }
        count = data.Count;
        current = -1;
    };

    /**
    应用查询结果（关键词已变化时刷新选项）
    @method applyResult
    @param data {Object} 查询结果
    @param isChanged {Boolean} 结果是否变化
    */
    this.applyResult = function (data, isChanged) {
        if (isChanged) self.update(data);
        else if (data.Count === 0) self.empty(data.Comment);
    };

    /**
    向下移动
    @method down
    */
    this.down = function () {
        if (count === 0) {
            current = -1;
        } else {
            current++;
            if (current >= count) {
                current = 0;
            }
        }
        toCurrent();
    };

    /**
    向上移动
    @method up
    */
    this.up = function () {
        if (count === 0) {
            current = -1;
        } else {
            current--;
            if (current < 0) {
                current = count - 1;
            }
        }
        toCurrent();
    };

    /**
    选中当前项
    @method selectIt
    @return {Boolean} 是否已选中
    */
    this.selectIt = function () {
        if (count === 0) {
            return false;
        }

        var li = container.children('li').get(current);
        if (li) {
            self.select($(li).attr('data-id'), $(li).attr('data-token'));
            return true;
        }
        return false;
    };

    /**
    展开下拉并加载选项
    @method refresh
    */
    this.refresh = function () {
        if (!self.enabled || !settings.query) {
            return;
        }

        var keyword = settings.keywordGetter ? settings.keywordGetter() : '';
        if (keyword === previousKeyword) {
            // 关键词无变化
            return;
        }

        self.empty('加载中 ...');
        previousKeyword = keyword;
        settings.query(keyword);
    };

    /**
    展开下拉
    @method show
    */
    this.show = function () {
        if (dropdown && !container.hasClass('show')) {
            dropdown.show();
        }
    };

    /**
    隐藏下拉
    @method hide
    */
    this.hide = function () {
        if (dropdown) {
            dropdown.hide();
        }
    };

    /**
    设置是否允许展开下拉
    @method setEnabled
    @param enabled {Boolean} 是否允许
    */
    this.setEnabled = function (enabled) {
        self.enabled = enabled !== false;
        if (input) {
            if (self.enabled) {
                input.attr('data-bs-toggle', 'dropdown');
            } else {
                // 不可编辑时，禁用点击展开
                input.removeAttr('data-bs-toggle');
                if (dropdown) {
                    dropdown.hide();
                }
            }
        }
    };

    /**
    绑定输入框（含展开、关键词查询、键盘导航）
    @method bind
    @param ownerInput {jQuery} 输入框
    @param options {Object} 配置
    @param options.onEnter {Function} 回车处理回调，参数为是否已选中
    @param options.onBlur {Function} 失焦回调
    */
    this.bind = function (ownerInput, options) {
        options = $.extend({
            onEnter: null,
            onBlur: null
        }, options);

        input = $(ownerInput);
        input.attr('data-bs-toggle', 'dropdown');
        dropdown = new bootstrap.Dropdown(input.get(0));

        input.on('input', $.debounce(500, function () {
            if (!self.enabled) {
                return;
            }
            self.show();
            self.refresh();
        }));

        input.on('keydown', function (event) {
            if (!self.enabled) {
                return;
            }

            if (event.which === 38) {
                // 上
                self.up();
            } else if (event.which === 40) {
                // 下
                self.show();
                self.down();
            } else if (event.which === 13) {
                // 回车选中
                var selected = self.selectIt();
                if (options.onEnter) options.onEnter(selected);
                if (selected) {
                    setTimeout(function () { self.hide(); }, 100);
                }
            }
        });

        input.on('blur', function () {
            if (options.onBlur) options.onBlur();
        });

        // 展开时刷新选项
        input.parent().get(0).addEventListener('show.bs.dropdown', function () {
            self.refresh();
        });
    };
};

/**
 * 引用单表查询器
 * @class Ea.Data.SiciteInquiry
 * @constructor
 * @param url {String} 查询地址
 * @param params {Object} 查询参数
 * @param callback {Function} 查询结果回调，参数为 (data, isChanged)
 */
Ea.Data.SiciteInquiry = function (url, params, callback) {

    let cache = {};
    let emptyResult = null, emptyCache = {};
    let previousResult = null;

    // 查询
    function query(keyword) {
        keyword = keyword || '';

        // 使用已有查询，不重复查
        let result = cache[keyword];
        if (result) {
            let isChanged = !(previousResult === result);
            previousResult = result;
            callback(result, isChanged);
            return;
        }

        // 避免重复空查询
        if (emptyResult) {
            let existed = false, isEq = false;
            if (emptyCache[keyword]) {
                // 关键词相同
                existed = true;
                isEq = true;
            } else {
                // 关键词包含
                $.each(emptyCache, function (key, value) {
                    if (keyword.indexOf(key) >= 0) {
                        existed = true;
                        return false;
                    }
                });
            }
            
            if (existed) {
                if (!isEq) emptyCache[keyword] = true;
                let isChanged = !(previousResult === emptyResult);
                previousResult = emptyResult;
                callback(emptyResult, isChanged);
                return;
            }
        }

        params.k = keyword;

        Ea.api({
            url: url + '?' + $.param(params),
            apiSuccess: function (data) {
                cache[keyword] = data;
                if (data.Count === 0) {
                    if(emptyResult === null) emptyResult = data;
                    emptyCache[keyword] = true;
                }
                previousResult = data;
                callback(data, true);
            }
        });
    }

    return {
        /**
         * 用关键词查询
         */
        query: query
    };
};
