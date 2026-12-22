/**
页面加载指示器
@class Ea.PageLoading
**/
Ea.PageLoading = function (main, options) {
    // 按容器记录蒙板状态：container(DOM) -> { backdrop, loading, cancel, count, timer }
    const states = new WeakMap();
    // 加载持续多久后显示“取消”按钮（毫秒），避免正常加载被打扰
    const CANCEL_DELAY = 10000;

    main.on('ealoading', function (e) {
        show(e.target);
    })

    main.on('ealoadingend', function (e) {
        showend(e.target);
    })

    // 显示
    function show(container) {
        if (!container) return;

        let state = states.get(container);
        if (!state) {
            // 区分全局加载和局部加载
            if (container.tagName.toLowerCase() != 'main') {
                $(container).css({ position: 'relative' });
            }

            // 蒙版
            const backdrop = $('<div/>', {
                'class': options.css
            }).appendTo(container);

            // Loading
            const loading = $('<div/>', {
                'class': 'loading'
            }).appendTo(backdrop);
            $('<div/>', {
                'class': 'loading-icon'
            }).appendTo(loading);
            $('<div/>', {
                'class': 'loading-text',
                'text': '加载中 ..'
            }).appendTo(loading);

            // 退出加载状态
            const cancel = $('<button/>', {
                type: 'button',
                'class': 'loading-cancel',
                title: '取消等待并关闭加载状态',
                text: (window.$$Ea && window.$$Ea.CANCEL) || '取消'
            }).appendTo(loading);
            cancel.on('click', function () {
                // 防止重复点击
                cancel.prop('disabled', true);
                $(container).trigger('ealoadingcancel');
            });

            state = { backdrop: backdrop, loading: loading, cancel: cancel, count: 0, timer: null };
            states.set(container, state);

            // 读取元素的 offsetHeight 会强制触发浏览器重排（Reflow）
            void backdrop.get(0).offsetHeight;
            // 添加active，触发CSS过渡
            backdrop.addClass('active');
        }

        state.count++;
        if (!state.timer) {
            state.timer = setTimeout(function () {
                state.timer = null;
                if (state.count > 0) state.cancel.addClass('show');
            }, CANCEL_DELAY);
        }
    }
    this.show = show;

    // 显示结束
    function showend(container) {
        if (!container) return;

        const state = states.get(container);
        if (!state) return;

        // 同一容器可能有多个并发请求，引用计数为 0 时才移除蒙板
        state.count--;
        if (state.count > 0) return;

        if (state.timer) {
            clearTimeout(state.timer);
            state.timer = null;
        }

        state.backdrop.remove();
        state.loading.remove();
        states.delete(container);
    }
};
