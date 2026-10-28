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
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 主要元模型（即拥有自己的元数据的元模型）
    /// </summary>
    public interface IPrimaryMetaModel : IMetaModel
    {
        /// <summary>
        /// 元数据路径
        /// </summary>
        string MetaPath { get; }

        /// <summary>
        /// 元数据存储类型
        /// </summary>
        MetaStoreType MetaStoreType { get; }

        /// <summary>
        /// 元模型来源
        /// </summary>
        MetaModelSource MetaModelSource { get; }

        /// <summary>
        /// 元数据版本
        /// </summary>
        long MetaVersion { get; }

        /// <summary>
        /// 元数据的Hash值
        /// </summary>
        string MetaHash { get; }

        /// <summary>
        /// 设置模型所属元数据项
        /// </summary>
        /// <param name="metaItem"></param>
        /// <param name="xmlExceptions"></param>
        void SetMetaItem(MetaItem metaItem, IList<Exception> xmlExceptions);

        /// <summary>
        /// 创建与模型对应的元数据项
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        MetaItem CreateCurrentMetaItem(Kernel kernel);

        /// <summary>
        /// Xml序列化时产生的异常
        /// </summary>
        IList<Exception> XmlExceptions { get; }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        void Initialize(IRunningContext runningContext);

        /// <summary>
        /// 是否忽略初始化错误
        /// </summary>
        bool IsIgnoreInitializeError { get; }

        /// <summary>
        /// 是否初始化完成
        /// </summary>
        bool IsInitialized { get; }

        #endregion

        #region 小错误

        /// <summary>
        /// 有待修正小错误
        /// </summary>
        bool IsIncorrect
        {
            get;
        }

        /// <summary>
        /// 小错误细节
        /// </summary>
        string CorrectionDetails
        {
            get;
        }

        /// <summary>
        /// 修正小错误
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns>发生修正动作</returns>
        bool Correct(IRunningContext runningContext);

        #endregion

        /// <summary>
        /// 分析模型的依赖情况
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        PrimaryMetaModelDependant ParseDependant(IRunningContext runningContext, IMetaModel targetModel);
    }
}