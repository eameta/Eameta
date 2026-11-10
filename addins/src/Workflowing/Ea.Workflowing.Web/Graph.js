
/**
 * 流程设计
 * @param {any} container
 * @param {any} instanceOptions
 * @param {any} graphOptions
 * @param {any} graphData
 * @param {any} graphDataHash
 */
Ea.Workflowing.Graph = function (container, instanceOptions, graphOptions, graphData, graphDataHash) {
    graphOptions = graphOptions || {};

    let currentGraphData = graphData;
    let currentGraphDataHash = graphDataHash;

    // 工具栏
    const toolbar = $('<div class="toolbar"/>').appendTo(container);
    const toolbarInputgroup = $('<div class="input-group d-inline-flex"/>').appendTo(toolbar);
    const zoomOut = $('<button class="btn btn-primary btn-sm zoom-btn"/>')
        .html('<i class="icon"><svg xmlns="http://www.w3.org/2000/svg" width="44" height="44" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-zoom-out"><circle cx="11" cy="11" r="8"></circle><line x1="21" y1="21" x2="16.65" y2="16.65"></line><line x1="8" y1="11" x2="14" y2="11"></line></svg></i>')
        .attr('title', '缩小10%')
        .appendTo(toolbarInputgroup);
    const zoomScale = $('<span class="zoom-text input-group-text"/>').text('100%')
        .appendTo(toolbarInputgroup);
    const zoomIn = $('<button class="btn btn-primary btn-sm zoom-btn"/>')
        .html('<i class="icon"><svg xmlns="http://www.w3.org/2000/svg" width="44" height="44" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-zoom-in"><circle cx="11" cy="11" r="8"></circle><line x1="21" y1="21" x2="16.65" y2="16.65"></line><line x1="11" y1="8" x2="11" y2="14"></line><line x1="8" y1="11" x2="14" y2="11"></line></svg></i>')
        .attr('title', '放大10%')
        .appendTo(toolbarInputgroup);
    const zoomHeightFit = $('<button class="btn btn-primary btn-sm zoom-btn"/>')
        .html('<i class="icon"><svg xmlns="http://www.w3.org/2000/svg" width="44" height="44" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-eye"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg></i>')
        .attr('title', '缩小到适配高度')
        .appendTo(toolbarInputgroup);
    const zoomReset = $('<button class="btn btn-primary btn-sm zoom-btn"/>')
        .html('<i class="icon"><svg viewBox="0 0 1024 1024" version="1.1" xmlns="http://www.w3.org/2000/svg" fill="currentColor" width="48" height="48"><path d="M365.693 800h-32V201.818c0-23.095-18.723-41.818-41.818-41.818h-1.079c-10.681 0-20.968 4.068-28.713 11.422-37.176 35.298-90.524 69.427-128.132 91.538-22.351 13.141-26.391 43.782-8.177 62.235 13.582 13.76 35.093 15.758 50.977 4.733l96.732-67.138V800h-99.79c-17.673 0-32 14.327-32 32 0 17.673 14.327 32 32 32h192c17.673 0 32-14.327 32-32 0-17.673-14.327-32-32-32zM877.693 800h-68.614V201.818c0-23.095-18.723-41.818-41.818-41.818h-1.079c-10.68 0-20.968 4.068-28.713 11.422-37.176 35.298-90.524 69.427-128.132 91.538-22.351 13.141-26.391 43.782-8.177 62.235 13.583 13.76 35.093 15.758 50.977 4.733l96.732-67.138V800h-95.175c-17.673 0-32 14.327-32 32 0 17.673 14.327 32 32 32h223.999c17.673 0 32-14.327 32-32 0-17.673-14.327-32-32-32zM461.693 352h64v64h-64zM461.693 608h64v64h-64z"></path></svg></i>')
        .attr('title', '恢复100%比例')
        .appendTo(toolbarInputgroup);

    // 呈现区
    const boxScale = $('<div class="box-scale"/>').appendTo(container);
    // 呈现区高度，用于缩放后顶对齐
    let boxOriginalHeight = boxScale.get(0).offsetHeight;

    // 绑定缩放
    let currentZoomScale = 1;
    let zoomOutDisabled = false;
    let zoomInDisabled = true;
    let zoomHeightFitEnable = false;
    // 执行缩放
    function updateZoom(scale) {
        scale = setBoxScaleStyle(boxOriginalHeight, scale);
        // 记录当前值
        currentZoomScale = scale;
        // 更新按钮
        zoomInDisabled = scale > 0.99; // 用scale>0.99来替代scale>=1，避免浮点数精度问题
        if (zoomInDisabled) zoomIn.addClass('disabled'); else zoomIn.removeClass('disabled');
        zoomOutDisabled = scale < 0.31; // 用scale<0.31来替代scale<=0.3，避免浮点数精度问题
        if (zoomOutDisabled) zoomOut.addClass('disabled'); else zoomOut.removeClass('disabled');
        if (zoomHeightFitEnable) zoomHeightFit.addClass('disabled'); else zoomHeightFit.removeClass('disabled');
        if (currentZoomScale === 1) zoomReset.addClass('disabled'); else zoomReset.removeClass('disabled');
    }
    // 设置缩放区样式
    function setBoxScaleStyle(height, scale) {
        // 确保顶对齐
        if (zoomHeightFitEnable) {
            const viewH = window.innerHeight - 16;
            scale = viewH / boxOriginalHeight;
        }
        if (scale > 1) scale = 1; // 不允许放大
        zoomScale.text((scale * 100).toFixed(0) + '%');
        const translateY = height * (1 - scale) / 2;
        boxScale.get(0).style.transform = `translateY(-${translateY}px) scale(${scale})`;
        return scale;
    }
    // 刷新之后重算高度，因为刷新会上高度降低
    function refrshBoxOriginalHeight() {
        boxOriginalHeight = boxScale.get(0).offsetHeight;
        updateZoom(currentZoomScale);
    }
    // 缩小
    zoomOut.click(function () {
        if (zoomOutDisabled) return;
        zoomHeightFitEnable = false;
        updateZoom(currentZoomScale - 0.1);
    });
    // 放大
    zoomIn.click(function () {
        if (zoomInDisabled) return;
        zoomHeightFitEnable = false;
        updateZoom(currentZoomScale + 0.1);
    });
    // 整高
    zoomHeightFit.click(function () {
        zoomHeightFitEnable = true;
        updateZoom(currentZoomScale);
    });
    // 重置1:1
    zoomReset.click(function () {
        zoomHeightFitEnable = false;
        updateZoom(1);
    });

    // 呈现
    function render(graph) {
        const fragment = document.createDocumentFragment();
        $.each(graph, function () {
            addNode(fragment, this, false);
        });
        // 结束节点
        const endNode = $('<div class="end-node"/>')
            .on('click', function () {
                // 点击查看流程
            })
            .appendTo(fragment);
        $('<div class="end-node-circle"/>').appendTo(endNode);
        $('<div class="end-node-text"/>').text('流程结束').appendTo(endNode);
        boxScale.empty();
        boxScale.append(fragment);
        // 处理高亮
        highlight();
        // 刷新重算高度
        refrshBoxOriginalHeight();
    }

    // 处理高亮
    let highlightId = null;
    function highlight() {
        const all = boxScale.find('div[ea-activeable]');
        all.click(function () {
            all.removeClass('active');
            highlightId = $(this).addClass('active').attr('ea-id');
        });
        if (highlightId) {
            all.filter('div[ea-id=' + highlightId + ']').addClass('active');
        }
    }

    // 给node-wrap-box元素加入样式
    function addNodeClass(el, json) {
        if (json.Type === 'StartActivity')
            el.addClass('start-node');
        else if (json.Type === 'ManualActivity') {
            if (json.ManualType === 'AgreeOrRefuse') {
                // 审批
                el.addClass('agree-or-refuse-node');
            } else if (json.ManualType === 'Done') {
                // 办理
                el.addClass('done-node');
            } else if (json.ManualType === 'Cc') {
                // 抄送
                el.addClass('cc-node');
            }
        }
    }

    // 加入节点
    function addNode(container, json, isBranchFirst) {
        // 节点
        let nodeWrap;
        if (isBranchFirst) {
            const conditionNode = $('<div class="condition-node"/>').appendTo(container);
            nodeWrap = $('<div class="condition-node-box"/>').appendTo(conditionNode);
        } else {
            nodeWrap = $('<div class="node-wrap"/>').appendTo(container);
        }

        // 条件框（本质上就是连接弧）
        if (json.Type === 'Transition') {
            // 条件框本框
            const autoJudge = $('<div class="auto-judge" ea-activeable/>')
                .attr('ea-id', json.Id)
                .on('click', function () {
                    // 查看连接弧
                })
                .appendTo(nodeWrap);
            $('<div class="title-wrapper"/>').text(json.DisplayName).appendTo(autoJudge);
            $('<div class="content"/>').text(json.Content).appendTo(autoJudge);
            // 错误信息
            if (json.Error) {
                autoJudge.addClass('error');
                $('<div class="error-tip"/>').html('<i></i>').attr('title', json.Error).appendTo(autoJudge);
            }
            // 节点后部
            const ajAddNodeBtnBox = $('<div class="add-node-btn-box"/>').appendTo(nodeWrap);
            const ajAddNodeBtn = $('<div class="add-node-btn"/>').appendTo(ajAddNodeBtnBox);
            return;
        }

        const nodeWrapBox = $('<div class="node-wrap-box" ea-activeable/>')
            .attr('ea-id', json.Id)
            .on('click', function () {
                // 查看节点
            })
            .appendTo(nodeWrap);
        // 根据节点类型添加样式
        addNodeClass(nodeWrapBox, json);
        const title = $('<div class="title"/>').appendTo(nodeWrapBox);
        $('<span/>').text(json.DisplayName).appendTo(title);
        const content = $('<div class="content"/>').appendTo(nodeWrapBox);
        content.html(instanceOptions[json.Id]);
        // 错误信息
        if (json.Error) {
            nodeWrapBox.addClass('error');
            $('<div class="error-tip"/>').html('<i></i>').attr('title', json.Error).appendTo(nodeWrapBox);
        }
        // 节点后部
        const addNodeBtnBox = $('<div class="add-node-btn-box"/>').appendTo(nodeWrap);
        const addNodeBtn = $('<div class="add-node-btn"/>').appendTo(addNodeBtnBox);

        if (!json.Lines) {
            return;
        }

        // 整个分支也视为一个大节点
        const branchWrap = $('<div class="branch-wrap"/>').appendTo(container);
        const branchBoxWrap = $('<div class="branch-box-wrap"/>').appendTo(branchWrap);
        const branchBox = $('<div class="branch-box"/>').appendTo(branchBoxWrap);
        const addBranch = $('<span class="add-branch"/>')
            .on('click', function () {
                // 无动作
            })
            .text('分支')
            .appendTo(branchBox);
        const rightIndex = json.Lines.length - 1;
        $.each(json.Lines, function (i) {
            const colBox = $('<div class="col-box"/>').appendTo(branchBox);
            addBranchNodes(colBox, this, i===0, i===rightIndex);
        });
        // 分支节点后部
        const batchAddNodeBtnBox = $('<div class="add-node-btn-box"/>').appendTo(branchBoxWrap);
        const batchAddNodeBtn = $('<div class="add-node-btn"/>').appendTo(batchAddNodeBtnBox);
        /*
        $('<button class="btn btn-primary btn-sm" type="button"/>')
            .on('click', function () {
                // 在当前节点的前面加入新节点
                // 找到下一个节点Id
                const nextId = $(this).closest('.branch-wrap').next('.node-wrap').find('.node-wrap-box[ea-id]').first().attr('ea-id');
                gotoUrl(urls.addActivity + '&next=' + nextId);
            })
            .html(plusHtml)
            .appendTo(batchAddNodeBtn);*/

    }

    // 加入分支的所有节点
    function addBranchNodes(container, json, isLeft, isRight) {
        $.each(json, function (i) {
            // 第一节点为条件节点
            addNode(container, this, i===0);
        });

        if (isLeft) {
            $('<div class="top-left-cover-line"/>').appendTo(container);
            $('<div class="bottom-left-cover-line"/>').appendTo(container);
        } else if (isRight) {
            $('<div class="top-right-cover-line"/>').appendTo(container);
            $('<div class="bottom-right-cover-line"/>').appendTo(container);
        }
    }

    $(function () {
        // 首次呈现
        render(currentGraphData);
    });
};
