// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
