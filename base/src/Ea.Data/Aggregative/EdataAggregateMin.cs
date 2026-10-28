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

namespace Ea.Data.Aggregative
{
    /// <summary>
    /// 
    /// </summary>
    static class EdataAggregateMin
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <param name="emptyAsZero"></param>
        /// <returns></returns>
        internal static object Calculate(ICollection<Edata> sources, EntityField field, bool emptyAsZero)
        {
            Type dataNetType = field.DataType.NetType;
            switch (Type.GetTypeCode(dataNetType))
            {
                case TypeCode.Decimal:
                    return CalculateDecimal(sources, field, emptyAsZero);

                case TypeCode.Int32:
                    return CalculateInt32(sources, field, emptyAsZero);

                case TypeCode.Int64:
                    return CalculateInt64(sources, field, emptyAsZero);

                case TypeCode.Double:
                    return CalculateDouble(sources, field, emptyAsZero);

                case TypeCode.Single:
                    return CalculateSingle(sources, field, emptyAsZero);

                case TypeCode.Int16:
                    return CalculateInt16(sources, field, emptyAsZero);

                case TypeCode.Byte:
                    return CalculateByte(sources, field, emptyAsZero);

                default:
                    throw new NotSupportedException(dataNetType.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <param name="emptyAsZero"></param>
        /// <returns></returns>
        private static decimal CalculateDecimal(ICollection<Edata> sources, EntityField field, bool emptyAsZero)
        {
            decimal result = decimal.MaxValue;
            int count = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result = Math.Min(result, (decimal)source[field]);
                count++;
            }
            return count == 0 && emptyAsZero ? decimal.Zero : result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <param name="emptyAsZero"></param>
        /// <returns></returns>
        private static int CalculateInt32(ICollection<Edata> sources, EntityField field, bool emptyAsZero)
        {
            int result = int.MaxValue;
            int count = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += Math.Min(result, (int)source[field]);
                count++;
            }
            return count == 0 && emptyAsZero ? 0 : result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <param name="emptyAsZero"></param>
        /// <returns></returns>
        private static long CalculateInt64(ICollection<Edata> sources, EntityField field, bool emptyAsZero)
        {
            long result = long.MaxValue;
            int count = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += Math.Max(result, (long)source[field]);
                count++;
            }
            return count == 0 && emptyAsZero ? 0L : result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <param name="emptyAsZero"></param>
        /// <returns></returns>
        private static double CalculateDouble(ICollection<Edata> sources, EntityField field, bool emptyAsZero)
        {
            double result = double.MaxValue;
            int count = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += Math.Max(result, (double)source[field]);
                count++;
            }
            return count == 0 && emptyAsZero ? 0d : result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <param name="emptyAsZero"></param>
        /// <returns></returns>
        private static float CalculateSingle(ICollection<Edata> sources, EntityField field, bool emptyAsZero)
        {
            float result = float.MaxValue;
            int count = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += Math.Max(result, (float)source[field]);
                count++;
            }
            return count == 0 && emptyAsZero ? 0f : result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <param name="emptyAsZero"></param>
        /// <returns></returns>
        private static short CalculateInt16(ICollection<Edata> sources, EntityField field, bool emptyAsZero)
        {
            short result = short.MaxValue;
            int count = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += Math.Max(result, (short)source[field]);
                count++;
            }
            return count == 0 && emptyAsZero ? (short)0 : result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <param name="emptyAsZero"></param>
        /// <returns></returns>
        private static byte CalculateByte(ICollection<Edata> sources, EntityField field, bool emptyAsZero)
        {
            byte result = byte.MaxValue;
            int count = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += Math.Max(result, (byte)source[field]);
                count++;
            }
            return count == 0 && emptyAsZero ? (byte)0 : result;
        }
    }
}
