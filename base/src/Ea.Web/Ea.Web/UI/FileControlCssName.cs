using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 文件控件显示样式
    /// </summary>
    [EnumCssTarget(typeof(HtmlDiv))]
    [EnumCssGroup]
    [GuidAttribute("4ef66c03-c029-4de2-8b42-fe48ca80dab7")] //036cf64e29c0e24d8b42fe48ca80dab7
    public enum FileControlCssName
    {
        /// <summary>
        /// 文件列表编辑
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036cf64ef6bba74aa3b1a9ed28a15dc2", FixedName = "ea-file-list-input")] //4ef66c03-bbf6-4aa7-a3b1-a9ed28a15dc2
        FileListInput,
        /// <summary>
        /// 文件列表编辑（缩略图方式）
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0393650bb1fa6f4989d3e7c64829a0ef", FixedName = "ea-file-list-thumb-input")] //0b659303-fab1-496f-89d3-e7c64829a0ef
        FileListThumbInput,
        /// <summary>
        /// 文件编辑
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0393650c95b3fe4d87f61f4ed75c2e2b", FixedName = "ea-file-input")] //0c659303-b395-4dfe-87f6-1f4ed75c2e2b
        FileInput,
        /// <summary>
        /// 文件编辑（缩略图方式）
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "039361fca827a54b9c4b4d5175ed6b2e", FixedName = "ea-file-thumb-input")] //fc619303-27a8-4ba5-9c4b-4d5175ed6b2e
        FileThumbInput,
        /// <summary>
        /// 文件列表显示
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036d394846a9574d8db5167dc83cfbf0")] //48396d03-a946-4d57-8db5-167dc83cfbf0
        FileListView,
        /// <summary>
        /// 文件列表缩略图显示
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036d3d9a90483644ac8d37d79e420a5f")] //9a3d6d03-4890-4436-ac8d-37d79e420a5f
        FileListThumb,
        /// <summary>
        /// 文件列表缩略图（大）显示
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036d3d9b3fa4164db085d27b0a023060")] //9b3d6d03-a43f-4d16-b085-d27b0a023060
        FileListThumbLg,
        /// <summary>
        /// 文件列表缩略图（小）显示
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "036d3d9b8ed4eb4ba90a6165038a115a")] //9b3d6d03-d48e-4beb-a90a-6165038a115a
        FileListThumbSm
    }
}
