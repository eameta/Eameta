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

using Ea.Data.FileStoring;
using Ea.FileStoring;
using Ea.Globalization;
using Ea.Meta;
using Ea.QrBc;
using Ea.Security;
using Ea.UI;
using Ea.Web.Data.File;
using Ea.Xml;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.QrBc;

/// <summary>
/// 二维码图片
/// </summary>
[XmlSerializable]
[HtmlTag(HtmlTag.Img)]
[ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
[GuidAttribute("43539f03-06c6-49f4-a21e-0177b8172f05")] //039f5343c606f449a21e0177b8172f05
public sealed class HtmlQrImg: HtmlImg
{
    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override string Src { get => base.Src; set => base.Src = value; }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override string SrcOriginal { get => base.SrcOriginal; set => base.SrcOriginal = value; }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override NullImageType NullImageType { get => base.NullImageType; set => base.NullImageType = value; }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override AbstractText NullText { get => base.NullText; set => base.NullText = value; }

    /// <summary>
    /// 内容
    /// </summary>
    public Expression Content
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnoreValue(QrEccLevel.Q)]
    public QrEccLevel EccLevel
    {
        get;
        set;
    } = QrEccLevel.Q;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnoreValue(10)]
    public int PixelsPerModule
    {
        get;
        set;
    } = 10;

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private int GetPixelsPerModule()
    {
        // 4 - 100是有效取值区间
        if (PixelsPerModule <= 4)
        {
            return 4;
        }

        if (PixelsPerModule >= 100)
        {
            return 100;
        }

        return PixelsPerModule;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnoreValue("")]
    public string DarkColor
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private Color GetDarkColor()
    {
        if (string.IsNullOrWhiteSpace(DarkColor))
        {
            return Color.Black;
        }

        try
        {
            Color color = ColorTranslator.FromHtml(DarkColor);
            if (color.IsEmpty && DarkColor.ToLower() != "empty")
            {
                // 尝试作为已知颜色名称解析 (备用方案)
                return Color.FromName(DarkColor);
            }
            return color;
        }
        catch
        {
            return Color.Black;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnoreValue("")]
    public string LightColor
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private Color GetLightColor()
    {
        if (string.IsNullOrWhiteSpace(LightColor))
        {
            return Color.White;
        }

        try
        {
            Color color = ColorTranslator.FromHtml(LightColor);
            if (color.IsEmpty && LightColor.ToLower() != "empty")
            {
                // 尝试作为已知颜色名称解析 (备用方案)
                return Color.FromName(LightColor);
            }
            return color;
        }
        catch
        {
            return Color.White;
        }
    }

    /// <summary>
    /// 内联方式
    /// </summary>
    [XmlIgnoreValue(false)]
    public bool IsInline
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        if (Expression.IsNullOrEmpty(Content))
        {
            Visible = false;
            return;
        }

        string content = Content.Evaluate<string>(RunningContext, CreateExpressionContext());
        if (string.IsNullOrWhiteSpace(content))
        {
            Visible = false;
            return;
        }

        if (IsInline)
        {
            byte[] imageBytes = QrBcUtil.BuildQr(Kernel, content, EccLevel, GetPixelsPerModule(), GetDarkColor(), GetLightColor(), Width, Height);
            string base64String = Convert.ToBase64String(imageBytes);
            Src = $"data:image/png;base64,{base64String}";
        }
        else
        {
            Src = UrlBuilder.Create<Get>(Kernel)
                    .Add(Get.PARAMS, Util.ZipBase64Url(BuildParams(content, EccLevel, GetPixelsPerModule(), GetDarkColor(), GetLightColor(), Width, Height)))
                    .ToAbsoluteUrl(RunningContext, Request);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void PreRenderOnDesigning()
    {
        base.PreRenderOnDesigning();

        byte[] imageBytes = QrBcUtil.BuildQr(Kernel, "www.eameta.com", EccLevel, GetPixelsPerModule(), GetDarkColor(), GetLightColor(), Width, Height);
        string base64String = Convert.ToBase64String(imageBytes);
        Src = $"data:image/png;base64,{base64String}";
    }

    #region 链接图片方式

    /// <summary>
    /// 
    /// </summary>
    /// <param name="content"></param>
    /// <param name="eccLevel"></param>
    /// <param name="pixelsPerModule"></param>
    /// <param name="darkColor"></param>
    /// <param name="lightColor"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <returns></returns>
    private static string BuildParams(string content, QrEccLevel eccLevel, int pixelsPerModule, Color darkColor, Color lightColor, int width, int height)
    {
        return Plain.Serialize(new string[]
        {
            content,
            Plain.SerializeEnum(eccLevel),
            pixelsPerModule.ToString(),
            darkColor.ToArgb().ToString(),
            lightColor.ToArgb().ToString(),
            width.ToString(),
            height.ToString()
        });
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private static (string Content, QrEccLevel EccLevel, int PixelsPerModule, Color Dark, Color Light, int Width, int Height) ParseParams(string value)
    {
        string[] items = Plain.DeserializeStringArray(value);
        return (items[0],
            Plain.DeserializeEnum<QrEccLevel>(items[1]),
            Plain.DeserializeInt32(items[2]),
            Color.FromArgb(Plain.DeserializeInt32(items[3])),
            Color.FromArgb(Plain.DeserializeInt32(items[4])),
            Plain.DeserializeInt32(items[5]),
            Plain.DeserializeInt32(items[6]));
    }

    /// <summary>
    /// 
    /// </summary>
    [QueryString(PARAMS, typeof(string), true)]
    [GuidAttribute("8e539f03-66ba-4139-8919-0179e938feb3")] //039f538eba66394189190179e938feb3
    private class Get: AbstractAsyncHttpHandler
    {
        public const string PARAMS = "p";

        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            string raw = QueryString.GetString(PARAMS);
            var args = ParseParams(Util.UnzipBase64Url(raw));

            int width = args.Width;
            int height = args.Height;
            string etag = $"{HashUtil.Compute(HashType.Sm3, BinaryFormatType.Base64UrlSafe, raw)}_{width}.{height}";
            if (EnableETag(etag))
            {
                return;
            }

            byte[] bytes = QrBcUtil.BuildQr(Kernel, args.Content, args.EccLevel, args.PixelsPerModule, args.Dark, args.Light, args.Width, args.Height);

            FileTransfer fileTransfer = new FileTransfer();
            fileTransfer.Etag = etag;
            fileTransfer.MimeType = MimeTypeMapping.PNG;
            await fileTransfer.TransferAsync(HttpContext, bytes);
        }
    }

    #endregion
}
