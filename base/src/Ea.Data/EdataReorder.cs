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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 顺序调整器，调整顺序数符合当前顺序要求。
    /// 规则：顺序数从小到大（升序）排序；初始为 1、2、3…（步长 1）。
    /// 若列表已严格升序则不改动；否则按列表顺序（升序，最小顺序数在前）整体重排为 1..N。
    /// 局部插入/移动（如取相邻均值 2.5）请优先由上层完成，本类用于顺序的规整与兜底。
    /// </summary>
    public sealed class EdataReorder
    {
        readonly EntityField ordinalField;
        readonly List<Edata> datas;

        /// <summary>
        /// 顺序调整器
        /// </summary>
        /// <param name="ordinalField">顺序字段</param>
        /// <param name="datas">数据列表（按目标展示顺序，最小顺序数在前）</param>
        public EdataReorder(EntityField ordinalField, List<Edata> datas)
        {
            this.ordinalField = ordinalField;
            this.datas = datas ?? new List<Edata>();

            ReorderIfNeed();
        }

        /// <summary>
        /// 已严格升序则不改动，否则整体重排为 1..N
        /// </summary>
        private void ReorderIfNeed()
        {
            for (int i = 0; i + 1 < datas.Count; i++)
            {
                object previous = datas[i][ordinalField];
                object current = datas[i + 1][ordinalField];
                if (previous == null || current == null || BaseTypeUtil.Compare(previous, current) >= 0)
                {
                    ReorderAll();
                    return;
                }
            }
        }

        /// <summary>
        /// 按列表顺序重排为 1、2、3…（步长 1）
        /// </summary>
        private void ReorderAll()
        {
            for (int i = 0; i < datas.Count; i++)
            {
                datas[i][ordinalField] = Convert.ChangeType(i + 1, ordinalField.DataType.NetType);
            }
        }

        /// <summary>
        /// 顺序数是否为空（未装填）：null、空字符串或数值 0 均视为未装填（顺序数从 1 开始，
        /// 0 由空输入/未填写产生；前端插入到首行之前取 0 与首值的中间值如 0.5，不产生 0）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsEmptyOrdinal(object value)
        {
            if (value == null)
            {
                return true;
            }

            if (value is string stringValue)
            {
                if (stringValue.Length == 0)
                {
                    return true;
                }
            }

            try
            {
                return Convert.ToDecimal(value, System.Globalization.CultureInfo.InvariantCulture) == 0m;
            }
            catch
            {
                // 非数值一律视为已装填
                return false;
            }
        }

        /// <summary>
        /// 顺序数的下一个值（+1，保持原类型）。用于追加到末尾。
        /// </summary>
        /// <param name="ordinal"></param>
        /// <returns></returns>
        public static object NextOrdinal(object ordinal)
        {
            if (ordinal == null)
            {
                throw new ArgumentNullException(nameof(ordinal));
            }

            return Convert.ChangeType(Convert.ToDecimal(ordinal, System.Globalization.CultureInfo.InvariantCulture) + 1m, ordinal.GetType());
        }

        /// <summary>
        /// 取两个顺序数之间的均值（高精度小数）。无法取得有效中间值时返回 false。
        /// 例如 2、3 之间的均值是 2.5；1、2 之间的均值是 1.5。
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static bool MiddleOrdinal(object start, object end, out object result)
        {
            result = null;
            if (start == null || end == null)
            {
                return false;
            }

            if (BaseTypeUtil.Compare(start, end) == 0)
            {
                return false;
            }

            decimal startDecimal = Convert.ToDecimal(start, System.Globalization.CultureInfo.InvariantCulture);
            decimal endDecimal = Convert.ToDecimal(end, System.Globalization.CultureInfo.InvariantCulture);
            decimal middle = (startDecimal + endDecimal) / 2m;
            // 精度不足时均值会等于端点，视为无法细分
            if (middle == startDecimal || middle == endDecimal)
            {
                return false;
            }

            // 整型字段无法表示小数均值（如 Int32 无法表示 1.5），视为无法细分
            Type ordinalType = start.GetType();
            if (IsIntegralType(ordinalType))
            {
                return false;
            }

            try
            {
                result = Convert.ChangeType(middle, ordinalType);
            }
            catch (Exception)
            {
                // 目标类型无法表示均值，视为无法细分
                return false;
            }
            return true;
        }

        /// <summary>
        /// 是否为整型顺序数字段类型（整型无法存储插入/移动产生的小数均值）
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static bool IsIntegralType(Type type)
        {
            if (type == typeof(byte) || type == typeof(sbyte)
                || type == typeof(short) || type == typeof(ushort)
                || type == typeof(int) || type == typeof(uint)
                || type == typeof(long) || type == typeof(ulong))
            {
                return true;
            }
            return false;
        }
    }
}
