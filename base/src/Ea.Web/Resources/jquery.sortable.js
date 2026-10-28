/**
 * 列表拖拽排序控件（jQuery UI sortable 极简兼容实现）
 * 提供 $.fn.sortable({ update, stop })、$.fn.disableSelection()/enableSelection()
 * 支持鼠标与触屏（Pointer Events，旧浏览器回退鼠标事件）
 * @class $.fn.sortable
 */
(function ($) {
    "use strict";

    /* Pointer 事件（鼠标+触摸）；不支持 Pointer Events 的浏览器回退到鼠标事件 */
    const POINTER = window.PointerEvent
        ? { down: "pointerdown", move: "pointermove", up: "pointerup", cancel: "pointercancel" }
        : { down: "mousedown", move: "mousemove", up: "mouseup", cancel: "mouseup" };

    /* 与 jQuery UI 默认一致的取消拖拽目标（点这些控件不启动拖拽） */
    const CANCEL = "input, textarea, button, select, option";

    /* 事件命名空间：仅本组件内部使用，与使用方无关 */
    const NS = ".jqSortable";

    /* 需要复制到 helper 的视觉样式（克隆移出容器后，作用域选择器不再匹配，需带出计算样式） */
    const VISUAL_STYLES = [
        "background-color", "background-image", "background-position", "background-repeat", "background-size",
        "border-top-width", "border-right-width", "border-bottom-width", "border-left-width",
        "border-top-style", "border-right-style", "border-bottom-style", "border-left-style",
        "border-top-color", "border-right-color", "border-bottom-color", "border-left-color",
        "border-top-left-radius", "border-top-right-radius", "border-bottom-right-radius", "border-bottom-left-radius",
        "box-shadow", "color", "font-family", "font-size", "font-style", "font-weight", "line-height", "list-style",
        "padding-top", "padding-right", "padding-bottom", "padding-left",
        "text-align", "white-space", "box-sizing", "opacity"
    ];

    /* 当前拖拽状态（同一时刻只允许一次拖拽） */
    let drag = null;

    /* 按下：命中直接子项并排除取消目标后，进入待拖拽状态，并临时绑定文档级移动/松开事件 */
    function onDown(e) {
        if (drag || e.button !== 0) {
            return;
        }
        const $item = $(e.target).closest($(this).children());
        if (!$item.length || $(e.target).closest(CANCEL).length) {
            return;
        }
        /* 触屏：禁止浏览器滚动/缩放接管（与 jQuery UI 的 .ui-sortable-handle 一致） */
        $item.css("touch-action", "none");
        if (POINTER.down === "mousedown") {
            e.preventDefault(); // 阻止拖动时选中文本
        }
        drag = {
            element: $(this),
            item: $item,
            x: e.clientX,
            y: e.clientY,
            moved: false,
            order: $.map($(this).children().toArray(), function (el) { return el; }),
            options: e.data.options
        };
        /* 拖拽期间绑定到 document，指针移出容器也不丢失；先解绑同名事件，避免上次异常残留 */
        $(document)
            .off(POINTER.move + NS + " " + POINTER.up + NS + " " + POINTER.cancel + NS)
            .on(POINTER.move + NS, onMove)
            .on(POINTER.up + NS + " " + POINTER.cancel + NS, onUp);
    }

    /* 越过抖动阈值后：创建跟随鼠标的浮动 helper（原项克隆），原项留在列表中作占位 */
    function createHelper(d, e) {
        const rect = d.item[0].getBoundingClientRect();
        d.offsetX = e.clientX - rect.left;
        d.offsetY = e.clientY - rect.top;
        d.helper = d.item.clone()
            .removeAttr("id")
            .addClass("ui-sortable-helper")
            .css({
                position: "fixed",
                left: rect.left + "px",
                top: rect.top + "px",
                width: rect.width + "px",
                height: rect.height + "px",
                margin: 0,
                zIndex: 10000,
                pointerEvents: "none"
            })
            .appendTo(document.body);
        copyVisualStyle(d.item[0], d.helper[0]);
        d.item.css("visibility", "hidden");
    }

    /* 把原项的计算样式复制到 helper，保留边框/背景等视觉效果 */
    function copyVisualStyle(from, to) {
        if (!window.getComputedStyle) {
            return;
        }
        const cs = window.getComputedStyle(from);
        const styles = {};
        for (let i = 0; i < VISUAL_STYLES.length; i++) {
            styles[VISUAL_STYLES[i]] = cs.getPropertyValue(VISUAL_STYLES[i]);
        }
        $(to).css(styles);
    }

    /* 移动：helper 跟随鼠标，指针越过某子项中线时把拖拽项插入其前（实时重排，落下时 DOM 已就位） */
    function onMove(e) {
        const d = drag;
        if (!d) {
            return;
        }
        if (!d.moved) {
            /* 抖动阈值，相当于 jQuery UI 的 distance（纯点击不触发拖拽） */
            if (Math.abs(e.clientX - d.x) + Math.abs(e.clientY - d.y) < 2) {
                return;
            }
            d.moved = true;
            createHelper(d, e);
        }
        e.preventDefault();
        if (d.helper) {
            d.helper.css({
                left: (e.clientX - d.offsetX) + "px",
                top: (e.clientY - d.offsetY) + "px"
            });
        }
        const container = d.element[0];
        const dragged = d.item[0];
        let before = null;
        const y = e.clientY;
        d.element.children().each(function () {
            if (this === dragged) {
                return true;
            }
            const rect = this.getBoundingClientRect();
            if (y < rect.top + rect.height / 2) {
                before = this;
                return false;
            }
            return true;
        });
        if (before) {
            if (dragged.nextSibling !== before) {
                container.insertBefore(dragged, before);
            }
        } else if (dragged.nextSibling) {
            container.appendChild(dragged);
        }
    }

    /* 松开：解绑文档级事件，先 stop 后 update（与 jQuery UI 事件顺序一致；update 仅在顺序实际变化时触发） */
    function onUp(e) {
        const d = drag;
        if (!d) {
            return;
        }
        drag = null;
        $(document).off(POINTER.move + NS + " " + POINTER.up + NS + " " + POINTER.cancel + NS);
        if (!d.moved) {
            return; // 纯点击：不触发回调
        }
        if (d.helper) {
            d.helper.remove();
        }
        d.item.css("visibility", "").removeClass("ui-sortable-helper");
        const ui = { item: d.item, position: d.item.index() };
        let changed = false;
        d.element.children().each(function (i) {
            if (this !== d.order[i]) {
                changed = true;
                return false;
            }
            return true;
        });
        if (d.options.stop) {
            d.options.stop.call(d.element[0], e, ui);
        }
        if (d.options.update && changed) {
            d.options.update.call(d.element[0], e, ui);
        }
    }

    /* 排序实例：绑定按下事件（通过事件数据携带 options），子项加上 jQuery UI 同名的 handle 类 */
    function Sortable($element, options) {
        this.$element = $element;
        this.options = options;
        $element.children().addClass("ui-sortable-handle").css("touch-action", "none");
        $element.on(POINTER.down + NS, { options: options }, onDown);
    }

    Sortable.prototype.dispose = function () {
        this.$element.off(NS);
        this.$element.children().removeClass("ui-sortable-handle");
    };

    /* $.fn.sortable(options)：极简兼容接口；再次调用合并选项，支持 "destroy" */
    $.fn.sortable = function (options) {
        return this.each(function () {
            const $this = $(this);
            const instance = $this.data("eaSortable");
            if (options === "destroy") {
                if (instance) {
                    instance.dispose();
                    $this.removeData("eaSortable");
                }
                return;
            }
            if (instance) {
                $.extend(instance.options, options || {});
                return;
            }
            $this.data("eaSortable", new Sortable($this, options || {}));
        });
    };

    /* $.fn.disableSelection()/enableSelection()：disable-selection 兼容 */
    $.fn.disableSelection = function () {
        return this.on("selectstart.disableSelection", function (e) {
            e.preventDefault();
        });
    };
    $.fn.enableSelection = function () {
        return this.off("selectstart.disableSelection");
    };
})(jQuery);
