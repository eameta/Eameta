/**
上传控件，支持批量上传
@class Ea.UI.Uploader
@param options {Object}
@param options.container 容器
@param options.uploadUrl 上传目标地址
@param options.multiple 允许批量选择
@param options.accept 允许的文件类型
@param options.uploading 上传中回调，参数为（已发送字节数, 总字节数, 百分比）
@param options.uploaded 上传成功回调，参数为新文件信息数组
@param options.error 上传失败回调，参数为错误信息
*/
Ea.UI.Uploader = function (options) {
    var container = options.container;
    if ($.type(container) === 'string') container = $('#' + container);

    // Input file控件容器
    var inputContainer = $('<span/>', { 'class': 'btn btn-outline-secondary btn-sm' }).appendTo(container);

    // 上传进度条（仅上传过程中显示）
    var progressBar = $('<progress/>', { 'class': 'upload-progress', max: 100, value: 0 }).hide().appendTo(container);

    // 上传目标地址
    var uploadUrl = options.uploadUrl;
    if (Ea.Island) {
        uploadUrl += (uploadUrl.indexOf('?') >= 0 ? '&' : '?') + $Ea.islandParamName + '=' + Ea.Island.id;
    }

    // 上传结束后的收尾处理：恢复文件选择控件
    function resetInput() {
        progressBar.hide().attr('value', 0);
        inputContainer.empty().show();
        createInputFile();
    }

    // 执行上传（原生 XMLHttpRequest + FormData 直接发送，支持上传进度）
    function upload(inputFile) {
        var fileList = inputFile.get(0).files;
        if (!fileList || fileList.length === 0) return;

        var formData = new FormData();
        for (var i = 0; i < fileList.length; i++) {
            formData.append('file', fileList[i]);
        }

        // 进入上传状态
        inputContainer.hide();
        progressBar.attr('value', 0).show();

        // 登记本次上传，供页面提交前等待上传完成
        var doneUpload;
        var pendingUpload = new Promise(function (resolve) { doneUpload = resolve; });
        Ea.UI.Uploader.pendingUploads.push(pendingUpload);
        function finishUpload() {
            var index = Ea.UI.Uploader.pendingUploads.indexOf(pendingUpload);
            if (index >= 0) Ea.UI.Uploader.pendingUploads.splice(index, 1);
            doneUpload();
        }

        var xhr = new XMLHttpRequest();
        xhr.open('POST', uploadUrl, true);

        // 上传进度
        if (xhr.upload) {
            xhr.upload.onprogress = function (e) {
                var percent = 0;
                if (e.lengthComputable && e.total > 0) {
                    percent = Math.round(e.loaded / e.total * 100);
                }
                progressBar.attr('value', percent);
                if (options.uploading) options.uploading(e.loaded, e.total, percent);
            };
        }

        // 上传完成（服务端返回新文件信息的 JSON 数组）
        xhr.onload = function () {
            resetInput();
            try {
                if (xhr.status >= 200 && xhr.status < 300) {
                    var newFiles = [];
                    try { newFiles = JSON.parse(xhr.responseText) || []; } catch (e) { }
                    if (options.uploaded) options.uploaded(newFiles);
                }
                else if (options.error) {
                    options.error('上传失败（HTTP ' + xhr.status + '）。');
                }
            }
            finally {
                finishUpload();
            }
        };

        // 上传出错
        xhr.onerror = function () {
            resetInput();
            try {
                if (options.error) options.error('上传失败，请检查网络连接。');
            }
            finally {
                finishUpload();
            }
        };

        xhr.send(formData);
    }

    // 创建<input type="file" />控件，并加入
    function createInputFile() {
        var inputFileId = Ea.uniqueId();

        // label
        $('<label/>', {
            'for': inputFileId,
            'class': 'm-0',
            'title': (options.multiple ? '可多选' : '仅单选'),
            text: '选择文件...'
        }).appendTo(inputContainer);

        // input
        var inputFileOptions = { type: 'file', id: inputFileId };
        if (options.multiple) inputFileOptions['multiple'] = true;
        if (options.accept) inputFileOptions['accept'] = options.accept;
        var inputFile = $('<input/>', inputFileOptions);
        inputContainer.append(inputFile);
        inputFile.change(function () { upload(inputFile); });

        return inputFile;
    }

    createInputFile();
};

