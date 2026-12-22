/**
 * 调用系统API接口
 * @param {any} options {type,url,data,apiSuccess,apiError}
 */
Ea.api = function (options) {

    /**
     * 统一处理错误：优先交给调用方回调，其次全局提示
     * @param {string} errMsg 错误信息
     * @param {string} errId 错误标识
     * @param {object} xhr 原始 XMLHttpRequest（可能为空）
     * @param {string} textStatus jQuery 文本状态
     * @param {string} errorThrown 错误对象/文本
     */
    function handleError(errMsg, errId, xhr, textStatus, errorThrown) {
        // 如果调用方自定义了 error，优先交给它处理
        if (options.error) {
            options.error(xhr, textStatus, errorThrown);
            return;
        }

        // 如果调用方定义了 apiError，传入标准化的错误对象
        // 模拟出旧版的 { HasErr: true, ErrMsg: ..., ErrId: ... } 结构
        if (options.apiError) {
            let mockErrorResult = {
                HasErr: true,
                ErrMsg: errMsg,
                ErrId: errId || '',
                Data: null,
                // 额外附加原始 xhr 信息，方便高阶调试
                _xhr: xhr,
                _status: xhr ? xhr.status : 0
            };
            options.apiError(mockErrorResult, textStatus, xhr);
            return;
        }

        // 全局静默处理（无自定义回调）
        if (!options.silent) {
            // 根据状态码决定提示风格（可选）
            let status = xhr ? xhr.status : 0;
            let title = '请求异常';
            if (status === 401) title = '未登录或登录已过期';
            else if (status === 403) title = '无权限访问';
            else if (status === 422) title = '提交数据有误';
            else if (status >= 500) title = '服务器繁忙，请稍后重试';

            Ea.alert({
                html: '<p class="text-center">' + errMsg + '</p>' +
                    (errId ? '<p><small>错误编号：' + errId + '</small></p>' : '')
            }, title);
        }
    }

    let ajaxOptions = {
        dataType: 'json',

        // 仅处理 HTTP 2xx
        success: function (data, textStatus, xhr) {
            // 如果调用方自定义了原始的 success，直接透传（保持向下兼容）
            if (options.success) {
                options.success(data, textStatus, xhr);
                return;
            }

            // 服务端异常时（如 ApiExceptionResponseHandler 固定返回 HTTP 200），
            // 响应体为 { ErrMsg: "...", ErrId: "...", Data: null }。
            // 这种响应不能当作成功结果交给 apiSuccess，否则调用方拿到 undefined/null，
            // 读取数据字段时会抛异常，并中断后续流程（例如进度轮询）。
            if (data && data.ErrMsg && data.Data == null) {
                handleError(data.ErrMsg, data.ErrId, xhr, 'error', data.ErrMsg);
                return;
            }

            if (options.apiSuccess) {
                options.apiSuccess(data ? data.Data : undefined, textStatus, xhr);
            }
        },

        // 处理所有 HTTP 4xx 和 5xx（包含业务校验失败和系统崩溃）
        error: function (xhr, textStatus, errorThrown) {

            // 优先从响应体解析 JSON 错误信息（你们的统一契约）
            let errMsg = errorThrown; // 兜底值
            let errId = '';

            try {
                // 如果响应体是 JSON，提取 ErrMsg 和 ErrId
                if (xhr.responseJSON) {
                    errMsg = xhr.responseJSON.ErrMsg || errorThrown;
                    errId = xhr.responseJSON.ErrId || '';
                } else if (xhr.responseText) {
                    // 极端情况（如 500 返回了 HTML），尝试解析，失败则使用文本
                    let parsed = JSON.parse(xhr.responseText);
                    errMsg = parsed.ErrMsg || errorThrown;
                    errId = parsed.ErrId || '';
                }
            } catch (e) {
                // 解析失败则保留 errorThrown（网络超时等）
            }

            handleError(errMsg, errId, xhr, textStatus, errorThrown);
        }
    };

    // 合并参数（注意：这里的合并逻辑会覆盖默认的 success/error，请确保 options 中的 success/error 不会被误覆盖）
    ajaxOptions = $.extend({}, options, ajaxOptions);
    return $.ajax(ajaxOptions);
};
