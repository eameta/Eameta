/**
一个值文本和一个显示文本的弹出选择控件
@class Ea.UI.ValueDisplayPopup
@static
*/
Ea.UI.ValueDisplayPopup = {
    /**
     * 输入控件
     * @param {any} options
     */
    Input: function (options) {
        var valueInput = $('#' + options.valueInput), displayInput = $('#' + options.displayInput), popupButton = $('#' + options.popupButton), clearButton = $('#' + options.clearButton);
        var callbackFnName = Ea.uniqueId();
        var initialValue = { 'Value': valueInput.val(), 'Display': displayInput.val() };
        if (valueInput.val() === '') clearButton.hide();

        window[callbackFnName] = function (data) {
            let oldVal = valueInput.val();
            valueInput.val(data.Value);
            displayInput.val(data.Display);
            if (data.Value === '') clearButton.hide(); else clearButton.show();
            if (oldVal !== data.Value) {
                invokeValueChanged(data);
            }
        }
        var popupUrl = options.popupUrl + (options.popupUrl.indexOf('?') > 0 ? '&' : '?') + 'callback=' + callbackFnName;
        popupButton.on('click', function () {
            Ea.modal(popupUrl, 'ExtraLarge');
        });
        clearButton.on('click', function () {
            let oldVal = valueInput.val();
            valueInput.val('');
            displayInput.val('');
            clearButton.hide();
            if (oldVal !== '') {
                invokeValueChanged({ 'Value': '', 'Display': '' });
            }
        });

        var listeners = [];
        this.registerListener = function (listener) {
            listeners.push(listener);
            listener.onValueChanged(initialValue);
        };

        function invokeValueChanged(data) {
            $.each(listeners, function (i, listener) {
                listener.onValueChanged(data);
            });
            if (options.postBackOnChange) {
                Ea.pb(valueInput.get(0));
            }
        }
    }
};
