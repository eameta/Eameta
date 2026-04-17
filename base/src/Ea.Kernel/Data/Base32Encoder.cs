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

namespace Ea.Data
{
    /// <summary>
    /// Base32编码器，采用小写字母和数字，以=为填充字符（注意中划线-被视为空白而忽略）。
    /// </summary>
    public class Base32Encoder
    {
        private const string DEF_ENCODING_TABLE = "abcdefghijklmnopqrstuvwxyz234567";
        private const char DEF_PADDING = '=';

        private readonly string eTable; //Encoding table
        private readonly char padding;
        private readonly byte[] dTable; //Decoding table

        public Base32Encoder() : this(DEF_ENCODING_TABLE, DEF_PADDING)
        {
        }

        public Base32Encoder(char padding) : this(DEF_ENCODING_TABLE, padding)
        {
        }

        public Base32Encoder(string encodingTable) : this(encodingTable, DEF_PADDING)
        {
        }

        public Base32Encoder(string encodingTable, char padding)
        {
            eTable = encodingTable;
            this.padding = padding;
            dTable = new byte[0x80];
            InitialiseDecodingTable();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input1"></param>
        /// <returns></returns>
        public virtual unsafe string Encode(byte[] input1)
        {
            int inputLength = input1.Length;
            // 加8是因为最多可能会有8个填充符号，之前没有加8，导致指针越界的问题，读取到乱码。
            char[] output1 = new char[inputLength*2 + 8];
            int specialLength = inputLength%5;
            int normalLength = inputLength - specialLength;
            int outputIndex = 0;

            fixed(byte* input = input1)
            fixed (char* output = output1)
            fixed(char* eT = eTable)
            {
                for (int i = 0; i < normalLength; i += 5)
                {
                    int b1 = input[i] & 0xff;
                    int b2 = input[i + 1] & 0xff;
                    int b3 = input[i + 2] & 0xff;
                    int b4 = input[i + 3] & 0xff;
                    int b5 = input[i + 4] & 0xff;

                    output[outputIndex++] = eT[(b1 >> 3) & 0x1f];
                    output[outputIndex++] = eT[((b1 << 2) | (b2 >> 6)) & 0x1f];
                    output[outputIndex++] = eT[(b2 >> 1) & 0x1f];
                    output[outputIndex++] = eT[((b2 << 4) | (b3 >> 4)) & 0x1f];
                    output[outputIndex++] = eT[((b3 << 1) | (b4 >> 7)) & 0x1f];
                    output[outputIndex++] = eT[(b4 >> 2) & 0x1f];
                    output[outputIndex++] = eT[((b4 << 3) | (b5 >> 5)) & 0x1f];
                    output[outputIndex++] = eT[b5 & 0x1f];
                }

                switch (specialLength)
                {
                    case 1:
                        {
                            int b1 = input[normalLength] & 0xff;
                            output[outputIndex++] = eT[(b1 >> 3) & 0x1f];
                            output[outputIndex++] = eT[(b1 << 2) & 0x1f];
                            output[outputIndex++] = padding;
                            output[outputIndex++] = padding;
                            output[outputIndex++] = padding;
                            output[outputIndex++] = padding;
                            output[outputIndex++] = padding;
                            output[outputIndex++] = padding;
                            break;
                        }

                    case 2:
                        {
                            int b1 = input[normalLength] & 0xff;
                            int b2 = input[normalLength + 1] & 0xff;
                            output[outputIndex++] = eT[(b1 >> 3) & 0x1f];
                            output[outputIndex++] = eT[((b1 << 2) | (b2 >> 6)) & 0x1f];
                            output[outputIndex++] = eT[(b2 >> 1) & 0x1f];
                            output[outputIndex++] = eT[(b2 << 4) & 0x1f];
                            output[outputIndex++] = padding;
                            output[outputIndex++] = padding;
                            output[outputIndex++] = padding;
                            output[outputIndex++] = padding;
                            break;
                        }
                    case 3:
                        {
                            int b1 = input[normalLength] & 0xff;
                            int b2 = input[normalLength + 1] & 0xff;
                            int b3 = input[normalLength + 2] & 0xff;
                            output[outputIndex++] = eT[(b1 >> 3) & 0x1f];
                            output[outputIndex++] = eT[((b1 << 2) | (b2 >> 6)) & 0x1f];
                            output[outputIndex++] = eT[(b2 >> 1) & 0x1f];
                            output[outputIndex++] = eT[((b2 << 4) | (b3 >> 4)) & 0x1f];
                            output[outputIndex++] = eT[(b3 << 1) & 0x1f];
                            output[outputIndex++] = padding;
                            output[outputIndex++] = padding;
                            output[outputIndex++] = padding;
                            break;
                        }
                    case 4:
                        {
                            int b1 = input[normalLength] & 0xff;
                            int b2 = input[normalLength + 1] & 0xff;
                            int b3 = input[normalLength + 2] & 0xff;
                            int b4 = input[normalLength + 3] & 0xff;
                            output[outputIndex++] = eT[(b1 >> 3) & 0x1f];
                            output[outputIndex++] = eT[((b1 << 2) | (b2 >> 6)) & 0x1f];
                            output[outputIndex++] = eT[(b2 >> 1) & 0x1f];
                            output[outputIndex++] = eT[((b2 << 4) | (b3 >> 4)) & 0x1f];
                            output[outputIndex++] = eT[((b3 << 1) | (b4 >> 7)) & 0x1f];
                            output[outputIndex++] = eT[(b4 >> 2) & 0x1f];
                            output[outputIndex++] = eT[(b4 << 3) & 0x1f];
                            output[outputIndex++] = padding;
                            break;
                        }
                }

                return new string(output, 0, outputIndex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public virtual byte[] Decode(string data)
        {
            List<Byte> outStream = new List<Byte>();

            int length = data.Length;
            while (length > 0)
            {
                if (!Ignore(data[length - 1])) break;
                length--;
            }

            int i = 0;
            int finish = length - 8;
            for (i = NextI(data, i, finish); i < finish; i = NextI(data, i, finish))
            {
                byte b1 = dTable[data[i++]];
                i = NextI(data, i, finish);
                byte b2 = dTable[data[i++]];
                i = NextI(data, i, finish);
                byte b3 = dTable[data[i++]];
                i = NextI(data, i, finish);
                byte b4 = dTable[data[i++]];
                i = NextI(data, i, finish);
                byte b5 = dTable[data[i++]];
                i = NextI(data, i, finish);
                byte b6 = dTable[data[i++]];
                i = NextI(data, i, finish);
                byte b7 = dTable[data[i++]];
                i = NextI(data, i, finish);
                byte b8 = dTable[data[i++]];

                outStream.Add((byte) ((b1 << 3) | (b2 >> 2)));
                outStream.Add((byte) ((b2 << 6) | (b3 << 1) | (b4 >> 4)));
                outStream.Add((byte) ((b4 << 4) | (b5 >> 1)));
                outStream.Add((byte) ((b5 << 7) | (b6 << 2) | (b7 >> 3)));
                outStream.Add((byte) ((b7 << 5) | b8));
            }
            DecodeLastBlock(outStream,
                                 data[length - 8], data[length - 7], data[length - 6], data[length - 5],
                                 data[length - 4], data[length - 3], data[length - 2], data[length - 1]);

            return outStream.ToArray();
        }

        private int DecodeLastBlock(ICollection<byte> outStream, char c1, char c2, char c3, char c4, char c5, char c6, char c7, char c8)
        {
            if (c3 == padding)
            {
                byte b1 = dTable[c1];
                byte b2 = dTable[c2];
                outStream.Add((byte) ((b1 << 3) | (b2 >> 2)));
                return 1;
            }

            if (c5 == padding)
            {
                byte b1 = dTable[c1];
                byte b2 = dTable[c2];
                byte b3 = dTable[c3];
                byte b4 = dTable[c4];
                outStream.Add((byte) ((b1 << 3) | (b2 >> 2)));
                outStream.Add((byte) ((b2 << 6) | (b3 << 1) | (b4 >> 4)));
                return 2;
            }

            if (c6 == padding)
            {
                byte b1 = dTable[c1];
                byte b2 = dTable[c2];
                byte b3 = dTable[c3];
                byte b4 = dTable[c4];
                byte b5 = dTable[c5];

                outStream.Add((byte) ((b1 << 3) | (b2 >> 2)));
                outStream.Add((byte) ((b2 << 6) | (b3 << 1) | (b4 >> 4)));
                outStream.Add((byte) ((b4 << 4) | (b5 >> 1)));
                return 3;
            }

            if (c8 == padding)
            {
                byte b1 = dTable[c1];
                byte b2 = dTable[c2];
                byte b3 = dTable[c3];
                byte b4 = dTable[c4];
                byte b5 = dTable[c5];
                byte b6 = dTable[c6];
                byte b7 = dTable[c7];

                outStream.Add((byte) ((b1 << 3) | (b2 >> 2)));
                outStream.Add((byte) ((b2 << 6) | (b3 << 1) | (b4 >> 4)));
                outStream.Add((byte) ((b4 << 4) | (b5 >> 1)));
                outStream.Add((byte) ((b5 << 7) | (b6 << 2) | (b7 >> 3)));
                return 4;
            }

            else
            {
                byte b1 = dTable[c1];
                byte b2 = dTable[c2];
                byte b3 = dTable[c3];
                byte b4 = dTable[c4];
                byte b5 = dTable[c5];
                byte b6 = dTable[c6];
                byte b7 = dTable[c7];
                byte b8 = dTable[c8];
                outStream.Add((byte) ((b1 << 3) | (b2 >> 2)));
                outStream.Add((byte) ((b2 << 6) | (b3 << 1) | (b4 >> 4)));
                outStream.Add((byte) ((b4 << 4) | (b5 >> 1)));
                outStream.Add((byte) ((b5 << 7) | (b6 << 2) | (b7 >> 3)));
                outStream.Add((byte) ((b7 << 5) | b8));
                return 5;
            }
        }

        private static int NextI(string data, int i, int finish)
        {
            while ((i < finish) && Ignore(data[i])) i++;

            return i;
        }

        private static bool Ignore(char c)
        {
            return (c == '\n') || (c == '\r') || (c == '\t') || (c == ' ') || (c == '-');
        }

        private void InitialiseDecodingTable()
        {
            for (int i = 0; i < eTable.Length; i++)
            {
                dTable[eTable[i]] = (byte) i;
            }
        }
    }
}