/**
正在进行的文件上传（用于页面提交前等待上传完成）
*/
Ea.UI.Uploader.pendingUploads = [];

/**
是否有文件正在上传
@return {Boolean} 是否有上传进行中
*/
Ea.UI.Uploader.isUploading = function () {
    return Ea.UI.Uploader.pendingUploads.length > 0;
};

/**
等待所有进行中的文件上传完成（无上传时立即完成）
@return {Promise} 全部上传完成后解决
*/
Ea.UI.Uploader.waitUploads = function () {
    return Promise.all(Ea.UI.Uploader.pendingUploads.slice());
};



/**
上传文件列表显示，获取文件列表显示，并提供删除
@class Ea.UI.Uploader
@param options {Object}
@param options.container 容器
@param options.files 已有文件信息集合
@param options.getfilesUrl 重新获取文件信息集合的api地址
@param options.onPainted 重绘后回调函数
 */
Ea.UI.UploadFileListView = function (options) {
    var listView = this;
    var container = options.container;
    if ($.type(container) === 'string') container = $('#' + container);

    // 建立（重建）列表视图
    function paint(files) {
        container.empty();
        var ul = $('<ul/>', {'class': 'list-unstyled'}).appendTo(container);
        // 逐一插入文件
        $.each(files, function () {
            var li = $('<li/>').appendTo(ul);
            fillLi(li, this);
        });
        if (options.painted) options.painted(files);
    }

    // 用文件信息装填列表项
    function fillLi(li, file) {
        // 文件类型图标
        $(Ea.UI.FileIcon.getIcon(file.Extension), {
        }).appendTo(li);

        // 文件名
        $('<span/>', {
            'class': 'file-name',
            text: file.FileName
        }).appendTo(li);

        // 文件大小
        $('<span/>', {
            'class': 'size',
            text: file.FileSizeText
        }).appendTo(li);

        // 查看
        /*
        $('<a/>', {
            'class': 'view',
            target: '_blank',
            href: 'javascript:void(0);',
            text: '查看'
        }).appendTo(li);*/

        // 下载
        /*
        $('<a/>', {
            'class': 'download',
            target: '_blank',
            href: 'javascript:void(0);',
            text: '下载'
        }).appendTo(li);*/

        // 删除
        $('<a/>', {
            'class': 'btn-close btn-mini',
            href: 'javascript:void(0);',
            click: function () {
                var index = container.find('ul li').index(li);
                li.remove();
                listView.files.splice(index, 1);
                if (options.painted) options.painted(listView.files);
            }
        }).appendTo(li);
    }

    /**
     * 文件信息集合
     */
    this.files = options.files || [];

    /**
     * 刷新文件列表
     */
    this.addFiles = function (newFiles) {
        $.each(newFiles, function () { listView.files.push(this); });
        paint(this.files);
    }

    if (this.files.length > 0) paint(this.files);
}



/**
上传文件列表缩略图显示，获取文件列表缩略图显示，并提供删除
@class Ea.UI.Uploader
@param options {Object}
@param options.container 容器
@param options.files 已有文件信息集合
@param options.getfilesUrl 重新获取文件信息集合的api地址
@param options.onPainted 重绘后回调函数
 */
