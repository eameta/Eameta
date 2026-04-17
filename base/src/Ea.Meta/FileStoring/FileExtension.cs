using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.FileStoring;

/// <summary>
/// 常见文件扩展名及工具方法
/// </summary>
public static class FileExtension
{
    /// <summary>
    /// 
    /// </summary>
    public const string DOC = ".doc";
    /// <summary>
    /// 
    /// </summary>
    public const string DOCX = ".docx";
    /// <summary>
    /// 
    /// </summary>
    public const string GIF = ".gif";
    /// <summary>
    /// 
    /// </summary>
    public const string JPE = ".jpe";
    /// <summary>
    /// 
    /// </summary>
    public const string JPEG = ".jpeg";
    /// <summary>
    /// 
    /// </summary>
    public const string JPG = ".jpg";
    /// <summary>
    /// 
    /// </summary>
    public const string MD = ".md";
    /// <summary>
    /// 
    /// </summary>
    public const string MP3 = ".mp3";
    /// <summary>
    /// 
    /// </summary>
    public const string MP4 = ".mp4";
    /// <summary>
    /// 
    /// </summary>
    public const string OFD = ".ofd";
    /// <summary>
    /// 
    /// </summary>
    public const string OGG = ".ogg";
    /// <summary>
    /// 
    /// </summary>
    public const string PDF = ".pdf";
    /// <summary>
    /// 
    /// </summary>
    public const string PNG = ".png";
    /// <summary>
    /// 
    /// </summary>
    public const string PPT = ".ppt";
    /// <summary>
    /// 
    /// </summary>
    public const string PPTX = ".pptx";
    /// <summary>
    /// 
    /// </summary>
    public const string TXT = ".txt";
    /// <summary>
    /// 
    /// </summary>
    public const string WAV = ".wav";
    /// <summary>
    /// 
    /// </summary>
    public const string WEBM = ".webm";
    /// <summary>
    /// 
    /// </summary>
    public const string WEBP = ".webp";
    /// <summary>
    /// 
    /// </summary>
    public const string XLS = ".xls";
    /// <summary>
    /// 
    /// </summary>
    public const string XLSX = ".xlsx";

    /// <summary>
    /// 是否为web图片
    /// </summary>
    /// <param name="extension"></param>
    /// <returns></returns>
    public static bool IsWebImage(string extension)
    {
        if (string.IsNullOrEmpty(extension))
        {
            return false;
        }

        return extension.ToLower() switch
        {
            GIF or JPE or JPEG or JPG or PNG or WEBP => true,
            _ => false,
        };
    }

}
