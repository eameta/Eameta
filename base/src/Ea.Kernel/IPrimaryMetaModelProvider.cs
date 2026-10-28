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
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPrimaryMetaModelProvider
    {
        /// <summary>
        /// 根路径
        /// </summary>
        string RootPath { get; }

        /// <summary>
        /// 是否排除路径本身对应的元数据
        /// </summary>
        bool ExcludeSelf { get; }

        /// <summary>
        /// 是否是单个元模型
        /// </summary>
        bool IsSingleton { get; }

        /// <summary>
        /// 
        /// </summary>
        MetaSearchDepth MetaSearchDepth { get; }

        /// <summary>
        /// 模型的路径片段数量，为0表示不限定
        /// </summary>
        int PathSegmentCount { get; }

        /// <summary>
        /// 模型根类型（模型可能是抽象类，具有多个派生的实现类）
        /// </summary>
        Type RootType { get; }

        /// <summary>
        /// 模型的实现类型集合
        /// </summary>
        ICollection<Type> ImplementTypes { get; }

        /// <summary>
        /// 模型依赖的服务类型（可以为空引用，表示不依赖任何类型）
        /// </summary>
        Type ServiceType { get; }

        /// <summary>
        /// 获取本地Id的最大值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        int GetMaxLocalId(IRunningContext runningContext);

        /// <summary>
        /// 获取全部模型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable GetModels(IRunningContext runningContext);

        /// <summary>
        /// 尝试获取指定路径的主要元模型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        bool TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel model);

        /// <summary>
        /// 获取级联模型（级联模型应执行级联删除）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        IMetaModel[] GetCascadingModels(IRunningContext runningContext, IPrimaryMetaModel model);

        /// <summary>
        /// 克隆给定的主要元模型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        IPrimaryMetaModel Clone(IRunningContext runningContext, IPrimaryMetaModel model);

        #region 模型小错误

        /// <summary>
        /// 是否有需要修正的小错误
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        bool HasIncorrect(IRunningContext runningContext);

        /// <summary>
        /// 修正模型的小错误
        /// </summary>
        /// <param name="runningContext"></param>
        void Correct(IRunningContext runningContext);

        #endregion
    }
}
