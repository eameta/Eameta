/**
 * BentityWaitForIsExists - 表查询存在重试控件
 * 定时请求URL，根据返回结果执行刷新或触发点击操作
 */
class BentityWaitForIsExists {
    constructor(options) {
        this.options = {
            interval: 10,
            actionType: 'Refresh',
            postBody: {},
            immediate: false,  // false=首次也间隔后运行，true=立即运行
            ...options
        };
        this.timer = null;
        this.isRunning = false;
        this.requestCount = 0;
        this.isPolling = false;  // 防止并发请求
    }

    start() {
        if (this.isRunning) return;
        if (!this.options.url || !this.options.targetControl) {
            console.error('[BentityPollingIsExists] url和targetControl不能为空');
            return;
        }
        this.isRunning = true;
        this.requestCount = 0;

        Ea.addDestroy(this);

        if (this.options.immediate) {
            // 立即执行首次轮询
            this._schedulePoll(0);
        } else {
            // 首次也等待interval后执行
            this._schedulePoll(this.options.interval * 1000);
        }

        //console.log(`[BentityPollingIsExists] 轮询已启动，间隔${this.options.interval}秒，immediate=${this.options.immediate}`);
    }

    stop() {
        if (this.timer) {
            clearTimeout(this.timer);
            this.timer = null;
        }
        this.isRunning = false;
        this.isPolling = false;
        //console.log('[BentityPollingIsExists] 轮询已停止');
    }

    destroy() {
        this.stop();
        Ea.removeDestroy(this);
        this.options = null;
    }

    /**
     * 调度下一次轮询
     * @param {number} delay 延迟毫秒数
     * @private
     */
    _schedulePoll(delay) {
        if (!this.isRunning) return;
        this.timer = setTimeout(() => {
            this._doPoll();
        }, delay);
    }

    /**
     * 执行轮询（含防并发保护）
     * @private
     */
    async _doPoll() {
        if (this.isPolling) {
            // 如果上一次还没完成，跳过本次，等待下一次调度
            this._schedulePoll(this.options.interval * 1000);
            return;
        }

        this.isPolling = true;
        this.requestCount++;

        try {
            const response = await fetch(this.options.url, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(this.options.postBody),
                cache: 'no-cache'
            });

            if (!response.ok) {
                console.warn(`[BentityPollingIsExists] HTTP错误: ${response.status}`);
                return;
            }

            const result = await response.json();

            if (result.Data === true) {
                this._executeAction();
            }

        } catch (error) {
            console.error('[BentityPollingIsExists] 请求失败:', error.message);
        } finally {
            this.isPolling = false;
            // 轮询完成后，间隔interval时长再进行下一次
            if (this.isRunning) {
                this._schedulePoll(this.options.interval * 1000);
            }
        }
    }

    _executeAction() {
        const { actionType, targetControl } = this.options;

        this.stop();
        if (actionType === 'Refresh') {
            Ea.Pages.getBack(targetControl);
        } else if (actionType === 'InvokeClick') {
            const target = document.querySelector(`#${targetControl}`);
            if (!target) {
                console.warn(`[BentityPollingIsExists] 未找到: #${targetControl}`);
                return;
            }
            target.dispatchEvent(new MouseEvent('click', {
                bubbles: true,
                cancelable: true,
                view: window
            }));
        }
    }

    getStatus() {
        return {
            isRunning: this.isRunning,
            isPolling: this.isPolling,
            requestCount: this.requestCount,
            options: { ...this.options }
        };
    }
}

window.BentityWaitForIsExists = BentityWaitForIsExists;