Ea.UI.UploadFileListThumbView = function (options) {
    var listView = this;
    var container = options.container;
    if ($.type(container) === 'string') container = $('#' + container);

    // 建立（重建）列表视图
    function paint(files) {
        container.empty();
        var ul = $('<div/>', { 'class': 'list-view-inner' }).appendTo(container);
        // 逐一插入文件
        $.each(files, function () {
            var li = $('<figure/>', { 'class': 'figure' }).appendTo(ul);
            fillLi(li, this);
        });
        // 图片查看
        new Viewer(ul.get(0));
        if (options.painted) options.painted(files);
    }

    // 用文件信息装填列表项
    function fillLi(li, file) {
        // 缩略图或文件类型图标
        if (Ea.UI.FileIcon.isImage(file.Extension)) {
            // 缩略图
            if (file.AttachmentId) {
                let src;
                if (file.Url) {
                    src = file.Url;
                } else {
                    src = $Ea.fileGetUrl + '?id=' + file.AttachmentId;
                    if (Ea.Island) {
                        src += '&' + $Ea.islandParamName + '=' + Ea.Island.id;
                    }
                }
                $('<img/>', {
                    src: src
                }).appendTo(li);
            }
        } else {
            // 图标
            $(Ea.UI.FileIcon.getIcon(file.Extension)).appendTo(li);
        }

        let figcaption = $('<figcaption/>', {text: file.FileName}).appendTo(li);
        // 文件名及文件大小
        figcaption.attr({
            'data-bs-toggle': 'tooltip',
            'data-bs-title': file.FileName + ' ' + file.FileSizeText
        });
        bootstrap.Tooltip.getOrCreateInstance(figcaption.get(0)).enable();

        // 删除
        $('<button/>', {
            'class': 'btn-close',
            type: 'button',
            click: function () {
                var index = container.find('.list-view-inner figure').index(li);
                // 这种方式能去掉重复创建的多个实例
                try { bootstrap.Tooltip.getInstance(li.get(0)).dispose(); } catch (e) { }
                li.remove();
                listView.files.splice(index, 1);
                if (options.painted) options.painted(listView.files);
            }
        }).appendTo(li);
    }

    /**
     * 文件信息集合
     */
    this.files = options.files || [];

    /**
     * 刷新文件列表
     */
    this.addFiles = function (newFiles) {
        $.each(newFiles, function () { listView.files.push(this); });
        paint(this.files);
    }

    if (this.files.length > 0) paint(this.files);
}



/**
 * 常用文件图标
 * */
Ea.UI.FileIcon = {

    /**
     * 是否是浏览器支持的图片
     * @param {any} ext
     * @returns
     */
    isImage: function (ext) {
        switch (ext.toLowerCase()) {
            case '.jpg':
            case '.jpeg':
            case '.gif':
            case '.png':
            case '.webp':
                return true;

            default:
                return false;
        }
    },

    /**
     * 根据扩展名获取图标
     * @param {any} ext
     * @returns
     */
    getIcon: function (ext) {
        return this.isImage(ext) ? this.image : this.unknown; 
    },

    // 图片
    image: '<svg class="file-type-icon" viewBox="0 0 32 32" fill="none" stroke="currentcolor" stroke-linecap="round" stroke-linejoin="round" stroke-width="2"><path d="M20 24 L12 16 2 26 2 2 30 2 30 24 M16 20 L22 14 30 22 30 30 2 30 2 24"></path><circle cx="10" cy="9" r="3"></circle></svg>',
    // 未知类型
    unknown: '<svg class="file-type-icon" viewBox="0 0 32 32" fill="none" stroke="currentcolor" stroke-linecap="round" stroke-linejoin="round" stroke-width="2"><path d="M6 2 L6 30 26 30 26 10 18 2 Z M18 2 L18 10 26 10"></path></svg>'
}









/**
通用文件上传编辑控件（用于其它数据上传场景）
@class Ea.UI.FileInput
*/
Ea.UI.FileInput = function (options) {

    var container = $('#' + options.Container),
        uploaderContainer = $('<div/>', { 'class': 'uploader' }).appendTo(container),
        listViewContainer = $('<div/>', { 'class': 'list-view' }).appendTo(container),
        valueInput = $('<input type="hidden" />')
            .attr({
                name: options.UniqueId,
                value: Ea.stringify(options.Currents || [])
            }).appendTo(container);

    // 上传控件
    Ea.UI.Uploader({
        container: uploaderContainer,
        multiple: options.CountUpperLimit > 1,
        uploadUrl: options.UploadUrl,
        accept: options.Accept,
        // 上传失败
        error: function (message) {
            Ea.alert(message);
        },
        // 上传后
        uploaded: function (uploadFiles) {
            listView.addFiles(uploadFiles);
        }
    });

    // 呈现文件列表视图
    var listView = new Ea.UI.UploadFileListView({
        container: listViewContainer,
        files: options.Currents,
        getfilesUrl: options.getfilesUrl,
        painted: function (files) {
            valueInput.val(Ea.stringify(files));
            // 根据数量限制来控制上传控件显示
            if (files.length >= options.CountUpperLimit) {
                uploaderContainer.hide();
            } else {
                uploaderContainer.show();
            }
        }
    });
};