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
using System.Reflection;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class CssMin
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        const int EOF = -1;

        TextReader tr;
        StringBuilder sb;
        int theA;
        int theB;
        int theLookahead = EOF;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uncompressed"></param>
        /// <returns></returns>
        public static string Minify(string uncompressed)
        {
            if (string.IsNullOrEmpty(uncompressed))
            {
                return uncompressed;
            }

            try
            {
                return new CssMin().Minify(new StringReader(uncompressed));
            }
            catch(Exception ex)
            {
                // 压缩失败时不进行压缩，返回未压缩的内容，提高容错性。
                Logger.Error("Fail to compress css.", ex);
                return uncompressed;
            }
        }

        /// <summary>
        /// Minify the input script
        /// </summary>
        /// <param name="reader"></param>
        /// <returns></returns>
        public string Minify(TextReader reader)
        {
            sb = new StringBuilder();
            tr = reader;
            theA = '\n';
            theB = 0;
            theLookahead = EOF;
            cssmin();
            return sb.ToString();
        }

        /// <summary>
        /// Excute the actual minify
        /// </summary>
        void cssmin()
        {
            action(3);
            while (theA != EOF)
            {
                switch (theA)
                {
                    case ' ':
                        {
                            switch (theB)
                            {
                                case ' ':          //body.Replace("  ", String.Empty);
                                case '{':          //body = body.Replace(" {", "{");
                                case ':':          //body = body.Replace(" {", "{");
                                case '\n':         //body = body.Replace(" \n", "\n");
                                case '\r':         //body = body.Replace(" \r", "\r");
                                case '\t':         //body = body.Replace(" \t", "\t");
                                    action(2);
                                    break;
                                default:
                                    action(1);
                                    break;
                            }
                            break;
                        }
                    case ':':
                    case ',':
                    case '\n':
                        {
                            switch (theB)
                            {
                                case ' ':         //body.Replace(": ", ":");  body.Replace(", ", ",");  
                                    action(3);
                                    break;
                                default:
                                    action(1);
                                    break;
                            }
                            break;
                        }
                    case ';':
                        {
                            switch (theB)
                            {
                                case ' ':         //body.Replace("; ", ";");  
                                case '\n':        //body = body.Replace(";\n", ";");
                                case '\r':        //body = body.Replace(";\r", ";");
                                case '\t':        //body = body.Replace(";\t", ";");
                                    action(3);
                                    break;
                                case '}':         //body.Replace(";}", "}");
                                    action(2);
                                    break;
                                default:
                                    action(1);
                                    break;
                            }
                            break;
                        }
                    case '\t':                  //body = body.Replace("\t", "");
                        action(2);
                        break;

                    default:
                        action(1);
                        break;
                }
            }
        }
        /* action -- do something! What you do is determined by the argument:
                  1    Output A. Copy B to A. Get the next B.
                  2    Copy B to A. Get the next B. (Delete A).
                  3    Get the next B. (Delete B).
        */
        void action(int d)
        {
            if (d <= 1)
            {
                put(theA);
            }
            if (d <= 2)
            {
                theA = theB;
                if (theA == '\'' || theA == '"')
                {
                    for (; ; )
                    {
                        put(theA);
                        theA = get();
                        if (theA == theB)
                        {
                            break;
                        }
                        if (theA <= '\n')
                        {
                            throw new FormatException(string.Format("Error: unterminated string literal: {0}\n", theA));
                        }
                        if (theA == '\\')
                        {
                            put(theA);
                            theA = get();
                        }
                    }
                }
            }
            if (d <= 3)
            {
                theB = next();
                if (theB == '/' && (theA == '(' || theA == ',' || theA == '=' ||
                                          theA == '[' || theA == '!' || theA == ':' ||
                                          theA == '&' || theA == '|' || theA == '?' ||
                                          theA == '{' || theA == '}' || theA == ';' ||
                                          theA == '\n'))
                {
                    put(theA);
                    put(theB);
                    for (; ; )
                    {
                        theA = get();
                        if (theA == '/')
                        {
                            break;
                        }
                        else if (theA == '\\')
                        {
                            put(theA);
                            theA = get();
                        }
                        else if (theA <= '\n')
                        {
                            break;
                            // 这里抛出异常不正确
                            // 如果存在background-image:url(/xxxxxxxxx)
                            // 即只有一个/的路径，在该行样式结束时就会出现错误（处理回车换行时）。
                            //throw new FormatException( string.Format( "Error: unterminated Regular Expression literal : {0}.\n", theA ) );
                        }
                        put(theA);
                    }
                    theB = next();
                }
            }
        }
        /* next -- get the next character, excluding comments. peek() is used to see
                  if a '/' is followed by a '/' or '*'.
        */
        int next()
        {
            int c = get();
            if (c == '/')
            {
                switch (peek())
                {
                    case '/':
                        {
                            for (; ; )
                            {
                                c = get();
                                if (c <= '\n')
                                {
                                    return c;
                                }
                            }
                        }
                    case '*':
                        {
                            get();
                            for (; ; )
                            {
                                switch (get())
                                {
                                    case '*':
                                        {
                                            if (peek() == '/')
                                            {
                                                get();
                                                return ' ';
                                            }
                                            break;
                                        }
                                    case EOF:
                                        {
                                            throw new FormatException("Error: Unterminated comment.\n");
                                        }
                                }
                            }
                        }
                    default:
                        {
                            return c;
                        }
                }
            }
            return c;
        }
        /* peek -- get the next character without getting it.
        */
        int peek()
        {
            theLookahead = get();
            return theLookahead;
        }
        /* get -- return the next character from stdin. Watch out for lookahead. If
                  the character is a control character, translate it to a space or
                  linefeed.
        */
        int get()
        {
            int c = theLookahead;
            theLookahead = EOF;
            if (c == EOF)
            {
                c = tr.Read();
            }
            if (c >= ' ' || c == '\n' || c == EOF)
            {
                return c;
            }
            if (c == '\r')
            {
                return '\n';
            }
            return ' ';
        }
        void put(int c)
        {
            sb.Append((char)c);
        }
    }
}
