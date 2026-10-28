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
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBentityService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        BentityConfigurator Configurator { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Bentity Get(string entityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        Bentity Get(int sn);

        /// <summary>
        /// 根据全名获取字段
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fullName"></param>
        /// <returns></returns>
        T GetBfield<T>(string fullName) where T: Bfield;

        /// <summary>
        /// 根据标识获取字段
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bfieldId"></param>
        /// <returns></returns>
        T GetBfield<T>(Comb bfieldId) where T : Bfield;

        /// <summary>
        /// 根据标识尝试获取字段
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bfieldId"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        bool TryGetBfield<T>(Comb bfieldId, out T bfield) where T : Bfield;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        bool TryGet(string entityName, out Bentity bentity);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySn"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        bool TryGet(int entitySn, out Bentity bentity);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        ICollection<Bentity> GetAllByModule(Comb moduleId);

        /// <summary>
        /// 获取任一表单
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        Bentity GetAnyone(BentityType type);

        /// <summary>
        /// 获取任一表单（有数值字段）
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        Bentity GetNumericAnyone(BentityType type);

        /// <summary>
        /// 获取指定类型的全部表单
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        ICollection<Bentity> GetAll(BentityType type);
    }
}
