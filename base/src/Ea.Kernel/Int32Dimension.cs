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
using Ea.PlainSerialization;
using Ea.Properties;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public struct Int32Dimension: IXmlIgnoreDynamic
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly Int32Dimension Zero = new Int32Dimension(0, 0);

        /// <summary>
        /// 
        /// </summary>
        public static readonly Int32Dimension Unit = new Int32Dimension(1, 1);

        private readonly int width;
        private readonly int height;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public Int32Dimension(int width, int height) : this()
        {
            this.width = width;
            this.height = height;
        }

        /// <summary>
        /// 高度
        /// </summary>
        public int Height
        {
            get { return height; }
        }

        /// <summary>
        /// 宽度
        /// </summary>
        public int Width
        {
            get { return width; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Int32Dimension OffsetWidth(int value)
        {
            return new Int32Dimension(width + value, height);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public Int32Dimension OffsetHeight(int value)
        {
            return new Int32Dimension(width, height + value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj is Int32Dimension target)
            {
                return target.height == height && target.width == width;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return width.GetHashCode() ^ height.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Concat(Width, Formatter.COMMA, Height);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value1"></param>
        /// <param name="value2"></param>
        /// <returns></returns>
        public static bool operator ==( Int32Dimension value1, Int32Dimension value2 )
        {
            return Equals(value1, value2);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value1"></param>
        /// <param name="value2"></param>
        /// <returns></returns>
        public static bool operator !=(Int32Dimension value1, Int32Dimension value2)
        {
            return !Equals(value1, value2);
        }

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<Int32Dimension>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, Int32Dimension value)
            {
                return value.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override Int32Dimension Deserialize(Kernel kernel, string text)
            {
                int index = text.IndexOf(',');
                if (index < 0)
                {
                    throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Int32Dimension_InvalidFormat, text));
                }
                try
                {
                    return new Int32Dimension(Plain.DeserializeInt32(text.Substring(0, index)), Plain.DeserializeInt32(text.Substring(index + 1)));
                }
                catch (Exception ex)
                {
                    throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Int32Dimension_InvalidFormat, text), ex);
                }
            }
        }

        #endregion

        #region IXmlIgnoreDynamic.IsXmlIgnore

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => Height == 0 && Width == 0;
        }

        #endregion
    }
}
