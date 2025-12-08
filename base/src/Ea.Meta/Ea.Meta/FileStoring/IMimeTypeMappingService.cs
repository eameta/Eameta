using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMimeTypeMappingService
    {
        /// <summary>
        /// 自定义的映射
        /// </summary>
        MimeTypeMapping Customization { get; }

        /// <summary>
        /// 内置的映射
        /// </summary>
        MimeTypeMapping Inbuilt { get; }

        /// <summary>
        /// 根据扩展名推断MimeType类型（扩展名不包含句点）
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        string DeduceMimeType(string extension);

        /// <summary>
        /// 根据扩展名获取
        /// </summary>
        /// <param name="extension"></param>
        /// <param name="mimeType"></param>
        /// <returns></returns>
        bool TryGetByExtension(string extension, out string mimeType);
    }
}
