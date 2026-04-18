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

using Ea.Data.Primitive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 顺序调整器，调整顺序数符合当前顺序要求
    /// </summary>
    public sealed class EdataReorder
    {
        readonly EntityField ordinalField;
        // current, previous, next -> cpn
        readonly List<(Edata, Edata, Edata)> cpns;

        /// <summary>
        /// 顺序调整器
        /// </summary>
        /// <param name="ordinalField">顺序字段（逆序）</param>
        /// <param name="datas"></param>
        public EdataReorder(EntityField ordinalField, List<Edata> datas)
        {
            this.ordinalField = ordinalField;
            cpns = new(datas.Count);
            for(int i = 0; i < datas.Count; i++)
            {
                var cpn = (datas[i], i == 0 ? null: datas[i-1], i < datas.Count - 1 ? datas[i + 1]: null);
                cpns.Add(cpn);
            }

            Do();
        }

        /// <summary>
        /// 
        /// </summary>
        private void Do()
        {
            // 先尝试最小改动
            int alterCounter = 0;
            foreach(var cpn in cpns)
            {
                Edata current = cpn.Item1,
                    previous = cpn.Item2,
                    next = cpn.Item3;

                if (previous == null)
                {
                    // 首条
                    if (!IsOK(current, next))
                    {
                        // 
                        current[ordinalField] = PreviousOrdinal(current[ordinalField]);
                        alterCounter++;
                    }
                }
                else if (next == null)
                {
                    // 末条
                    if (!IsOK(previous, current))
                    {
                        // 
                        current[ordinalField] = NextOrdinal(current[ordinalField]);
                        alterCounter++;
                    }
                }
                else
                {
                    // 中间
                    if (!IsOK(previous, current) || !IsOK(current, next))
                    {
                        object middle;
                        if (MiddleOrdinal(previous[ordinalField], next[ordinalField], out middle))
                        {
                            current[ordinalField] = NextOrdinal(current[ordinalField]);
                        }
                        else
                        {
                            // 无法获取中间值，提前中断
                            alterCounter = int.MaxValue;
                            break;
                        }
                        alterCounter++;
                    }
                }
            }

            if (alterCounter <= 1)
            {
                return;
            }

            ReorderAll();
        }

        /// <summary>
        /// 当前数据是否在目标数据之前
        /// </summary>
        /// <param name="current"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        private bool IsOK(Edata current, Edata target)
        {
            int result = BaseTypeUtil.Compare(current[ordinalField], target[ordinalField]);
            if (result > 0)
            {
                return true;
            }
            else if (result == 0)
            {
                return Comparer<Comb>.Default.Compare(current.Id, target.Id) < 0;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        private void ReorderAll()
        {
            object ordinal = GetFirstOrdinal(ordinalField);
            foreach (var cpn in cpns)
            {
                Edata current = cpn.Item1;
                ordinal = NextOrdinal(ordinal);
                current[ordinalField] = ordinal;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        private object GetFirstOrdinal(EntityField field)
        {
            if (field.DataType is Int32Type)
            {
                return 10 * cpns.Count;
            }
            else
            {
                return Convert.ChangeType(cpns.Count, field.DataType.NetType);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ordinal"></param>
        /// <returns></returns>
        private static object NextOrdinal(object ordinal)
        {
            if (ordinal is int intOrdinal)
            {
                return intOrdinal - 10;
            }
            else if (ordinal is decimal decimalOrdinal)
            {
                return decimalOrdinal - 1;
            }
            else if (ordinal is double doubleOrdinal)
            {
                return doubleOrdinal - 1;
            }
            else if (ordinal is Single singleOrdinal)
            {
                return singleOrdinal - 1;
            }
            else if (ordinal is long longOrdinal)
            {
                return longOrdinal - 1;
            }
            else
            {
                throw new NotSupportedException(ordinal.GetType().FullName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ordinal"></param>
        /// <returns></returns>
        private static object PreviousOrdinal(object ordinal)
        {
            if (ordinal is int intOrdinal)
            {
                return intOrdinal + 10;
            }
            else if (ordinal is decimal decimalOrdinal)
            {
                return decimalOrdinal + 1;
            }
            else if (ordinal is double doubleOrdinal)
            {
                return doubleOrdinal +1;
            }
            else if (ordinal is Single singleOrdinal)
            {
                return singleOrdinal + 1;
            }
            else if (ordinal is long longOrdinal)
            {
                return longOrdinal + 1;
            }
            else
            {
                throw new NotSupportedException(ordinal.GetType().FullName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private static bool MiddleOrdinal(object start, object end, out object result)
        {
            if (BaseTypeUtil.Compare(start, end) == 0)
            {
                result = null;
                return false;
            }

            if (start is int startIntOrdinal)
            {
                result = (startIntOrdinal + (int)end) / 2;
                return startIntOrdinal != (int)result;
            }
            else if (start is decimal startDecimalOrdinal)
            {
                result = (startDecimalOrdinal + (decimal)end) / 2;
                return startDecimalOrdinal != (decimal)result;
            }
            else if (start is double startDoubleOrdinal)
            {
                result = (startDoubleOrdinal + (double)end) / 2;
                return startDoubleOrdinal != (double)result;
            }
            else if (start is Single startSingleOrdinal)
            {
                result = (startSingleOrdinal + (Single)end) / 2;
                return startSingleOrdinal != (Single)result;
            }
            else if (start is long startLongOrdinal)
            {
                result = (startLongOrdinal + (long)end) / 2;
                return startLongOrdinal != (long)result;
            }
            else
            {
                throw new NotSupportedException(start.GetType().FullName);
            }
        }
    }
}
