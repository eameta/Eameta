/**
页面工具类
@class Ea.Page
@static
**/
Ea.Page = new (function () {
    var accessor = null;

    /**
    启动页面
    @method start
    @param $accessor {Ea.PageAccessor} 页面存取器，比如{{#crossLink "Ea.PageAccessor.MdiController"}}{{/crossLink}}
    */
    this.start = function ($accessor) {
        accessor = $accessor;
    };

    /**
    获取页面存取器
    @method getAccessor
    @return {Object} 页面存取器，比如{{#crossLink "Ea.PageAccessor.MdiController"}}{{/crossLink}}
    **/
    this.getAccessor = function () { return accessor; };

})();

/**
 * 页面信息（新）
 */
Ea.Page2 = function () {
    let _title;
    let _content;

    return {
        /**
         * 获取页面标题
         */
        get title() { return _title; },
        /**
         * 设置页面标题
         */
        set title(value) { _title = value; },
        /**
         * 获取页面内容
         */
        get content() { return _content; },
        /**
         * 设置页面内容
         */
        set content(value) { _content = value; }
    };
};

/**
 * 页面栈
 */
Ea.Pages = (function () {

    let pages = [];
    // 父页面存取器（用于多标签框架）
    let parentAccessor;
    // 无显式请求模式使用的参数名
    let requestFreeParamName;
    // 页面body
    let pagebody;
    // 页面主区域，主表单
    let main, mainForm;
    // 启用缓存
    let enableCache = false;
    // 缓存
    let caches = {};
    // 暂存当前表单值
    let currentForm;
    // 暂存当前滚动值
    let currentScrolls;
    // 暂存当前其它状态值
    let currentData;
    // 历史回退时的当前页面信息（回退时有效）
    let historyPage;

    // 页面主面板的局部刷新目标（与后端 Control.IsRenderNormally 中的特判对应）
    const MAIN_TARGET = 'main';
    // 文档根的局部刷新目标（与后端 Control.CLIENT_ID_SPLITTER_STR 对应）
    const DOCUMENT_ROOT_TARGET = '_';
    // 页面级局部刷新标记参数名（与后端 WebUtil.QUERY_PARAM_PAGE_LEVEL 对应）
    const PAGE_LEVEL_PARAM_NAME = '_ppl_';
    // 页面级局部刷新响应首部的标题区前缀（与后端 WebUtil.PARTIAL_TITLE_PREFIX 对应）
    const TITLE_LINE_PREFIX = 'EA-TITLE:';
    // 链接上的页面级声明属性（与后端 WebUtil.ATTRIBUTE_EA_PAGE_LEVEL 对应）
    const ATTRIBUTE_PAGE_LEVEL = 'ea-page-level';

    /**
     * 刷新目标是否为页面级（以main为目标或文档根），页面级刷新会更新浏览器地址和标题
     * @param {String} target 刷新目标，没有则为main
     * @returns {Boolean}
     */
    function isPageLevelTarget(target) {
        return !target || target === MAIN_TARGET || target === DOCUMENT_ROOT_TARGET;
    }

    /**
     * 设置当前form值
     * @param {String} name
     * @param {String} value
     */
    function form(name, value) {
        if (!currentForm) {
            currentForm = {};
        }

        // 单个JSON对象，批量赋值
        if (typeof name === 'object' && name !== null) {
            const obj = name;
            for (const key in obj) {
                if (obj.hasOwnProperty(key)) {
                    currentForm[key] = obj[key];
                }
            }
            return this;
        }

        // name + value单字段赋值
        currentForm[name] = value;
        // 确保csrf（不从表单获取，因为不一定有表单）
        if (!currentForm['CSRF__TOKEN']) {
            currentForm['CSRF__TOKEN'] = $('main[ea-page]').attr('ea-csrf-token');
        }
        return this;
    }

    /**
     * 记录当前可滚动控件，当压栈时会记在这些控件的滚动位置
     * @param {any} id
     */
    function scroll(id) {
        if (!currentScrolls) {
            currentScrolls = {};
        }
        currentScrolls[id] = true;
    }

    /**
     * 设置页面运行状态数据（运行状态数据用于存放页面的一些状态，比如滚动位置、高亮行等等）
     * @param {String} owner  数据拥有者
     * @param {String} key 键
     * @param {Object} value 值
     * @returns
     */
    function setRunStat(owner, key, value) {
        //debugger;
        var set = (currentData ? currentData : (currentData = {}))[owner];
        if (!set) currentData[owner] = set = {};
        set[key] = value;
    };

    /**
     * 获取当前页面的当前运行状态数据（运行状态数据用于存放页面的一些状态，比如滚动位置、高亮行等等）
     * @param {any} owner 数据拥有者
     * @param {any} key 键
     * @returns
     */
    function getRunStat(owner, key) {
        if (!currentData) return null;

        var set = currentData[owner];
        return set ? set[key] : null;
    };

    /**
     * 获取当前页面的历史运行状态数据（运行状态数据用于存放页面的一些状态，比如滚动位置、高亮行等等）
     * @param {any} owner 数据拥有者
     * @param {any} key 键
     * @returns
     */
    function getHistoryRunStat(owner, key) {
        if (!historyPage) return null;

        // 使用当前页面的历史页面信息
        var historySet = historyPage.data ? historyPage.data[owner] : null;
        return historySet ? historySet[key] : null;
    };

    /**
     * 加入历史页面
     * @param {any} src
     * @param {any} title
     */
    function addHistory(src, title) {
        let page = new Ea.Page2();
        page.src = src;
        page.title = title;
        add(page);
    }

    /**
     * 加入页面到路径栈
     * @param {any} page
     */
    function add(page) {
        if (!page) {
            page = new Ea.Page2();
            page.title = main.attr('ea-page-title');
            page.src = main.attr('ea-page-src');

            page.form = $.extend({}, currentForm);
            currentForm = null;

            page.scroll = {
                top: $(document).scrollTop(),
                left: $(document).scrollLeft(),
                children: getChildrenScrolls()
            };
            currentScrolls = null;

            page.data = currentData;
            currentData = null;
        }
        page.addAt = new Date();
        //console.debug(page);
        pages.push(page);

        function getChildrenScrolls() {
            if (!currentScrolls || $.isEmptyObject(currentScrolls)) return {};
            var results = {};
            $.each(currentScrolls, function (id) {
                const el = $('#' + id);
                results[id] = {
                    top: el.scrollTop(),
                    left: el.scrollLeft()
                };
            })
            return results;
        }
    }

    /**
     * 去掉历史栈中最近的一项
     */
    function removeHistory() {
        pages.pop();
    }

    /**
     * 回退页面
     * @targetPage 回退的目标页面，为空则回退一次
     * @returns 是否已回退
     */
    function back(targetPage) {
        let page;
        if (targetPage) {
            // 回退到目标页面为止
            do {
                page = pages.pop();
                if (!page && pages.length === 0) {
                    page = null;
                    break;
                }
            } while (page && page != targetPage);
        } else {
            // 回退一次
            page = pages.pop();
        }

        // 如果没有可回退的页面
        if (!page) {
            // 返回一个 resolved 的 Promise，值为 false，表示“无回退动作发生”
            return Promise.resolve(false);
        }

        historyPage = page;

        // 有缓存内容时，优先使用
        if (page.content) {
            // 刷新内容（回退到上一页属于页面级刷新）
            refresh(page.src, page.content, null, true);
            // 返回 resolved Promise，表示成功
            return Promise.resolve(true);
        }

        // 请求方式，get或post
        if (page.form && !$.isEmptyObject(page.form)) {
            return post(page.src, page.form)
                .fail(function (jqXHR, textStatus, errorThrown) {
                    // 失败时恢复
                    add(page);
                    resumeBackBtn();
                });
        } else {
            return get(page.src)
                .fail(function (jqXHR, textStatus, errorThrown) {
                    // 失败时恢复
                    add(page);
                    resumeBackBtn();
                });
        }
    }

    /**
     * 获取缓存的页面
     * @param {any} url
     */
    function getCache(url) {
        if (!enableCache) return null;
        return caches[url];
    }

    /**
     * 缓存当前页面内容，按路径缓存，可高效恢复已加载页面，适合文档类应用
     * @param {String} url
     * @param {String} html
     */
    function setCache(url, html) {
        if (!enableCache) return;
        caches[url] = html;
    }

    /**
     * 分析路径，处理其中的无显式请求模式使用的参数和值，返回有参数和无参数的路径
     * @param {String} url
     * @param {String} target 目标，没有则为main
     * @param {Boolean} pageLevel 是否按页面级处理（更新浏览器地址和标题），没有则按目标判断
     * @returns {Object} {with:有参数的路径, without:无参数的路径, pageLevel:是否页面级}
     */
    function parseUrl(url, target, pageLevel) {
        const paramName = requestFreeParamName;
        const value = target ? target : MAIN_TARGET;
        const isPageLevel = (pageLevel === undefined || pageLevel === null) ? isPageLevelTarget(target) : !!pageLevel;

        // 分离 hash 部分
        const hashIndex = url.indexOf('#');
        const hash = hashIndex !== -1 ? url.slice(hashIndex) : '';
        const base = hashIndex !== -1 ? url.slice(0, hashIndex) : url;

        // 分离路径和查询字符串
        const queryIndex = base.indexOf('?');
        const path = queryIndex !== -1 ? base.slice(0, queryIndex) : base;
        const search = queryIndex !== -1 ? base.slice(queryIndex + 1) : '';

        const params = new URLSearchParams(search);
        const hasParam = params.has(paramName);
        const hasPageLevelParam = params.has(PAGE_LEVEL_PARAM_NAME);

        // 生成 with 版本（设置/替换参数值，页面级时带上页面级标记）
        params.set(paramName, value);
        if (isPageLevel) params.set(PAGE_LEVEL_PARAM_NAME, '1');
        const withQuery = params.toString();
        const withUrl = path + (withQuery ? '?' + withQuery : '') + hash;

        // 生成 without 版本（不带平台内部的局部刷新参数）
        if (hasParam || hasPageLevelParam) {
            params.delete(paramName);
            params.delete(PAGE_LEVEL_PARAM_NAME);
            const withoutQuery = params.toString();
            const withoutUrl = path + (withoutQuery ? '?' + withoutQuery : '') + hash;
            return { with: withUrl, without: withoutUrl, pageLevel: isPageLevel };
        } else {
            // 原本没有该参数，without 就是原 URL
            return { with: withUrl, without: url, pageLevel: isPageLevel };
        }
    }

    /**
     * 刷新Main的内容，可能是要更新的Html，也可能只是需要执行的指令
     * @param {String} url 地址
     * @param {any} html
     * @param {any} target 要更新的目标，没有则为main
     * @param {Boolean} pageLevel 是否页面级刷新（更新浏览器标题）
     */
    function refresh(url, html, target, pageLevel) {
        if (!html || html === '') return;

        // 页面级局部刷新时，响应首部带有页面标题区（标题行 + 空行分隔，类似HTTP协议）
        let titleFromLine = null;
        if (html.indexOf(TITLE_LINE_PREFIX) === 0) {
            let titleEnd = html.indexOf('\n');
            if (titleEnd < 0) {
                titleFromLine = html.substring(TITLE_LINE_PREFIX.length).replace(/\r$/, '');
                html = '';
            } else {
                titleFromLine = html.substring(TITLE_LINE_PREFIX.length, titleEnd).replace(/\r$/, '');
                // 跳过标题行与正文之间的空行
                let contentStart = titleEnd + 1;
                while (contentStart < html.length && (html.charAt(contentStart) === '\r' || html.charAt(contentStart) === '\n')) {
                    contentStart++;
                }
                html = html.substring(contentStart);
            }
            // 更新浏览器标题
            if (titleFromLine) document.title = titleFromLine;
            // 没有正文时不做任何更新，避免删除目标控件
            if (html === '') return;
        }

        // 关闭弹出的对话框
        $('div.modal').each(function () {
            try {
                let modal = bootstrap.Modal.getOrCreateInstance(this);
                modal.hide();
                modal.dispose();
            }
            catch (e) {
                // 忽略错误，modal.dispose()可能报undefined错误
            }
        });

        if (html.charAt(0) === '{') {
            // Json返回值
            let json = JSON.parse(html);
            let action = json.action;
            if (action) {
                if (action === 'Return') {
                    // 按钮的标准回退
                    back().then(function (success) {
                        if (!success) {
                            // 无回退时，执行替代动作
                            reload();
                        }
                    });
                }
                else if (action === 'Reset') {
                    // 重置
                    reset();
                }
                else if (action === 'Reload') {
                    // 重载
                    reload();
                }
                else if (action === "Redirect") {
                    // 跳转
                    if (json.top) {
                        // 顶层框架跳转
                        top.document.location = json.url;
                    } else {
                        // 普通跳转
                        if (json.history) {
                            // 历史压栈
                            add();
                        }
                        if (json.data) {
                            post(json.url, json.data);
                        } else {
                            get(json.url);
                        }
                    }
                }
                else if (action === "CloseModal") {
                    // 关闭当前对话框
                    Ea.closeModal(json.followupAction);
                }
                else if (action === "Func") {
                    // 执行预定义的函数
                    let fun = window[json.name];
                    if (fun) {
                        let delay = json.delay;
                        if (delay) {
                            // 延迟执行
                            setTimeout(function () { fun(json.args); }, delay);
                        } else {
                            fun(json.args);
                        }
                    }
                    else {
                        endLoading();
                        Ea.toast('未找到函数：' + json.name);
                    }
                }
                else if (action === 'Toast') {
                    // 微提醒
                    endLoading();
                    Ea.toast(json.text);
                }
                else if (action === 'Sos.DoneAndJump') {
                    // SOS页面，执行并跳转
                    Ea.SosDoneAndJump(json.url, json.redirectUrl);
                }
            }
        } else {
            // 普通html返回值

            // 销毁旧对象
            Ea.destroy();

            if (target === '_') {
                // pageRoot
                invokeUnloadEvents(main);
                // 更新pageRoot（用标记定位）
                let mark = $('<div style="display:none"/>');
                pageRoot.after(mark);
                pageRoot.remove();
                mark.after(html);
                mark.remove();
            } else if (target) {
                // 指定目标容器控件
                if (typeof target === 'string') target = $('#' + target);
                // 执行退出函数
                invokeUnloadEvents(target);
                // 更新指定目标（用标记定位）
                let mark = $('<div style="display:none"/>');
                target.after(mark);
                target.remove();
                mark.after(html);
                mark.remove();
                processA();
            } else {
                // main
                // 执行退出函数
                invokeUnloadEvents(main);
                // 更新main（用标记定位）
                let mark = $('<div style="display:none"/>');
                main.after(mark);
                main.remove();
                mark.after(html);
                mark.remove();
            }
            // 页面级刷新时，没有标题区时从新内容里取页面标题兜底（整页刷新时main上带有ea-page-title）
            if (pageLevel && !titleFromLine) {
                let newPageTitle = $('main[ea-page]').attr('ea-page-title');
                if (newPageTitle) document.title = newPageTitle;
            }
            setCache(url, html);
        }
    }

    /**
     * 触发卸载事件
     * @param {any} target
     */
    function invokeUnloadEvents(target) {
        let unloadEventsString = target.attr('ea-unload-events');
        if (unloadEventsString) {
            let unloadEvents = unloadEventsString.split(',');
            for (let i = 0, length = unloadEvents.length; i < length; i++) {
                let unloadEvent = unloadEvents[i], fn = window[unloadEvent];
                if (fn) {
                    delete window[unloadEvent];
                    fn();
                }
            }
        }
    }

    /**
     * 显示加载中
     */
    function showLoading(target) {
        try {
            if (typeof target === 'string') target = $('#' + target);

            if (target && target.length > 0) {
                target.trigger('ealoading');
            } else {
                main.trigger('ealoading');
            }
        } catch (e) {
            console.error(e);
        };
    }

    /**
     * 结束显示加载中
     */
    function endLoading(target) {
        try {
            if (typeof target === 'string') target = $('#' + target);

            if (target && target.length > 0) {
                targe.trigger('ealoadingend');
            } else {
                main.trigger('ealoadingend');
            }
        } catch (e) { };
    }

    /**
     * GET方式跳转页面
     * @param {any} url
     * @param {Function} callback 回调
     * @param {String} target 刷新目标
     * @param {Object} options 选项，{pageLevel:true} 强制按页面级处理（更新浏览器地址和标题）
     * @returns ajax
     */
    function get(url, callback, target, options) {
        // 未显式指定时按刷新目标判断是否页面级
        let pageLevel = (options && options.pageLevel !== undefined) ? !!options.pageLevel : undefined;
        let urls = parseUrl(url, target, pageLevel);

        // 处理缓存
        let cachedHtml = getCache(urls.with);
        if (cachedHtml) {
            // 页面级刷新时才更新浏览器地址
            if (urls.pageLevel) history.replaceState({}, '', urls.without);
            refresh(urls.with, cachedHtml, target, urls.pageLevel);
            return Ea.createMockJqXHR();
        }

        showLoading(target);
        return $.get(urls.with, function (res) {
            // 页面级刷新时才更新浏览器地址
            if (urls.pageLevel) history.replaceState({}, '', urls.without);
            refresh(urls.with, res, target, urls.pageLevel);
        }).fail(function (jqXHR, textStatus, errorThrown) {
            // 失败时恢复
            endLoading(target);
            Ea.toast('服务端报错：' + (errorThrown || textStatus) + '，请稍后重试！');
        });
    }

    // 等待后台动作完成后再提交的挂起动作（等待期间重复发起时复用，避免重复提交）
    let pendingSubmitPost = null;
    let pendingSubmitPostBack = null;

    /**
    提交前需要等待完成的后台动作（文件上传、数据岛与服务端交互）
    @return {Array} 待等待的 Promise 集合，无则为空数组
    */
    function collectSubmitWaits() {
        let waits = [];
        if (Ea.UI && Ea.UI.Uploader && Ea.UI.Uploader.isUploading()) {
            waits.push(Ea.UI.Uploader.waitUploads());
        }
        if (Ea.Data && Ea.Data.Island && Ea.Data.Island.isSyncing && Ea.Data.Island.isSyncing()) {
            waits.push(Ea.Data.Island.waitSyncs());
        }
        return waits;
    }

    /**
     * POST方式跳转页面
     * @param {any} url
     * @param {any} data
     * @param {Function} callback 回调
     * @param {Object} options 选项，{pageLevel:false} 强制按非页面级处理（不更新浏览器地址和标题）
     * @returns ajax
     */
    function post(url, data, callback, options) {
        // 有文件正在上传或数据岛正在与服务端交互时，先显示加载条，待其完成后重新执行提交动作
        let waits = collectSubmitWaits();
        if (waits.length > 0) {
            if (pendingSubmitPost) return pendingSubmitPost;

            showLoading();
            pendingSubmitPost = Promise.all(waits).then(function () {
                pendingSubmitPost = null;
                // 关闭等待期间的加载条（紧随的提交流程会重新显示）
                endLoading();
                return post(url, data, callback, options);
            });
            return pendingSubmitPost;
        }

        let urls = parseUrl(url, null, (options && options.pageLevel !== undefined) ? !!options.pageLevel : undefined);
        showLoading();
        return $.post(urls.with, data, function (res) {
            // 页面级刷新时才更新浏览器地址
            if (urls.pageLevel) history.replaceState({}, '', urls.without);
            refresh(urls.with, res, null, urls.pageLevel);
        }).fail(function (jqXHR, textStatus, errorThrown) {
            // 失败时恢复
            endLoading();
            Ea.toast('服务端报错：' + (errorThrown || textStatus) + '，请稍后重试！');
        });
    }

    /**
     * 局部更新，用get方式获取并更新
     * @param {any} targetEl 待局部更新控件
     */
    function getBack(targetId) {
        let urls = parseUrl(main.attr('ea-page-src'), targetId);
        get(urls.without, null, targetId);
    }

    /**
     * 回发
     * @param {any} invoker
     * @param {any} uniqueId
     * @param {any} argument
     * @param {Object} options 选项，{pageLevel:true/false} 强制指定是否页面级（更新浏览器地址和标题）
     * @returns
     */
    function postBack(invoker, uniqueId, argument, options) {
        //debugger;
        let invokerEl = typeof (invoker) === 'string' ? $('#' + invoker) : $(invoker);
        // 无表单或无主页面
        if (mainForm.length === 0 || main.length === 0) return;

        // 找最近的局部刷新面板
        let partialEl = invokerEl.closest('*[ea-partial]');

        // 有文件正在上传或数据岛正在与服务端交互时，先显示加载条，待其完成后重新执行提交动作
        let waits = collectSubmitWaits();
        if (waits.length > 0) {
            if (pendingSubmitPostBack) return pendingSubmitPostBack;

            showLoading(partialEl);
            pendingSubmitPostBack = Promise.all(waits).then(function () {
                pendingSubmitPostBack = null;
                // 关闭等待期间的加载条（紧随的提交流程会重新显示）
                endLoading(partialEl);
                return postBack(invoker, uniqueId, argument, options);
            });
            return pendingSubmitPostBack;
        }

        let action = main.attr('ea-page-src'), isPartial = false;

        // 找到局部刷新面板时用局部刷新面板
        // 没有找到局部刷新面板时，用主面板
        if (partialEl.length > 0) {
            isPartial = true;
            // 触发提交事件
            if (!invokeSubmitEvents(partialEl)) return;
        } else {
            // 触发提交时间
            if (!invokeSubmitEvents(main)) return;
        }

        // 设置事件触发参数
        let eventInput = $('#__EVENT');
        if (eventInput.length > 0)
            eventInput.val(uniqueId ? (argument || '') + '@' + uniqueId : '');

        // 局部刷新面板内的回发不是页面级，主面板的回发是页面级，可由选项强制指定
        let pageLevel = (options && options.pageLevel !== undefined) ? !!options.pageLevel : undefined;
        let urls = parseUrl(action, isPartial ? partialEl.get(0).id : null, pageLevel);
        showLoading(partialEl);
        return $.post(urls.with, mainForm.serialize(), function (res) {
            // 页面级刷新时才更新浏览器地址
            if (urls.pageLevel) history.replaceState({}, '', urls.without);
            refresh(urls.with, res, isPartial ? partialEl : null, urls.pageLevel);
        }).fail(function (jqXHR, textStatus, errorThrown) {
            // 失败时
            Ea.toast('服务端报错：' + (errorThrown || textStatus) + '，请稍后重试！');
        }).always(function (jqXHR, textStatus, errorThrown) {
            // 关闭加载条
            endLoading(partialEl);
        });
    }

    /**
     * 重置当前页面（重新按照页面最初进入的方式重新进入本页）
     */
    function reset() {
        if (main.length === 0) return;
        get(main.attr('ea-page-src'));
        // 如果post方式进入，就需要记在初始的form内容，然后调用post
    }

    // 全局对象，用于记录所有已经加载过的脚本
    const loadedScriptsGlobal = {};
    /**
     * 加载所有脚本，全部加载完成后执行回调函数
     * @param {any} scriptUrls
     * @param {any} callback
     */
    function loadScripts(scriptUrls, callback) {
        let scriptsToLoad = 0;
        const scriptPromises = [];

        scriptUrls.forEach(url => {
            if (loadedScriptsGlobal[url]) {
                // 如果脚本已经加载过，直接返回一个已解决的 Promise
                scriptPromises.push(Promise.resolve());
            } else {
                scriptsToLoad++;
                const promise = new Promise((resolve, reject) => {
                    const script = document.createElement('script');
                    script.src = url;
                    script.onload = () => {
                        loadedScriptsGlobal[url] = true;
                        resolve();
                    };
                    script.onerror = () => {
                        console.error(`Failed to load script: ${url}`);
                        reject(new Error(`Failed to load script: ${url}`));
                    };
                    document.head.appendChild(script);
                });
                scriptPromises.push(promise);
            }
        });

        // 当所有 Promise 都解决时执行回调函数
        Promise.all(scriptPromises)
            .then(() => {
                callback();
            })
            .catch(error => {
                console.error('Some scripts failed to load:', error);
            });
    }

    /**
     * 绑定退出事件
     * @param {any} invoker 发起本方法的DOM元素或元素Id，如：按钮或链接。为空则处理为main
     * @param {any} fnName 提交事件函数名称
     * @returns
     */
    function bindUnloadEvent(invoker, fnName) {
        let target;
        if (invoker === null) {
            target = $('main[ea-page]');
        } else {
            let invokerEl = $(typeof (invoker) === 'string' ? document.getElementById(invoker) : invoker);
            // 目前优先取局部请求控件
            target = invokerEl.closest('*[ea-partial]');
            if (target.length === 0) {
                // 其次取页面根
                target = invokerEl.closest('main[ea-page]');
            }
        }
        // 没找到目标
        if (target.length === 0) return;

        let unloadEvents = target.attr('ea-unload-events');
        unloadEvents = unloadEvents ? unloadEvents + ',' + fnName : fnName;
        target.attr('ea-unload-events', unloadEvents);
    }

    /**
     * 绑定表单提交事件
     * @param {any} invoker 发起本方法的DOM元素或元素Id，如：按钮或链接。为空则处理为main
     * @param {any} fnName 提交事件函数名称
     * @returns
     */
    function bindSubmitEvent(invoker, fnName) {
        let target;
        if (invoker === null) {
            target = $('main[ea-page]');
        } else {
            let invokerEl = $(typeof (invoker) === 'string' ? document.getElementById(invoker) : invoker);
            // 目前优先取局部请求控件
            target = invokerEl.closest('*[ea-partial]');
            if (target.length === 0) {
                // 其次取页面根
                target = invokerEl.closest('main[ea-page]');
            }
        }
        // 没找到目标
        if (target.length === 0) return;

        let submitEvents = target.attr('ea-submit-events');
        submitEvents = submitEvents ? submitEvents + ',' + fnName : fnName;
        //#if DEBUG
        //log.debug('submitEvents: ' + submitEvents);
        //#endif
        target.attr('ea-submit-events', submitEvents);
    }

    /**
     * 调用提交事件
     * @param {any} formElement
     * @returns
     */
    function invokeSubmitEvents(formElement) {
        let submitEventsString = formElement.attr('ea-submit-events');
        if (!submitEventsString) return true;

        let submitEvents = submitEventsString.split(',');
        for (let i = 0, length = submitEvents.length; i < length; i++) {
            let submitEvent = submitEvents[i],
                fn = window[submitEvent];
            if (fn && !fn()) {
                return false;
            }
        }

        return true;
    }

    /**
     * 重载本页（按当前方式重新进入本页）
     */
    function reload() {
        if (mainForm.length > 0) {
            return postBack(mainForm.get(0));
        } else {
            return get(main.attr('ea-page-src'));
        }
    }




    let reloadBtn = null;
    /**
     * 创建重载按钮（由每个页面调用）
     */
    function buildReloadBtn() {

        let titleContainer = $('div.ea-mdihead>div.title');
        // 没有找到页头标题区，不创建
        if (titleContainer.length === 0) return;

        reloadBtn = $('<button/>', {
            type: 'button',
            'class': 'ea-btn-reload',
            'title': '重新加载本页',
            click: function () {
                // 禁用按钮
                reloadBtn.attr('disabled', null);
                reload()
                    .always(function (jqXHR, textStatus, errorThrown) {
                        // 恢复按钮
                        reloadBtn.removeAttr('disabled');
                    });
            }
        }).prependTo(titleContainer);
    }





    let backBtn = null;
    /**
     * 创建回退按钮（由每个页面调用）
     */
    function buildBackBtn() {
        // 历史页面为空，不创建
        if (pages.length === 0) return;

        let titleContainer = $('div.ea-mdihead>div.title');
        // 没有找到页头标题区，不创建
        if (titleContainer.length === 0) return;
        let dropdown = $('<div class="dropdown" style="position:relative;z-index:3"/>').prependTo(titleContainer);

        let previous = pages[pages.length - 1];
        backBtn = $('<button/>', {
            type: 'button',
            'class': 'ea-btn-back',
            'title': '点击可回退到：' + previous.title + '，右键可选择回退历史目标',
            click: function (e) {
                if (e.button === 0) { // 确认是左键点击
                    backBtn.attr('disabled', null);
                    back()
                        .always(function () {
                            backBtn.removeAttr('disabled');
                        });
                }
            }
        }).prependTo(dropdown);

        // 右键菜单
        let dropdownObj = null;
        function showDropdownMenu() {
            if (!dropdownObj) {
                let ul = $('<ul class="dropdown-menu shadow" id="backHistoryMenu"/>').appendTo(dropdown);
                $.each(pages, function () {
                    let li = $('<li/>').prependTo(ul);
                    let page = this;
                    $('<a/>', {
                        'class': 'dropdown-item',
                        href: 'javascript:void(0);',
                        text: this.title,
                        title: this.addAt,
                        click: function () {
                            backBtn.attr('disabled', null);
                            back(page)
                                .always(function () {
                                    backBtn.removeAttr('disabled');
                                });
                        }
                    }).appendTo(li);
                });
                $('<h6/>', {
                    'class': 'dropdown-header text-dark text-opacity-25',
                    html: '历史页面<em>（由近到远）</em>'
                }).appendTo($('<li/>').prependTo(ul));
                dropdownObj = new bootstrap.Dropdown(dropdown.get(0), { autoClose: true });

                $('main[ea-page]').on('click', function (e) {
                    // 如果点击的不是菜单本身，也不是右键区域，则隐藏菜单
                    if (!$(e.target).closest("#backHistoryMenu").length && e.target.id !== 'backHistoryMenu') {
                        dropdownObj.hide();
                    }
                });
            }
            dropdownObj.show();
        }

        // 右键触发
        backBtn.on('contextmenu', function (e) {
            e.preventDefault();
            showDropdownMenu();
        });

        // 长按左键触发
        let pressTimer = null; // 存储计时器ID
        const LONG_PRESS_DELAY = 500; // 长按阈值（500ms）
        // 按下左键时启动计时器
        backBtn.on('mousedown', (e) => {
            if (e.button === 0) { // 仅对左键生效
                pressTimer = setTimeout(() => {
                    // 500ms后触发：判定为长按，显示菜单
                    showDropdownMenu();
                }, LONG_PRESS_DELAY);
            }
        });
        // 松开左键或鼠标离开时，清除计时器（取消长按判定）
        backBtn.on('mouseup', () => {
            clearTimeout(pressTimer); // 清除计时器
        });
        backBtn.on('mouseleave', () => {
            clearTimeout(pressTimer); // 清除计时器
        });
    }

    /**
     * 恢复回退按钮（有页面切换错误时恢复回退按钮）
     */
    function resumeBackBtn() {
        if (!backBtn) return;

        if (backBtn.attr('disabled')) {
            backBtn.removeAttr('disabled');
        }
    }



    let configBtn = null;
    const configItems = [];
    /**
     * 创建页面配置按钮（由每个页面调用）
     */
    function buildConfigBtn() {

        // 没有找到重载按钮，不创建
        if (!reloadBtn || reloadBtn.length === 0 || configItems.length === 0) return;

        const dropdownCenter = $('<div class="dropdown-center" />').insertAfter(reloadBtn)
        configBtn = $('<button/>', {
            type: 'button',
            "data-bs-toggle": "dropdown",
            'class': 'ea-btn-config dropdown-toggle',
            'title': '本页配置'
        }).appendTo(dropdownCenter);

        const dropdownMenu = $('<ul class="dropdown-menu" />');
        dropdownMenu.appendTo(dropdownCenter);
    }
    /**
     * 注册配置项
     */
    function registerConfig(item) {
        if (!configBtn) buildConfigBtn();


    }



    /**
     * 打开MDI页面，即一个新标签页
     * @param {any} url
     */
    function openMdi(url) {
        if (parentAccessor) parentAccessor.openMdi(window.name, url);
        else Ea.openMdi(url);
    }

    /**
     * 处理所有A标签控件，屏蔽默认跳转行为，记录历史
     */
    function processA() {
        // 处理a链接控件，做标记避免重复绑定
        let links = $('a[href]').not('[ea-processed]').attr('ea-processed', '1');
        links.on('click', function (event) {
            let ael = event.currentTarget, a = $(ael), href = a.attr('href'), target = a.attr('target'), download = ael.hasAttribute('download');
            // 忽略无地址的链接控件，忽略有目标的链接控件
            const hrefLower = href ? href.toLowerCase() : href;
            // 忽略下载链接、空地址、指定目标的链接、脚本、锚点、外部链接
            if (download || !href || target || hrefLower.startsWith('javascript:') || hrefLower.startsWith('#')
                || hrefLower.startsWith('http://') || hrefLower.startsWith('https://')) {
                return;
            }

            // 阻止正常的地址跳转
            event.preventDefault();
            // 解决阻止事件导致无法触发记录高亮行的问题
            a.parent().click();
            // 压栈当前页面
            let addHistory = a.attr('ea-history');
            if (addHistory) add();
            // 清空当前历史页面，以免造成干扰
            historyPage = null;
            // 是否为外局部刷新
            let externalPpci = a.attr('ea-external-ppci');
            // 是否为页面级刷新（更新浏览器地址和标题），外局部刷新时可由链接上的页面级属性强制指定
            let pageLevel = isPageLevelTarget(externalPpci) || !!a.attr(ATTRIBUTE_PAGE_LEVEL);
            if (!externalPpci) {
                // 非外布局刷新时，禁用点击，因为会刷新链接本身的区域
                a.attr("disabled", true).css("pointer-events", "none")
            }
            // 请求目标页面
            get(href, null, externalPpci, { pageLevel: pageLevel })
                .done(function () {
                    // 地址栏已由 get() 用去掉局部刷新参数的地址更新，这里不再用链接的原始地址覆盖
                    // （局部刷新后渲染出的链接地址带有 _ppci_、_ppl_，覆盖后地址栏会被污染，
                    //   在对话框里再按新标签/新窗口打开时即加载片段、页面显示成源码）
                    // 恢复页面滚动条位置
                    window.scrollTo({ top: 0, left: 0, behavior: 'smooth' });
                })
                .fail(function (jqXHR, textStatus, errorThrown) {
                    // 出错时的处理
                    // 去掉历史栈
                    if (addHistory) removeHistory();
                })
                .always(function () {
                    a.removeAttr("disabled").css("pointer-events", "auto");
                });
        });
        // 右键菜单：可在对话框、新标签、新窗口中打开
        if (Ea.LinkMenu) Ea.LinkMenu.bind(links);
    }

    /**
     * 设置当前页面（主要是向上级框架汇报信息）
     */
    function setCurrent() {
        parentAccessor = (parent && parent.Ea) ? parent.Ea.Page.getAccessor() : null;

        onPageLoaded();
        // 页面标题
        let pageTitle = main.attr('ea-page-title');

        if (parentAccessor) {
            let pageInfo = new Ea.PageInfo(Ea.uniqueId());
            pageInfo.frameName = window.name;
            pageInfo.title = pageTitle;
            parentAccessor.setCurrent(window.name, pageInfo);
        }

        // 设置页面标题
        if (pageTitle) {
            document.title = pageTitle;
        }

        // 禁止表单默认的提交行为
        mainForm.on('submit', function () {
            return false;
        });

        // 恢复回退情况下的之前页面信息，比如滚动位置等（当前页面刷新的前页面）
        if (historyPage) {
            // 恢复页面滚动位置
            let scroll = historyPage.scroll;
            if (scroll) {
                if (scroll.left > 0) $(document).scrollLeft(scroll.left);
                if (scroll.top > 0) $('html,body').animate({ scrollTop: scroll.top }, 50);
                let childScrolls = scroll.children;
                if (childScrolls && !$.isEmptyObject(childScrolls)) {
                    $.each(childScrolls, function (id, childScroll) {
                        let el = $('#' + id);
                        //if (childScroll.top > 0) el.scrollTop(childScroll.top);
                        if (childScroll.top > 0) el.animate({ scrollTop: childScroll.top }, 50);
                        //if (childScroll.left > 0) el.scrollLeft(childScroll.left);
                        // 这里如果不加动画，则表格锁定的右列会出现不浮动的问题，加上动画即解决
                        if (childScroll.left > 0) el.animate({ scrollLeft: childScroll.left }, 50);
                    });
                }
            }
        }
    }

    // 页面加载后调用，本方法可以重复调用，适用于mdi页面和非mdi页面
    function onPageLoaded() {
        pageRoot = $('div[ea-root]');
        main = $('main[ea-page]');
        mainForm = main.find('form[ea-page-form]');
        mainClientId = main.attr('id');
        // Partial Panel Parameter Name
        requestFreeParamName = main.attr('ea-pppn');
        // 启用缓存
        enableCache = (main.attr('ea-client-cache') === 'on');

        // 启动bootstrap的tooltip和popover插件
        document.querySelectorAll('main [data-bs-toggle="tooltip"]').forEach(el => { bootstrap.Tooltip.getOrCreateInstance(el) });
        document.querySelectorAll('main [data-bs-toggle="popover"]').forEach(el => { bootstrap.Popover.getOrCreateInstance(el) });
        // 修正dropdown被遮挡的问题
        document.querySelectorAll('main div.table-responsive td div.dropdown:has([data-bs-toggle="dropdown"]), main div.table-responsive td div.btn-group:has([data-bs-toggle="dropdown"]').forEach(el => {
            el.classList.add('position-static');
        });

        // 清空当前表单值，为存储新值准备
        currentForm = null;

        // 侦听子元素的滚动
        const mainEl = main.get(0);
        if (mainEl) {
            mainEl.addEventListener('scroll', (e) => {
                const scrollTarget = e.target;
                if (scrollTarget !== mainEl && scrollTarget.id) {
                    scroll(scrollTarget.id);
                }
            }, true);
        }
    }

    return {
        /**
         * 设置当前页面的表单值
         */
        form,
        setRunStat,
        getRunStat,
        getHistoryRunStat,
        /**
         * 加载脚本
         */
        loadScripts,
        add,
        addHistory,
        back,
        setCache,
        /**
         * 重置当前页面
         */
        reset,
        /**
         * GET方法请求
         */
        get,
        /**
         * POST方法请求
         */
        post,
        /**
         * 回发（POST方式）
         */
        postBack,
        /**
         * 回发（GET方式）
         */
        getBack,
        /**
         * 
         */
        bindSubmitEvent,
        /**
         * 绑定退出事件
         */
        bindUnloadEvent,
        /**
         * 打开MDI页面，即一个新标签页
         */
        openMdi,
        /**
         * mdi页面加载时调用，包括处理A标签，创建回退按钮
         */
        mdiPageLoad() {
            // 处理链接
            processA();
            // 生成重新加载页面按钮
            buildReloadBtn();
            // 生成回退按钮
            buildBackBtn();
            // 
            buildConfigBtn();
            // 设置当前
            setCurrent();
        },
        /**
         * 非mdi页面加载时调用
         */
        pageLoad() {
            onPageLoaded();
        },
        /**
         * 显示加载中
         */
        showLoading
    }
})();


