/**
登录框，schema声明了证书类型标识以及对应的格式检查器。
@class Ea.Login
@constructor
@param schema {Object} 登录架构描述
@param options {Object} 选项
*/
Ea.Login = function (schema, options) {
    var $this = this,
        credentials = {},
        inputs = [],
        button = null,
        // 需要在登录中显示的控件
        loginings = [],
        // 登录失败消息显示控件
        errorPanel = null;

    // 初始化证书
    (function () {
        for (var credentialTypeId in schema) {
            credentials[credentialTypeId] = { 'type-id': credentialTypeId };
        }
    })();

    /**
    加入输入控件（如：用户名和密码输入框等）
    @method addInput
    @param input {Ea.Login.LoginNameInput} 输入框对象
    */
    this.addInput = function (input) {
        inputs.push(input);
        input.bindLogin($this);
    };

    /**
    加入登录按钮
    @method addButton
    @param buttonId {String} 按钮标识
    */
    this.addButton = function (buttonId) {
        button = $('#' + buttonId);
        var ajaxLogin = this;
        button.click(function () {
            ajaxLogin.login();
        });
    };

    /**
    注册登录中面板
    @method addLoginingElement
    @param elementId {String} 控件标识
    */
    this.addLoginingElement = function (elementId) {
        loginings.push(elementId);
    };

    /**
     * 注册登录失败消息面板
     * @param {any} elementId
     */
    this.registerErrorElement = function (elementId) {
        errorPanel = $('#' + elementId);
    };

    /**
     * 显示错误信息
     * @param {any} message
     */
    var showError = this.showError = function (message) {
        errorPanel.text(message);
        errorPanel.show();
    };

    /**
     * 隐藏错误信息
     */
    function hideError() {
        errorPanel.hide();
    }

    // 收集证书，并验证
    function collect() {
        for (var i = 0, length = inputs.length; i < length; i++) {
            var input = inputs[i];
            if (!input.collect(credentials)) {
                // 收集出现异常，停止收集，返回错误
                return false;
            }
        }

        for (var credentialTypeId in schema) {
            var credentialHelper = schema[credentialTypeId];
            if (credentialHelper) {
                if (credentialHelper.process)
                    credentialHelper.process(credentials);

                if (credentialHelper.validate) {
                    var message = credentialHelper.validate(credentials);
                    if (message) {
                        showError(message);
                        return false;
                    }
                }
            }
        }
        return true;
    }

    /**
    执行登录
    @method login
    */
    this.login = function () {
        //debugger;

        if (!collect()) return;

        // 禁用按钮，避免重复提交
        button.prop('disabled', true).addClass('disabled');
        // 隐藏登录错误信息显示控件
        hideError();
        // 显示登录中控件
        $.each(loginings, function (i, elementId) { $('#' + elementId).show(); });
        //log.debug(credentials);
        var credentialArray = [];
        $.each(credentials, function (typeId, credential) { credentialArray.push(credential); });
        Ea.api({
            type: 'POST',
            url: Ea.$.Authentication.loginUrl,
            data: Ea.stringify({ "Items": credentialArray, "type-id": "0376784418f6d349b562050004d03562" }),
            apiSuccess: function (data) {
                // 登录不成功
                if (!data.Success) {
                    // 显示登录错误信息控件
                    showError(data.Reason);
                    return;
                }

                // 登录成功

                // 显示成功消息
                if (options.SuccessShowToast) {
                    Ea.toast(options.SuccessToastText);
                }

                // 执行登录成功动作
                const executeSuccess = function () {
                    switch (options.SuccessActionType) {
                        case 'Redirect':
                            let url = options.SuccessResponderKey;
                            if (options.SuccessUseReferrer) {
                                url = document.referrer || url;
                            }
                            window.location.replace(url);
                            break;

                        case 'Refresh':
                            window.location.replace(window.location.href);
                            break;

                        case 'CloseDialog':
                            if (options.SuccessRefreshParent) {
                                window.parent.location.reload();
                            }
                            break;

                        case 'Custom':
                            if (typeof options.SuccessCustomJs === 'function') {
                                options.SuccessCustomJs(data);
                            }
                            break;

                        case 'None':
                        default:
                            break;
                    }
                }

                // 是否需要延迟
                if (options.SuccessDelay && optons.SuccessDelay > 0) {
                    setTimeout(executeSuccess, options.SuccessDelay);
                } else {
                    executeSuccess();
                }
            },

            apiError: function (xhr, textStatus, errorThrown) {
                Ea.toast(xhr.ErrMsg);
            },

            complete: function () {
                // 隐藏登录中控件
                $.each(loginings, function (i, loginingElementId) { $('#' + loginingElementId).hide(); });
                // 恢复按钮功能
                button.prop('disabled', false).removeClass('disabled');
            }
        });
    };
};

/**
登录名输入控件
@class Ea.Login.LoginNameInput
@constructor
@param inputId {String} 控件标识
*/
Ea.Login.LoginNameInput = function (inputId, credentialTypeId, options) {
    var loginBox;
    /**
    收集数据，并写入到证明文件中
    @method collect
    @param credentials {Object} 证明文件集合
    */
    this.collect = function (credentials) {
        var input = $('#' + inputId);
        var loginName = input.val();
        if (!loginName) {
            input.addClass('is-invalid');
            loginBox.showError(options.errorMsgEmpty);
            setTimeout(function () { input.focus(); }, 100);
            return false;
        }

        input.removeClass('is-invalid');
        credentials[credentialTypeId]['LoginName'] = loginName;
        // 手机浏览器登录时采用 MobileBrowserClient，与 PC 端按客户端分别维持会话。
        // 判定口径与服务端 BrowserSupport.IsMobile 一致（UA 含 Mobile 或 Mobi）。
        credentials[credentialTypeId]['ClientKey'] =
            /Mobile|Mobi/i.test(navigator.userAgent) ? 'MobileBrowser' : 'PcBrowser';
        return true;
    };

    /**
     * 绑定登录控件
     * @param {any} login
     */
    this.bindLogin = function (login) {
        loginBox = login;
    };
};


/**
登录密码输入控件
@class Ea.Login.PasswordInput
@constructor
@param inputId {String} 控件标识
*/
Ea.Login.PasswordInput = function (inputId, credentialTypeId, options) {
    var loginBox = null;

    if (options.LoginOnEnter) {
        $('#' + inputId).keypress(function (event) {
            if (event.keyCode === 13) {
                if (loginBox) loginBox.login();
            }
        });
    }

    /**
    收集数据，并写入到证明文件中
    @method collect
    @param credentials {Object} 证明文件集合
    */
    this.collect = function (credentials) {
        credentials[credentialTypeId]['PretreatedPassword'] = encrypt($('#' + inputId).val());
        return true;
    };
    // 加密密码
    function encrypt(plain) {
        return Ea.Md5.hex_md5(plain + $Ea.pretreatSalt);
    }

    /**
     * 绑定登录控件
     * @param {any} login
     */
    this.bindLogin = function (login) {
        loginBox = login;
    };
};
