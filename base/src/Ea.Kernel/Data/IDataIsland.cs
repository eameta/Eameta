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
    /// 存放处理过程中的数据的小型数据库，可用于UI、命令、流程等存放正在处理并尚未保持的数据。
    /// </summary>
    public interface IDataIsland
    {
        /// <summary>
        /// 数据岛标识
        /// </summary>
        Comb Id { get; }

        /// <summary>
        /// 创建人
        /// </summary>
        DataKey Creator { get; }

        /// <summary>
        /// 获取指定标识的数据岛数据，找不到时抛出异常
        /// </summary>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        DataIslandData Get(DataKey dataKey);

        /// <summary>
        /// 尝试获取指定标识的数据岛数据
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        bool TryGet(DataKey dataKey, out DataIslandData data);

        /// <summary>
        /// 是否为空
        /// </summary>
        bool IsEmpty { get; }

        /// <summary>
        /// 新建指定数据
        /// </summary>
        /// <param name="dataKey"></param>
        void Create(DataKey dataKey);

        /// <summary>
        /// 设置指定数据的指定项值
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemName"></param>
        /// <param name="itemValue"></param>
        void Set(DataKey dataKey, string itemName, object itemValue);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemNameValues"></param>
        void Set(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> itemNameValues);

        /// <summary>
        /// 删除指定数据
        /// </summary>
        /// <param name="dataKey"></param>
        void Delete(DataKey dataKey);

        /// <summary>
        /// 删除指定数据（同时暂存删除数据到数据岛中）
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="itemNameValues"></param>
        void Delete(DataKey dataKey, IEnumerable<KeyValuePair<string, object>> itemNameValues);

        /// <summary>
        /// 从数据岛中清除指定标识数据（注意：清除不是删除，仅仅是从数据岛中去掉而已）
        /// </summary>
        /// <param name="dataKey"></param>
        void Remove(DataKey dataKey);

        /// <summary>
        /// 设置指定数据为已保存
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="value"></param>
        void SetSaved(DataKey dataKey, bool value);

        /// <summary>
        /// 遍历每一个数据（指定表）
        /// </summary>
        /// <param name="sn"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        void Recurse(int sn, Action<DataIslandData> action);

        /// <summary>
        /// 遍历每一个数据（所有表）
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        void Recurse(Action<DataIslandData> action);
    }
}
