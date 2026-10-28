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
    static class EdataAggregateSum
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        internal static object Calculate(ICollection<Edata> sources, EntityField field)
        {
            Type dataNetType = field.DataType.NetType;
            switch (Type.GetTypeCode(dataNetType))
            {
                case TypeCode.Decimal:
                    return CalculateDecimal(sources, field);

                case TypeCode.Int32:
                    return CalculateInt32(sources, field);

                case TypeCode.Int64:
                    return CalculateInt64(sources, field);

                case TypeCode.Double:
                    return CalculateDouble(sources, field);

                case TypeCode.Single:
                    return CalculateSingle(sources, field);

                case TypeCode.Int16:
                    return CalculateInt16(sources, field);

                case TypeCode.Byte:
                    return CalculateByte(sources, field);

                default:
                    throw new NotSupportedException(dataNetType.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        private static decimal CalculateDecimal(ICollection<Edata> sources, EntityField field)
        {
            decimal result = decimal.Zero;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += (decimal)source[field];
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        private static int CalculateInt32(ICollection<Edata> sources, EntityField field)
        {
            int result = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += (int)source[field];
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        private static long CalculateInt64(ICollection<Edata> sources, EntityField field)
        {
            long result = 0L;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += (long)source[field];
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        private static double CalculateDouble(ICollection<Edata> sources, EntityField field)
        {
            double result = 0d;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += (double)source[field];
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        private static float CalculateSingle(ICollection<Edata> sources, EntityField field)
        {
            float result = 0f;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += (float)source[field];
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        private static Int16 CalculateInt16(ICollection<Edata> sources, EntityField field)
        {
            short result = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += (short)source[field];
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sources"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        private static byte CalculateByte(ICollection<Edata> sources, EntityField field)
        {
            byte result = 0;
            foreach (Edata source in sources)
            {
                if (source.Status == DataStatus.Deleting)
                {
                    continue;
                }
                result += (byte)source[field];
            }
            return result;
        }
    }
}
