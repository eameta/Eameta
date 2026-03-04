/**
 * 判断指定名称的窗口是否是MDI窗口
 * @param {any} windowName
 */
Ea.isMdi = function (windowName) {
    var segments;
    if (windowName instanceof Array) {
        if (windowName.length === 0) return false;
        segments = windowName;
    } else {
        if (!windowName) return false;
        segments = windowName.split('.');
    }
    lastSegment = segments[segments.length - 1];
    return lastSegment.length > $Ea.mdiPrefix.length && lastSegment.substr(0, $Ea.mdiPrefix.length) === $Ea.mdiPrefix;
};

/**
获取打开对话框或弹出窗口的窗口对象
@class Ea
@method getOpener
@namespace
*/
Ea.getOpener = function () {
    //debugger;

    // 当前页面为顶级窗口，按外部弹出窗口处理
    if (top === window) return opener;

    var currentName = window.name;
    if (!currentName) return opener;

    if (Ea.isMdi(currentName)) {
        // 当前页面为MDI页面，这表明当前对话窗口属于MDI窗口，所以取MDI窗口的控制器窗口名称进行分析
        // 如果MDI控制器窗口是顶级页面，则按外部弹出窗口处理；否则按内嵌弹窗分析
        if (top === window.parent) return opener;
        else currentName = window.parent.name;
    }

    // 分析弹窗的窗口名
    var nameSegments = currentName.split('.');
    // 弹窗的窗口名至少两级，不足两级就不正确
    if (nameSegments.length <= 1) {
        return top;
    }

    // 去掉最后一级名称即为opener的名称
    nameSegments.pop();

    // 从顶页面开始逐一查找frame
    var targetWin = top;
    var targetName = '';
    for (var i = 0; i < nameSegments.length; i++) {
        targetName += (i === 0 ? '' : '.') + nameSegments[i];
        if (targetName === '') continue;
        targetWin = targetWin.frames[targetName];
        if (!targetWin) {
            // 回到顶层查找，可能是在顶层打开的窗口
            targetWin = top.frames[targetName];
        }
    }

    return targetWin;
};

/**
关闭窗口，分为三种情况：
1. 当前窗口为弹出窗口时，直接关闭。
2. 当前窗口为模态窗口，请求上级关闭对话框。
3. 当前窗口不为对话窗口时，无动作。
@class Ea
@method closeModal
@param dialogResult {string} 对话框结果(ok, cancel)
@namespace
*/
Ea.closeModal = function (dialogResult) {

    var dialogName = window.name;
    if (Ea.isMdi(dialogName)) {
        // 当前页面为MDI页面，这表明当前对话窗口属于MDI窗口，所以取MDI窗口的控制器窗口名称进行分析
        dialogName = window.parent.name;
    }

    var container = window;
    do {
        container = container.parent;
        if (container.Ea) {
            if (container.Ea.$modal.close(dialogName, dialogResult)) return;
        }
    } while (container !== container.parent);
};
