using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 图片文件或图片文件列表应实现的接口
    /// </summary>
    public interface IImageBfield
    {
        /// <summary>
        /// 图片显示宽度
        /// </summary>
        int ImageDisplayWidth
        {
            get;
            set;
        }

        /// <summary>
        /// 图片显示高度
        /// </summary>
        int ImageDisplayHeight
        {
            get;
            set;
        }

        /// <summary>
        /// 缩略图显示宽度
        /// </summary>
        int ImageThumbDisplayWidth
        {
            get;
            set;
        }

        /// <summary>
        /// 缩略图显示高度
        /// </summary>
        int ImageThumbDisplayHeight
        {
            get;
            set;
        }

    }
}
