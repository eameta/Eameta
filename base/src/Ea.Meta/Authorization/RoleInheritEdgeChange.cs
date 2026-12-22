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
using Ea.Data;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承直接边变更
    /// </summary>
    public sealed class RoleInheritEdgeChange
    {
        /// <summary>
        /// 起始角色
        /// </summary>
        public DataKey From { get; set; }

        /// <summary>
        /// 目标角色
        /// </summary>
        public DataKey To { get; set; }

        /// <summary>
        /// true 新增，false 删除
        /// </summary>
        public bool IsAdd { get; set; }

        /// <summary>
        /// 序列化：A/R|from|to
        /// </summary>
        /// <returns></returns>
        public string Serialize()
        {
            return $"{(IsAdd ? "A" : "R")}|{Plain.Serialize(From)}|{Plain.Serialize(To)}";
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="text"></param>
        /// <param name="change"></param>
        /// <returns></returns>
        public static bool TryParse(string text, out RoleInheritEdgeChange change)
        {
            change = null;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string[] parts = text.Split('|');
            if (parts.Length != 3 || (parts[0] != "A" && parts[0] != "R"))
            {
                return false;
            }

            DataKey from = Plain.DeserializeDataKey(parts[1]);
            DataKey to = Plain.DeserializeDataKey(parts[2]);
            if (from.IsEmpty || to.IsEmpty)
            {
                return false;
            }

            change = new RoleInheritEdgeChange { From = from, To = to, IsAdd = parts[0] == "A" };
            return true;
        }
    }
}
