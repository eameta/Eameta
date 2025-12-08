using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.UI
{
    /// <summary>
    /// 头像
    /// </summary>
    [EnumCssTarget(typeof(AbstractHtmlContainerElementControl))]
    [EnumCssGroup]
    [GuidAttribute("14807f03-7fcd-42b0-af3b-08b395aee591")] //037f8014cd7fb042af3b08b395aee591
    public enum AvatarCssName
    {
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "avatar")]
        Avatar,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "avatar-xxl")]
        AvatarXxl,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "avatar-xl")]
        AvatarXl,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "avatar-lg")]
        AvatarLg,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "avatar-md")]
        AvatarMd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "avatar-sm")]
        AvatarSm,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "avatar-xs")]
        AvatarXs
    }
}
