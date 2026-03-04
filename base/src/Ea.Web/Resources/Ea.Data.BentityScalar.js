/**
表标量标签
@class BentityScalarBadge
@namespace Ea.Data
*/
(function ($) {

    $.fn.BentityScalarBadge = function (options) {

        var settings = $.extend({
            maxRetries: 3,           // 最大重试次数
            retryDelay: 3000,         // 基础重试延迟（毫秒），可配合指数退避
            enableReconnect: true,    // 是否启用自动重连
            logLevel: 'warn'          // 错误日志级别：'none', 'error', 'warn', 'info'
        }, options);

        return this.each(function () {

            const $this = $(this);
            //const bentityScalar = $this.attr('data-bentity-scalar');
            const url = $this.attr('data-url');

            let eventSource = null;
            let retryCount = 0;
            let reconnectTimer = null;

            /**
             * 建立SSE连接
             */
            function connect() {
                // 清除现有连接和重连计时器
                if (eventSource) {
                    eventSource.close();
                }
                if (reconnectTimer) {
                    clearTimeout(reconnectTimer);
                }

                eventSource = new EventSource(url);

                eventSource.onmessage = function (event) {
                    // 重置重试计数
                    retryCount = 0;
                    if (settings.logLevel === 'info') {
                        console.info("BentityScalarBadge: 收到数据:", event.data);
                    }

                    let text = event.data;
                    $this.text(text);
                    if (text === '' || text === '0') {
                        $this.hide();
                    } else {
                        $this.show();
                    }
                };

                eventSource.addEventListener('connected', function (event) {
                    retryCount = 0;
                    if (settings.logLevel === 'info') {
                        console.info('BentityScalarBadge: 服务器连接已确认:', event.data);
                    }
                });

                eventSource.onopen = function () {
                    retryCount = 0;
                    if (settings.logLevel === 'info') {
                        console.info('BentityScalarBadge: SSE连接已建立');
                    }
                };

                eventSource.onerror = function (error) {
                    // 错误处理的核心逻辑
                    handleError(error);
                };
            }

            /**
             * 错误处理函数
             * @param {Event} error - 错误事件对象
             */
            function handleError(error) {
                // 判断错误类型的主要依据：EventSource.readyState
                // 注意：原生EventSource的错误对象信息有限，无法直接获取HTTP状态码[2,6](@ref)
                const isFatalError = eventSource.readyState === EventSource.CLOSED;
                const isNetworkError = eventSource.readyState === EventSource.CONNECTING;

                // 记录错误的决策逻辑
                if (settings.logLevel !== 'none') {
                    // 1. 致命错误（如服务器返回非200状态码、解析错误）：总是记录
                    if (isFatalError) {
                        if (settings.logLevel === 'error' || settings.logLevel === 'warn') {
                            console.error('BentityScalarBadge: 连接发生致命错误，停止重连。错误详情:', error);
                        }
                        // 致命错误不进行重连
                        return;
                    }

                    // 2. 网络错误/连接问题（如连接中断、超时）：根据重试次数和日志级别决定是否记录
                    if (isNetworkError) {
                        retryCount++;
                        const shouldLogNetworkError = (
                            (retryCount >= settings.maxRetries && settings.logLevel !== 'none') || // 重试多次失败后记录
                            settings.logLevel === 'info' // 如果日志级别为info，则记录所有尝试
                        );

                        if (shouldLogNetworkError) {
                            const logMessage = `BentityScalarBadge: 网络连接异常，正在进行第 ${retryCount} 次重试...`;
                            if (retryCount >= settings.maxRetries && settings.logLevel === 'error') {
                                console.error(logMessage);
                            } else {
                                console.warn(logMessage);
                            }
                        }
                    }
                }

                // 重连逻辑
                if (settings.enableReconnect && !isFatalError && retryCount <= settings.maxRetries) {
                    // 使用指数退避策略计算延迟时间[1](@ref)
                    const delay = Math.min(settings.retryDelay * Math.pow(1.5, retryCount - 1), 30000); // 最大延迟30秒
                    if (settings.logLevel === 'info') {
                        console.info(`BentityScalarBadge: ${delay}毫秒后尝试重连`);
                    }
                    reconnectTimer = setTimeout(connect, delay);
                } else if (retryCount > settings.maxRetries) {
                    // 重试次数超限，关闭连接
                    if (settings.logLevel !== 'none') {
                        console.error('BentityScalarBadge: 重试次数超限，连接终止');
                    }
                    eventSource.close();
                }
            }

            // 初始化连接
            connect();

            // 提供销毁方法，防止内存泄漏
            $this.on('remove.BentityScalarBadge', function () {
                if (eventSource) {
                    eventSource.close();
                }
                if (reconnectTimer) {
                    clearTimeout(reconnectTimer);
                }
                $this.off('remove.BentityScalarBadge');
            });
        });
    };

})(jQuery);
