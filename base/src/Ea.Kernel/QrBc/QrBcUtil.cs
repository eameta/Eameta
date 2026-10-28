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

using Ea.Security;
using Ea.UI;
using Microsoft.CodeAnalysis.CSharp;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.QrBc;

/// <summary>
/// 二维码和条形码工具类
/// </summary>
public static class QrBcUtil
{
    /// <summary>
    /// 生成二维码图片
    /// </summary>
    /// <param name="kernel"></param>
    /// <param name="text"></param>
    /// <param name="eccLevel"></param>
    /// <param name="pixelsPerModule"></param>
    /// <param name="darkColor"></param>
    /// <param name="lightColor"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <returns></returns>
    public static byte[] BuildQr(Kernel kernel, string text, QrEccLevel eccLevel, int pixelsPerModule, Color darkColor, Color lightColor, int width, int height)
    {
        //string hash = HashUtil.Compute($"{text}_{width}.{height}_{eccLevel}_{pixelsPerModule}_{darkColor}_{lightColor}", HashType.Sm3, BinaryFormatType.Base64UrlSafe);

        using (var qrGenerator = new QRCodeGenerator())
        using (var qrCodeData = qrGenerator.CreateQrCode(text, ToECCLevel(eccLevel)))
        using (var qrCode = new PngByteQRCode(qrCodeData))
        {
            byte[] raw = qrCode.GetGraphic(pixelsPerModule, darkColor, lightColor);
            if (width <= 0 && height <= 0)
            {
                return raw;
            }

            return ImageUtil.Scale(raw, width, height);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="ecclLevel"></param>
    /// <returns></returns>
    private static QRCodeGenerator.ECCLevel ToECCLevel(QrEccLevel ecclLevel)
    {
        switch (ecclLevel)
        {
            case QrEccLevel.L:
                return QRCodeGenerator.ECCLevel.L;

            case QrEccLevel.M:
                return QRCodeGenerator.ECCLevel.M;

            case QrEccLevel.Q:
                return QRCodeGenerator.ECCLevel.Q;

            default:
                return QRCodeGenerator.ECCLevel.H;
        }
    }
}
