/**
页面加载指示器
@class Ea.PageLoading
**/
Ea.PageLoading = function (main, options) {
    let backdrop = null, loading = null;

    main.on('ealoading', function (e) {
        show(e.target);
    })

    main.on('ealoadingend', function (e) {
        showend(e.target);
    })

    // 显示
    function show(container) {
        // 区分全局加载和局部加载
        if (container.tagName.toLowerCase() != 'main') {
            $(container).css({ position: 'relative' });
        }

        // 蒙版
        backdrop = $('<div/>', {
            'class': options.css
        }).appendTo(container);

        // Loading
        loading = $('<div/>', {
            'class': 'loading'
        }).appendTo(backdrop);
        $('<div/>', {
            'class': 'loading-icon'
        }).appendTo(loading);
        $('<div/>', {
            'class': 'loading-text',
            'text': '加载中 ..'
        }).appendTo(loading);

        // 读取元素的 offsetHeight 会强制触发浏览器重排（Reflow）
        void backdrop.get(0).offsetHeight;
        // 添加active，触发CSS过渡
        backdrop.addClass('active');
    }
    this.show = show;

    // 显示结束
    function showend(target) {
        if (backdrop) backdrop.remove();
        if (loading) loading.remove();
    }
};