/**
回发，是postBack方法的简写
@namespace Ea
@method pb
*/
Ea.pb = Ea.Pages.postBack;

/**
 * 创建模拟的jqXHR对象，用于用缓存的html内容替代请求时
 * @param {Object} config
 * @returns
 */
Ea.createMockJqXHR = function (config = {}) {
    const deferred = $.Deferred();
    const jqxhr = deferred.promise(); // 基础 Promise

    // 扩展属性和方法
    Object.assign(jqxhr, {
        status: 200,
        statusText: 'OK',
        responseText: '',
        responseJSON: null,
        requestHeaders: {},
        readyState: 4,

        abort: function () {
            deferred.rejectWith(this, [jqxhr, 'abort', '请求被中止']);
            this.status = 0;
            this.readyState = 0;
        },

        overrideMimeType: function (mime) {
            this.mimeType = mime;
        },

        setRequestHeader: function (name, value) {
            this.requestHeaders[name] = value;
        },

        getAllResponseHeaders: () => 'Content-Type: application/json',
    });

    // 模拟异步响应
    setTimeout(() => {
        if (config.fail) {
            jqxhr.status = config.status || 500;
            deferred.reject(jqxhr, 'error', config.error || 'Error');
        } else {
            jqxhr.responseText = JSON.stringify(config.response);
            jqxhr.responseJSON = config.response;
            deferred.resolve(config.response, 'success', jqxhr);
        }
    }, config.delay || 0);

    return jqxhr;
}
