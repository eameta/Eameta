
(function ($) {
   $.extend({
      inherit: function (_super, subtype) {
         var _subtype = $.extend({ _super: $.noop }, subtype);

         var override = function (_super, sub) {
            return function () {
               var tmp = this._super;
               this._super = _super || $.noop;

               var ret = sub.apply(this, arguments);

               this._super = tmp;
               return ret;
            };
         }

         for (var name in _super) {
            if (typeof subtype[name] === 'function' && typeof _super[name] === 'function') {
               _subtype[name] = override(_super[name], subtype[name]);
            } else if (typeof subtype[name] === 'object' && typeof _super[name] === 'object') {
               _subtype[name] = $.inherit(_super[name], subtype[name]);
            } else if (!_subtype[name]) {
               _subtype[name] = _super[name];
            }
         }

         //Inherit the existing constructor if it 
         //hasn't been overwritten by a main
         if (typeof _super === 'object' && typeof _super.main === 'undefined') {
            _subtype.main = override(function () {
               var ret = _super.constructor.apply(this, arguments);
               if (typeof ret === 'object') {
                  $.extend(this, $.inherit(ret, this));
               }
            }, subtype.main);
         }

         return _subtype;
      }
   });
})(jQuery);

/**
OOÀ©Õ¹
class $.cls
*/
(function ($) {
   $.extend({
      cls: function (_super, proto) {
         var isRoot = typeof proto === 'undefined' || proto === null;
         var prototype = isRoot ? $.inherit(undefined, _super): $.inherit(_super.prototype, proto);

         var fn = function () {
            function app() {
               var args = arguments;

               if (this.main) {
                  this.main.apply(this, args);
               }
            }

            app.prototype = prototype;

            return app;
         };

         return fn();
      }
   });
})(jQuery);