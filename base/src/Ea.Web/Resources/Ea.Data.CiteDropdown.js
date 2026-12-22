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
        expandKeywordGetter: null,
        currentIdGetter: null
    }, settings);

    var self = this,
        container = $(menuElement),
        current = -1,
        count = 0,
        input = null,
        dropdown = null,
        // 当前关键词与翻页状态
        keyword = '',
        offset = 0,
        previousOffset = 0,
        nextOffset = 0,
        hasNext = false,
        loading = false;

    /**
    当前是否允许展开下拉（不可编辑时为假）
    */
    this.enabled = true;

    // 数据选项（排除分页条）
    function dataItems() {
        return container.children('li.dropdown-item').not('.ea-cite-pager');
    }

    // 移除分页条
    function removePager() {
        container.children('li.ea-cite-pager').remove();
    }

    // 渲染分页条（作为表格最后一行：按数据列的 span 数生成相同数量的单元格，才会整宽且在菜单边框内）
    function renderPager() {
        removePager();
        if (offset <= 0 && !hasNext) {
            return;
        }

        var columns = 1;
        var firstItem = dataItems().first();
        if (firstItem.length > 0) {
            var spanCount = firstItem.children('span').length;
            if (spanCount > 0) {
                columns = spanCount;
            }
        }

        var pager = $('<li/>', {
            'class': 'dropdown-item ea-cite-pager'
        });
        var buttons = null;
        for (var i = 0; i < columns; i++) {
            var cell = $('<div/>', {
                'class': 'ea-cite-pager-cell'
            }).appendTo(pager);
            if (i === columns - 1) {
                buttons = $('<div/>', {
                    'class': 'ea-cite-pager-buttons'
                }).appendTo(cell);
            }
        }

        if (offset > 0) {
            $('<button/>', {
                type: 'button',
                'class': 'btn btn-outline-primary btn-sm ea-cite-prev',
                html: '&lt;',
                disabled: loading
            }).appendTo(buttons);
        }
        if (hasNext) {
            $('<button/>', {
                type: 'button',
                'class': 'btn btn-outline-primary btn-sm ea-cite-next',
                html: '&gt;',
                disabled: loading
            }).appendTo(buttons);
        }
        pager.appendTo(container);
    }

    // 点击选项即选中；点击分页按钮翻页（保持下拉展开）
    container.addClass('ea-cite-dropdown').on('click', function (event) {
        var target = $(event.target);
        if (target.closest('.ea-cite-prev').length > 0) {
            event.preventDefault();
            self.previous();
            return;
        }
        if (target.closest('.ea-cite-next').length > 0) {
            event.preventDefault();
            self.more();
            return;
        }

        var li = target.closest('li.dropdown-item');
        if (li.length === 0 || li.hasClass('ea-cite-pager')) {
            return;
        }
        var token = li.attr('data-token');
        // 先关闭下拉，避免选中回调（数据岛回写）影响展开状态
        self.hide();
        self.select(li.attr('data-id'), token === undefined ? li.text() : token);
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
        var lis = dataItems(),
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
        hasNext = false;
        loading = false;
    };

    /**
    应用查询结果
    @method update
    @param data {Object} 查询结果（Count、Items、Comment、Offset、PreviousOffset、NextOffset、HasNext）
    */
    this.update = function (data) {
        container.empty();
        current = -1;

        if (data.Count > 0) {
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
            return;
        }

        offset = data.Offset || 0;
        previousOffset = data.PreviousOffset || 0;
        nextOffset = data.NextOffset || 0;
        hasNext = data.HasNext === true;
        loading = false;
        count = dataItems().length;
        renderPager();
    };

    /**
    按当前编辑的选中值刷新选项的选中标记
    @method updateActive
    */
    this.updateActive = function () {
        var id = currentId();
        dataItems().each(function () {
            if ($(this).attr('data-id') === id) $(this).addClass('actived');
            else $(this).removeClass('actived');
        });
    };

    /**
    应用查询结果（关键词已变化时刷新选项）
    @method applyResult
    @param data {Object} 查询结果
    @param isChanged {Boolean} 结果是否变化
    */
    this.applyResult = function (data, isChanged) {
        if (isChanged !== false || count === 0) {
            self.update(data);
        } else if (data.Count === 0) {
            self.empty(data.Comment);
        } else {
            // 数据未变化时按当前选中值刷新标记
            self.updateActive();
        }
    };

    /**
    加载下一页选项
    @method more
    */
    this.more = function () {
        if (loading || !hasNext || !settings.query) {
            return;
        }
        loading = true;
        renderPager();
        settings.query(keyword, nextOffset);
    };

    /**
    加载上一页选项
    @method previous
    */
    this.previous = function () {
        if (loading || offset <= 0 || !settings.query) {
            return;
        }
        loading = true;
        renderPager();
        settings.query(keyword, previousOffset);
    };

    /**
    向下移动
    @method down
    */
    this.down = function () {
        count = dataItems().length;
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
        count = dataItems().length;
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
        var lis = dataItems();
        if (lis.length === 0) {
            return false;
        }

        var li = lis.get(current);
        if (li) {
            self.select($(li).attr('data-id'), $(li).attr('data-token'));
            return true;
        }
        return false;
    };

    /**
    展开下拉并加载选项
    @method refresh
    @param expand {Boolean} 是否由展开动作触发（为真时优先使用 expandKeywordGetter）
    */
    this.refresh = function (expand) {
        if (!self.enabled || !settings.query) {
            return;
        }

        var currentKeyword;
        if (expand && settings.expandKeywordGetter) {
            currentKeyword = settings.expandKeywordGetter();
        } else {
            currentKeyword = settings.keywordGetter ? settings.keywordGetter() : '';
        }
        currentKeyword = currentKeyword || '';

        if (currentKeyword === keyword && count > 0) {
            // 关键词无变化且已有选项：按当前选中值刷新标记，不重复查询
            self.updateActive();
            return;
        }

        keyword = currentKeyword;
        offset = 0;
        previousOffset = 0;
        nextOffset = 0;
        hasNext = false;
        loading = false;
        current = -1;
        self.empty('加载中 ...');
        settings.query(keyword, 0);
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
        // 兜底：确保菜单不残留 show 状态
        container.removeClass('show');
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
        // 点击下拉内部（如翻页按钮）不自动关闭，仅在外部点击时关闭
        dropdown = new bootstrap.Dropdown(input.get(0), { autoClose: 'outside' });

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

        // 展开时刷新选项（已选中值时按空关键词显示其它选项）
        input.parent().get(0).addEventListener('show.bs.dropdown', function () {
            self.refresh(true);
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

    // 构建空结果（保留本次请求的偏移，便于前端按翻页规则追加）
    function emptyFor(offset) {
        return {
            Count: 0,
            Items: [],
            Comment: emptyResult ? emptyResult.Comment : null,
            Offset: offset,
            NextOffset: offset,
            HasNext: false
        };
    }

    // 查询
    function query(keyword, offset) {
        keyword = keyword || '';
        offset = offset || 0;

        let key = keyword + '|' + offset;

        // 使用已有查询，不重复查
        let result = cache[key];
        if (result) {
            let isChanged = !(previousResult === result);
            previousResult = result;
            callback(result, isChanged);
            return;
        }

        // 避免重复空查询（关键词包含已知空关键词时必然为空）
        if (emptyResult) {
            let existed = false;
            $.each(emptyCache, function (emptyKeyword) {
                if (keyword.indexOf(emptyKeyword) >= 0) {
                    existed = true;
                    return false;
                }
            });

            if (existed) {
                let empty = emptyFor(offset);
                let isChanged = !(previousResult === empty);
                previousResult = empty;
                callback(empty, isChanged);
                return;
            }
        }

        params.k = keyword;
        params.off = offset;

        Ea.api({
            url: url + '?' + $.param(params),
            apiSuccess: function (data) {
                cache[key] = data;
                // 仅首页为空才代表该关键词没有任何结果，翻页越界的空结果不能写入空缓存
                if (data.Count === 0 && offset === 0) {
                    if (emptyResult === null) emptyResult = data;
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
         * @param {string} keyword 关键词
         * @param {number} offset 偏移量（已加载条数），默认 0
         */
        query: query
    };
};
