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
        uploadUrl: options.IframeUploadUrl,
        accept: options.Accept,
        // 上传中
        uploading: function () {
            $('<div/>', {
                'class': 'uploading',
                text: '上传中，请耐心等待（低版本浏览器，无法显示进度）...'
            }).appendTo(viewerContainer);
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