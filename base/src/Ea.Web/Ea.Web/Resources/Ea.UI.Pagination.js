/**
Form回发方式的分页条
@class Ea.UI.FormPager
*/
Ea.UI.FormPager = function (clientId, uniqueId, initialSize, initialNumber) {

    var valueInput = $('<input type="hidden"/>')
        .attr('name', uniqueId)
        .val(initialSize + ',' + initialNumber)
        .insertAfter('#' + clientId);

    function setSize(size) {
        var array = valueInput.val().split(',');
        valueInput.val(size + ',' + array[1]);
    }

    function setNumber(number) {
        var array = valueInput.val().split(',');
        valueInput.val(array[0] + ',' + number);
    }

    this.a = this.goto = function (number) {
        setNumber(number);
        Ea.pb(clientId);
    };


    /**
    调整每页记录数
    */
    this.s = this.changeSize = function () {
        Ea.prompt('每页记录数', function (size) {
            var intSize = parseInt(size, 10);
            setSize(intSize);
            Ea.pb(clientId);
        }, { value: initialSize });
    };

    /**
    调整每页记录数
    */
    this.to = function (size) {
        setSize(size);
        Ea.pb(clientId);
    };
};