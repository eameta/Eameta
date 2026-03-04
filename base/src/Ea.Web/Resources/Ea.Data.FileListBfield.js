/**
文件列表编辑控件
@class Ea.Data.FileListBfield
*/
Ea.Data.FileListBfield = function (options) {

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
        uploadUrl: options.IframeUploadUrl,
        accept: options.Accept,
       // 上传中
        uploading: function () {
            $('<div/>', {
                'class': 'uploading',
                text: '上传中，请耐心等待...'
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
    };
    var listView = options.AppearanceStyle === 'Thumb'
        ? new Ea.UI.UploadFileListThumbView(viewOptions)
        : new Ea.UI.UploadFileListView(viewOptions);
};