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

    // 文件大小上限：图片/视频走各自开关，其余走默认上限
    var imageExtensions = parseExtensions(options.imageTypes);
    var videoExtensions = parseExtensions(options.videoTypes);

    function parseExtensions(text) {
        var result = [];
        if (!text) return result;
        $.each(text.split(','), function () {
            var extension = $.trim(this).toLowerCase();
            if (!extension) return;
            if (extension.charAt(0) !== '.') extension = '.' + extension;
            if (result.indexOf(extension) < 0) result.push(extension);
        });
        return result;
    }

    function normalizeExtension(fileName) {
        var index = (fileName || '').lastIndexOf('.');
        return index >= 0 ? fileName.substring(index).toLowerCase() : '';
    }

    function resolveMaxFileSize(file) {
        var extension = normalizeExtension(file.name);
        if (imageExtensions.indexOf(extension) >= 0) return options.imageMaxSize || 0;
        if (videoExtensions.indexOf(extension) >= 0) return options.videoMaxSize || 0;
        return options.maxFileSize || 0;
    }

    function formatSize(bytes) {
        if (!bytes || bytes <= 0) return '';
        if (bytes >= 1024 * 1024) return (bytes / 1024 / 1024).toFixed(1) + ' MB';
        if (bytes >= 1024) return (bytes / 1024).toFixed(1) + ' KB';
        return bytes + ' B';
    }

    // 上传结束后的收尾处理：恢复文件选择控件
    function resetInput() {
        progressBar.hide().attr('value', 0);
        inputContainer.empty().show();
        createInputFile();
    }

    // 追加查询参数
    function buildUrl(params) {
        var parts = [];
        for (var key in params) {
            if (params.hasOwnProperty(key) && params[key] !== undefined && params[key] !== null) {
                parts.push(encodeURIComponent(key) + '=' + encodeURIComponent(params[key]));
            }
        }
        return uploadUrl + (uploadUrl.indexOf('?') >= 0 ? '&' : '?') + parts.join('&');
    }

    function parseJson(text) {
        if (!text) return null;
        try { return JSON.parse(text); } catch (e) { return null; }
    }

    function resolveErrorMessage(xhr, fallback) {
        var text = xhr.responseText;
        if (!text) return fallback;
        var json = parseJson(text);
        if (json && json.message) return json.message;
        if (text.length <= 200 && text.indexOf('<') < 0) return text;
        return fallback;
    }

    function updateProgress(loaded, total) {
        var percent = total > 0 ? Math.round(loaded / total * 100) : 0;
        progressBar.attr('value', percent);
        if (options.uploading) options.uploading(loaded, total, percent);
    }

    // 登记本次上传，供页面提交前等待上传完成
    function createPendingUpload() {
        var doneUpload;
        var pendingUpload = new Promise(function (resolve) { doneUpload = resolve; });
        Ea.UI.Uploader.pendingUploads.push(pendingUpload);

        return {
            done: function () {
                var index = Ea.UI.Uploader.pendingUploads.indexOf(pendingUpload);
                if (index >= 0) Ea.UI.Uploader.pendingUploads.splice(index, 1);
                doneUpload();
            }
        };
    }

    // 整文件上传（单个或批量）
    function uploadWholeFiles(files) {
        return new Promise(function (resolve, reject) {
            var formData = new FormData();
            for (var i = 0; i < files.length; i++) {
                formData.append('file', files[i]);
            }

            var xhr = new XMLHttpRequest();
            xhr.open('POST', uploadUrl, true);
            if (xhr.upload) {
                xhr.upload.onprogress = function (e) {
                    if (e.lengthComputable && e.total > 0) updateProgress(e.loaded, e.total);
                };
            }
            xhr.onload = function () {
                if (xhr.status >= 200 && xhr.status < 300) {
                    resolve(parseJson(xhr.responseText) || []);
                } else {
                    reject(resolveErrorMessage(xhr, '上传失败（HTTP ' + xhr.status + '）。'));
                }
            };
            xhr.onerror = function () { reject('上传失败，请检查网络连接。'); };
            xhr.send(formData);
        });
    }

    // 分片上传单个文件（init -> part... -> complete）
    function uploadChunkedFile(file) {
        return new Promise(function (resolve, reject) {
            var chunkSize = parseInt(options.chunkSize, 10) || (5 * 1024 * 1024);
            var chunkRetry = parseInt(options.chunkRetry, 10);
            if (isNaN(chunkRetry) || chunkRetry < 0) chunkRetry = 2;

            var uploadId = null;
            var partSize = chunkSize;
            var partCount = 0;
            var receivedBytes = 0;

            function fail(message) { reject(message); }

            function complete() {
                var xhr = new XMLHttpRequest();
                xhr.open('POST', buildUrl({ action: 'complete', uploadId: uploadId }), true);
                xhr.onload = function () {
                    if (xhr.status >= 200 && xhr.status < 300) {
                        resolve(parseJson(xhr.responseText) || []);
                    } else {
                        fail(resolveErrorMessage(xhr, '上传完成失败（HTTP ' + xhr.status + '）。'));
                    }
                };
                xhr.onerror = function () { fail('上传完成失败，请检查网络连接。'); };
                xhr.send(null);
            }

            function nextPart() {
                // 最后一片可能小于 partSize：已接收量达到文件大小时必须直接完成，
                // 不能再用 floor(receivedBytes / partSize) 计算下一片，否则会反复重传最后一片。
                if (receivedBytes >= file.size) {
                    complete();
                    return;
                }

                var index = Math.floor(receivedBytes / partSize);
                if (index >= partCount) {
                    complete();
                    return;
                }
                sendPart(index, 0);
            }

            function sendPart(index, attempt) {
                var start = index * partSize;
                var end = Math.min(start + partSize, file.size);
                var blob = file.slice(start, end);

                var xhr = new XMLHttpRequest();
                xhr.open('POST', buildUrl({ action: 'part', uploadId: uploadId, index: index }), true);
                if (xhr.upload) {
                    xhr.upload.onprogress = function (e) {
                        if (e.lengthComputable) updateProgress(start + Math.min(e.loaded, end - start), file.size);
                    };
                }
                xhr.onload = function () {
                    if (xhr.status >= 200 && xhr.status < 300) {
                        var result = parseJson(xhr.responseText);
                        receivedBytes = result && typeof result.receivedBytes === 'number' ? result.receivedBytes : end;
                        updateProgress(receivedBytes, file.size);
                        nextPart();
                        return;
                    }

                    if (xhr.status === 409) {
                        var conflict = parseJson(xhr.responseText);
                        if (conflict && typeof conflict.receivedBytes === 'number') {
                            receivedBytes = conflict.receivedBytes;
                            nextPart();
                            return;
                        }
                    }

                    if (attempt < chunkRetry) {
                        sendPart(index, attempt + 1);
                        return;
                    }
                    fail(resolveErrorMessage(xhr, '分片上传失败（HTTP ' + xhr.status + '）。'));
                };
                xhr.onerror = function () {
                    if (attempt < chunkRetry) {
                        sendPart(index, attempt + 1);
                        return;
                    }
                    fail('分片上传失败，请检查网络连接。');
                };
                var formData = new FormData();
                formData.append('file', blob, file.name);
                xhr.send(formData);
            }

            var initXhr = new XMLHttpRequest();
            initXhr.open('POST', buildUrl({
                action: 'init',
                fileName: file.name,
                fileSize: file.size,
                mimeType: file.type || 'application/octet-stream',
                partSize: chunkSize
            }), true);
            initXhr.onload = function () {
                if (initXhr.status >= 200 && initXhr.status < 300) {
                    var init = parseJson(initXhr.responseText);
                    if (!init || !init.uploadId) {
                        fail('分片上传初始化失败。');
                        return;
                    }
                    uploadId = init.uploadId;
                    partSize = init.partSize || chunkSize;
                    partCount = init.partCount || Math.ceil(file.size / partSize);
                    receivedBytes = init.receivedBytes || 0;
                    updateProgress(receivedBytes, file.size);
                    nextPart();
                } else {
                    fail(resolveErrorMessage(initXhr, '分片上传初始化失败（HTTP ' + initXhr.status + '）。'));
                }
            };
            initXhr.onerror = function () { fail('分片上传初始化失败，请检查网络连接。'); };
            initXhr.send(null);
        });
    }

    // 执行上传（小文件整文件直传；大文件按分片上传）
    function upload(inputFile) {
        var fileList = inputFile.get(0).files;
        if (!fileList || fileList.length === 0) return;

        var files = [];
        for (var i = 0; i < fileList.length; i++) {
            var maxFileSize = resolveMaxFileSize(fileList[i]);
            if (maxFileSize > 0 && fileList[i].size > maxFileSize) {
                if (options.error) options.error('文件“' + fileList[i].name + '”大小超过上限（' + formatSize(maxFileSize) + '）。');
                resetInput();
                return;
            }
            files.push(fileList[i]);
        }

        // 进入上传状态
        inputContainer.hide();
        progressBar.attr('value', 0).show();

        var pending = createPendingUpload();
        var chunkThreshold = parseInt(options.chunkThreshold, 10) || parseInt(options.chunkSize, 10) || (5 * 1024 * 1024);
        var needsChunk = false;
        for (var i = 0; i < files.length; i++) {
            if (files[i].size > chunkThreshold) {
                needsChunk = true;
                break;
            }
        }

        var uploadPromise;
        if (!needsChunk) {
            uploadPromise = uploadWholeFiles(files);
        } else {
            var collected = [];
            uploadPromise = Promise.resolve();
            for (var i = 0; i < files.length; i++) {
                (function (file) {
                    uploadPromise = uploadPromise.then(function () {
                        var one = file.size > chunkThreshold ? uploadChunkedFile(file) : uploadWholeFiles([file]);
                        return one.then(function (newFiles) {
                            collected = collected.concat(newFiles || []);
                        });
                    });
                })(files[i]);
            }
            uploadPromise = uploadPromise.then(function () { return collected; });
        }

        uploadPromise.then(function (newFiles) {
            resetInput();
            if (options.uploaded) options.uploaded(newFiles || []);
        }, function (message) {
            resetInput();
            if (options.error) options.error(message || '上传失败。');
        }).then(function () {
            pending.done();
        }, function () {
            pending.done();
        });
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
        maxFileSize: options.MaxFileSize,
        imageMaxSize: options.ImageMaxSize,
        videoMaxSize: options.VideoMaxSize,
        imageTypes: options.ImageTypes,
        videoTypes: options.VideoTypes,
        chunkSize: options.ChunkSize,
        chunkThreshold: options.ChunkThreshold,
        chunkRetry: options.ChunkRetry,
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