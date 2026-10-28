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
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 压缩的Base32编码器，采用易于区别的小写字母和数字，并去掉末尾的填充字符（注意中划线-被视为空白而忽略）。
    /// </summary>
    public sealed class ZBase32Encoder : Base32Encoder
    {
        //zBase32 encoding table: See http://zooko.com/repos/z-base-32/base32/DESIGN
        private const string DEF_ENCODING_TABLE = "ybndrfg8ejkmcpqxot1uwisza345h769";
        private const char DEF_PADDING = '=';

        /// <summary>
        /// 压缩的Base32编码器，采用易于区别的小写字母和数字，并去掉末尾的填充字符（注意中划线-被视为空白而忽略）。
        /// </summary>
        public ZBase32Encoder()
            : base(DEF_ENCODING_TABLE, DEF_PADDING)
        {
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public override string Encode(byte[] input)
        {
            string encoded = base.Encode(input);
            return encoded.TrimEnd(DEF_PADDING);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public override byte[] Decode(string data)
        {
            //Guess the original data size
            int expectedOrigSize = Convert.ToInt32(Math.Floor(data.Length / 1.6));
            int expectedPaddedLength = 8 * Convert.ToInt32(Math.Ceiling(expectedOrigSize / 5.0));
            string base32Data = data.PadRight(expectedPaddedLength, DEF_PADDING).ToLower();

            return base.Decode(base32Data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string FromComb(Comb value)
        {
            return new ZBase32Encoder().Encode(value.ToByteArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Comb ToComb(string data)
        {
            ArgumentValidation.CheckNull("data", data);

            byte[] bytes = new ZBase32Encoder().Decode(data);
            if(bytes.Length == 16)
            {
                return Comb.NewComb(bytes);
            }

            byte[] bytes16 = new byte[16];
            Array.Copy(bytes, bytes16, Math.Min(bytes.Length, 16));

            return Comb.NewComb(bytes16);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string FromUInt(UInt32 value)
        {
            byte[] bytes;
            if (value <= 255)
            {
                bytes = new byte[] { Convert.ToByte(value) };
            }
            else if (value <= UInt16.MaxValue)
            {
                bytes = BitConverter.GetBytes(Convert.ToUInt16(value));
            }
            else
            {
                bytes = BitConverter.GetBytes(value);
            }
            return new ZBase32Encoder().Encode(bytes);
        }
    }
}