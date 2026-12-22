/**
单文件编辑控件
@class Ea.Data.FileBfield
*/
Ea.Data.FileBfield = function (options) {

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
    let viewOptions = {
        container: listViewContainer,
        files: options.Current ? [options.Current] : [],
        getfilesUrl: options.getfilesUrl,
        painted: function (files) {
            // 可根据数量限制来控制上传控件显示
            valueInput.val(Ea.stringify(files));
            if (files.length > 0) {
                uploaderContainer.hide();
            } else {
                uploaderContainer.show();
            }
        }
    };

    var listView = options.AppearanceStyle === 'Thumb'
        ? new Ea.UI.UploadFileListThumbView(viewOptions)
        : new Ea.UI.UploadFileListView(viewOptions);
};