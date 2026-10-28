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
using System.IO;
using System.Text;

namespace Ea.Text
{
    /// <summary>
    /// 文本编码侦测
    /// http://www.cnblogs.com/mutuan/archive/2011/11/20/2255930.html
    /// http://www.cnblogs.com/baoquan/archive/2007/12/04/981721.html
    /// </summary>
    public static class EncodingDetect
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static Encoding GetEncoding(string filePath)
        {
            ArgumentValidation.CheckEmpty("filePath", filePath);

            byte[] bytes = new byte[1024];
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                // 先读三个字节测试，提高速度
                fs.Read(bytes, 0, 3);
                Encoding encoding;
                if (TryGetByBom(bytes, out encoding))
                {
                    return encoding;
                }

                // 读取更多的字节，采用概率分析方式
                fs.Read(bytes, 3, 1024 - 3);
            }

            int probability = GetUtf8Probability(bytes);
            return probability > 80 ? Encoding.UTF8 : Encoding.Default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static Encoding GetEncoding(Stream stream)
        {
            ArgumentValidation.CheckNull("stream", stream);

            byte[] bytes = new byte[1024];

            // 先读三个字节测试，提高速度
            stream.Read(bytes, 0, 3);
            Encoding encoding;
            if (TryGetByBom(bytes, out encoding))
            {
                return encoding;
            }

            // 读取更多的字节，采用概率分析方式
            stream.Read(bytes, 3, 1024 - 3);
            int probability = GetUtf8Probability(bytes);
            return probability > 80 ? Encoding.UTF8 : Encoding.Default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rawBytes"></param>
        /// <returns></returns>
        public static Encoding GetEncoding(byte[] rawBytes)
        {
            ArgumentValidation.CheckNull("rawBytes", rawBytes);

            if (rawBytes.Length < 3)
            {
                return Encoding.Default;
            }

            Encoding encoding;
            if (TryGetByBom(rawBytes, out encoding))
            {
                return encoding;
            }

            int probability = GetUtf8Probability(rawBytes);
            return probability > 80 ? Encoding.UTF8 : Encoding.Default;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rawBytes"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        private static bool TryGetByBom(byte[] rawBytes, out Encoding encoding)
        {
            byte first = rawBytes[0];
            if (first == 0xEF && rawBytes[1] == 0xBB && rawBytes[2] == 0xBF)
            {
                encoding = Encoding.UTF8;
                return true;
            }
            if (first == 0xFE && rawBytes[1] == 0xFF && rawBytes[2] == 0x00)
            {
                encoding = Encoding.BigEndianUnicode;
                return true;
            }
            if (first == 0xFF && rawBytes[1] == 0xFE && rawBytes[2] == 0x41)
            {
                encoding = Encoding.Unicode;
                return true;
            }

            encoding = null;
            return false;
        }

        /// <summary>
        /// 获取字节流为Utf-8编码格式的概率
        /// </summary>
        /// <param name="rawBytes"></param>
        /// <returns></returns>
        /// <remarks>
        /// http://blog.csdn.net/zdg/article/details/272643
        /// </remarks>
        private static int GetUtf8Probability(byte[] rawBytes)
        {
            int rawBytesLength = rawBytes.Length;
            int goodBytesCount = 0, asciiBytesCount = 0;

            // Maybe also use UTF8 Byte Order Mark:  EF BB BF

            // Check to see if characters fit into acceptable ranges
            for (int i = 0; i < rawBytesLength; i++)
            {
                if ((rawBytes[i] & (byte)0x7F) == rawBytes[i])
                {  // One byte
                    asciiBytesCount++;
                    // Ignore ASCII, can throw off count
                }
                else
                {
                    int rawInt0 = Convert.ToInt16(rawBytes[i]);
                    int rawInt1 = Convert.ToInt16(rawBytes[i + 1]);
                    int rawInt2 = Convert.ToInt16(rawBytes[i + 2]);

                    if (256 - 64 <= rawInt0 && rawInt0 <= 256 - 33 && i + 1 < rawBytesLength && 256 - 128 <= rawInt1 && rawInt1 <= 256 - 65)
                    {
                        // Two bytes
                        goodBytesCount += 2;
                        i++;
                    }
                    else if (256 - 32 <= rawInt0 && rawInt0 <= 256 - 17 && i + 2 < rawBytesLength
                        && 256 - 128 <= rawInt1 && rawInt1 <= 256 - 65 && 256 - 128 <= rawInt2 && rawInt2 <= 256 - 65)
                    {
                        // Three bytes
                        goodBytesCount += 3;
                        i += 2;
                    }
                }
            }

            if (asciiBytesCount == rawBytesLength)
            {
                return 0;
            }

            int score = (int)(100 * ((float)goodBytesCount / (float)(rawBytesLength - asciiBytesCount)));

            // If not above 98, reduce to zero to prevent coincidental matches
            // Allows for some (few) bad formed sequences
            if (score > 98)
            {
                return score;
            }
            if (score > 95 && goodBytesCount > 30)
            {
                return score;
            }
            return 0;
        }
    }
}
