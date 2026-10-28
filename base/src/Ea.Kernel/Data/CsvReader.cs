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
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CsvReader : IDataReader
    {
        private StreamReader reader;
        private StringReader stringReader;
        private string[] currents;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        public CsvReader(Stream stream) : this(stream, Encoding.UTF8)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="encoding"></param>
        public CsvReader(Stream stream, Encoding encoding)
        {
            ArgumentValidation.CheckNull(nameof(stream), stream);
            ArgumentValidation.CheckNull(nameof(encoding), encoding);
            reader = new StreamReader(stream, encoding);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stringReader"></param>
        public CsvReader(StringReader stringReader)
        {
            ArgumentValidation.CheckNull(nameof(stringReader), stringReader);
            this.stringReader = stringReader;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Close()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public DataTable GetSchemaTable()
        {
            string[] firstRow = null;
            List<int> lengths = new List<int>();
            while (Read())
            {
                if (firstRow == null)
                {
                    firstRow = currents;
                }
                if (lengths.Count < currents.Length)
                {
                    int[] newArray = new int[currents.Length - lengths.Count];
                    lengths.AddRange(newArray);
                }

                for (int i = 0; i < currents.Length; i++)
                {
                    lengths[i] = Math.Max(lengths[i], (currents[i] ?? String.Empty).Length);
                }
            }

            DataTable dataTable = new DataTable("t1");
            int fieldCounter = 0;
            foreach (int length in lengths)
            {
                string colummName = String.Format("f{0}", fieldCounter);
                if (firstRow != null && fieldCounter < firstRow.Length)
                {
                    colummName = firstRow[fieldCounter].Trim();
                }
                dataTable.Columns.Add(new DataColumn(colummName, typeof(string)));
                fieldCounter++;
            }
            return dataTable;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool NextResult()
        {
            return Read();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool Read()
        {
            bool isFirstLine;
            string line = null;
            List<string> lines = new List<string>();
            StringBuilder buffer = new StringBuilder();
            do
            {
                isFirstLine = (line == null);
                line = ReadLine();
                if (line == null)
                {
                    return false;
                }
            } while (ReadLine(line, isFirstLine, ref buffer, ref lines));

            currents = lines.ToArray();
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string ReadLine()
        {
            return reader != null ? reader.ReadLine() : stringReader.ReadLine();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="line"></param>
        /// <param name="isFirstLine"></param>
        /// <param name="buffer"></param>
        /// <param name="lines"></param>
        /// <returns></returns>
        internal static bool ReadLine(string line, bool isFirstLine, ref StringBuilder buffer, ref List<string> lines)
        {
            bool inQuoted = !isFirstLine;
            // 标记项内容中出现的连续引号中的第一个（项内容中连续两个引号处理为引号）
            bool firstQuote = false;
            bool inField = inQuoted;

            if (!isFirstLine)
            {
                buffer.Append(Environment.NewLine);
            }

            foreach (char chr in line)
            {
                if (chr == '"')
                {
                    if (inField)
                    {
                        if (inQuoted)
                        {
                            if (firstQuote)
                            {
                                buffer.Append(chr);
                                firstQuote = false;
                            }
                            else
                            {
                                firstQuote = true;
                            }
                        }
                        else
                        {
                            buffer.Append(chr);
                        }
                    }
                    else
                    {
                        inField = inQuoted = true;
                    }
                }
                else if (chr == ',')
                {
                    // 逗号处理分两种：项分隔符和项内容
                    // 如果处于项引用情况下，按项内容处理；否则按项分隔符处理。
                    if (inField)
                    {
                        if (inQuoted)
                        {
                            if (firstQuote)
                            {
                                firstQuote = inField = inQuoted = false;
                                lines.Add(buffer.ToString());
                                buffer = new StringBuilder();
                            }
                            else
                            {
                                buffer.Append(chr);
                            }
                        }
                        else
                        {
                            inField = false;
                            lines.Add(buffer.ToString());
                            buffer = new StringBuilder();
                        }
                    }
                    else
                    {
                        lines.Add(buffer.ToString());
                        buffer = new StringBuilder();
                    }
                }
                else
                {
                    // 项内容处理
                    buffer.Append(chr);
                    inField = true;
                }
            }

            if (inQuoted)
            {
                if (firstQuote)
                {
                    // 行最后的引号，视为关闭引号
                    lines.Add(buffer.ToString());
                    inQuoted = false;
                }
            }
            else
            {
                lines.Add(buffer.ToString());
            }

            return inQuoted;
        }

        public int Depth
        {
            get { throw new NotImplementedException(); }
        }

        public bool IsClosed
        {
            get { throw new NotImplementedException(); }
        }

        public int RecordsAffected
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            reader = null;
            stringReader = null;
        }

        public string GetName(int i)
        {
            throw new NotImplementedException();
        }

        public string GetDataTypeName(int i)
        {
            throw new NotImplementedException();
        }

        public Type GetFieldType(int i)
        {
            throw new NotImplementedException();
        }

        public object GetValue(int i)
        {
            return currents[i];
        }

        public int GetValues(object[] values)
        {
            throw new NotImplementedException();
        }

        public int GetOrdinal(string name)
        {
            throw new NotImplementedException();
        }

        public bool GetBoolean(int i)
        {
            throw new NotImplementedException();
        }

        public byte GetByte(int i)
        {
            throw new NotImplementedException();
        }

        public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
        {
            throw new NotImplementedException();
        }

        public char GetChar(int i)
        {
            throw new NotImplementedException();
        }

        public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
        {
            throw new NotImplementedException();
        }

        public Guid GetGuid(int i)
        {
            throw new NotImplementedException();
        }

        public short GetInt16(int i)
        {
            throw new NotImplementedException();
        }

        public int GetInt32(int i)
        {
            throw new NotImplementedException();
        }

        public long GetInt64(int i)
        {
            throw new NotImplementedException();
        }

        public float GetFloat(int i)
        {
            throw new NotImplementedException();
        }

        public double GetDouble(int i)
        {
            throw new NotImplementedException();
        }

        public string GetString(int i)
        {
            if (currents != null && i < currents.Length)
            {
                return currents[i];
            }
            return null;
        }

        public decimal GetDecimal(int i)
        {
            throw new NotImplementedException();
        }

        public DateTime GetDateTime(int i)
        {
            throw new NotImplementedException();
        }

        public IDataReader GetData(int i)
        {
            throw new NotImplementedException();
        }

        public bool IsDBNull(int i)
        {
            return GetString(i) == null;
        }

        public int FieldCount
        {
            get { return currents != null ? currents.Length : 0; }
        }

        public object this[int i]
        {
            get { return GetString(i); }
        }

        public object this[string name]
        {
            get { throw new NotImplementedException(); }
        }

        #region 帮助类

        /// <summary>
        /// 给定文件的路径，读取文件的二进制数据，判断文件的编码类型
        /// </summary>
        /// <param name="fileName">文件路径</param>
        /// <returns>文件的编码类型</returns>
        public static Encoding DetectEncoding(string fileName)
        {
            ArgumentValidation.CheckEmpty("fileName", fileName);
            FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            Encoding r = DetectEncoding(fs);
            fs.Close();
            return r;
        }

        /// <summary>
        /// 通过给定的文件流，判断文件的编码类型
        /// </summary>
        /// <param name="fs">文件流</param>
        /// <returns>文件的编码类型</returns>
        public static Encoding DetectEncoding(FileStream fs)
        {
            //byte[] unicode = new byte[] {0xFF, 0xFE, 0x41};
            //byte[] unicodeBig = new byte[] {0xFE, 0xFF, 0x00};
            //byte[] utf8 = new byte[] {0xEF, 0xBB, 0xBF}; //带BOM
            Encoding reVal = Encoding.Default;

            BinaryReader r = new BinaryReader(fs, Encoding.Default);
            int i;
            int.TryParse(fs.Length.ToString(CultureInfo.InvariantCulture), out i);
            byte[] ss = r.ReadBytes(i);
            if (IsUtf8Bytes(ss) || (ss[0] == 0xEF && ss[1] == 0xBB && ss[2] == 0xBF))
            {
                reVal = Encoding.UTF8;
            }
            else if (ss[0] == 0xFE && ss[1] == 0xFF && ss[2] == 0x00)
            {
                reVal = Encoding.BigEndianUnicode;
            }
            else if (ss[0] == 0xFF && ss[1] == 0xFE && ss[2] == 0x41)
            {
                reVal = Encoding.Unicode;
            }
            r.Close();
            return reVal;
        }

        /// <summary>
        /// 判断是否是不带 BOM 的 UTF8 格式
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private static bool IsUtf8Bytes(byte[] data)
        {
            // 计算当前正分析的字符应还有的字节数
            int charByteCounter = 1;
            for (int i = 0; i < data.Length; i++)
            {
                // 当前分析的字节
                byte curByte = data[i];
                if (charByteCounter == 1)
                {
                    if (curByte >= 0x80)
                    {
                        //判断当前
                        while (((curByte <<= 1) & 0x80) != 0)
                        {
                            charByteCounter++;
                        }
                        //标记位首位若为非0 则至少以2个1开始 如:110XXXXX...........1111110X　
                        if (charByteCounter == 1 || charByteCounter > 6)
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    //若是UTF-8 此时第一位必须为1
                    if ((curByte & 0xC0) != 0x80)
                    {
                        return false;
                    }
                    charByteCounter--;
                }
            }
            if (charByteCounter > 1)
            {
                throw new Exception("非预期的byte格式");
            }
            return true;
        }

        #endregion
    }
}