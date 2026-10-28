// 打印页的「导出 PDF」支持：按需加载 hiprint 的 PDF 依赖，再把当前版式导出成 PDF 文件。
//
// hiprint 的 PrintTemplate.toPdf(data, fileName, options) 依赖三个第三方脚本：
//   canvg        —— 把版式里的 svg（条形码/二维码）转成 canvas；
//   html2canvas  —— 把纸张节点渲染成图片；
//   jsPDF        —— 把图片组成 PDF 并触发下载。
// 三者合计约 550KB，且只有导出 PDF 时才用得到，因此在这里按需加载，不影响正常打印。
//
// 得到的是**图片型 PDF**（toPdf 内部走 html2canvas → JPEG）：文字不可选中、体积偏大，
// 这是浏览器端导出 PDF 的固有代价；需要可选中文字要改走服务端渲染。
(function (global) {
    'use strict';

    // 依赖脚本（都已随 hiprint 一起放在 ~/hiprint/plugins/jspdf/ 下，相对打印页引用）
    var SCRIPTS = [
        '../hiprint/plugins/jspdf/canvg.min.js',
        '../hiprint/plugins/jspdf/html2canvas.min.js',
        '../hiprint/plugins/jspdf/jspdf.min.js'
    ];

    var loading = null;

    function loadScript(src) {
        return new global.Promise(function (resolve, reject) {
            var script = global.document.createElement('script');
            script.src = src;
            script.onload = function () { resolve(); };
            script.onerror = function () { reject(new Error('脚本加载失败：' + src)); };
            global.document.head.appendChild(script);
        });
    }

    // 依次加载依赖（只加载一次；jspdf 已存在说明加载过）
    function ensureDependencies() {
        if (global.jsPDF || (global.jspdf && global.jspdf.jsPDF)) {
            return global.Promise.resolve();
        }

        if (!loading) {
            loading = SCRIPTS.reduce(function (chain, src) {
                return chain.then(function () { return loadScript(src); });
            }, global.Promise.resolve()).then(function () {
                if (!global.jsPDF && !(global.jspdf && global.jspdf.jsPDF)) {
                    throw new Error('jsPDF未就绪（脚本已加载但未导出全局对象）。');
                }
            });
        }

        return loading;
    }

    // 导出当前版式
    // printTemplate：hiprint 的 PrintTemplate 实例；data：打印数据；fileName：文件名
    function exportPdf(printTemplate, data, fileName) {
        return ensureDependencies().then(function () {
            printTemplate.toPdf(data, fileName);
        });
    }

    global.EaPrintPdf = { export: exportPdf };
})(window);
