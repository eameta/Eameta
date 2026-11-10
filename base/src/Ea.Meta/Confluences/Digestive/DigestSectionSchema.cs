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

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要片段状态表的字段访问器。
    /// 所有对状态表的读写都必须经过本类，避免字段名散落：
    /// BentitySpec 的字段名是配置项，运行期可能各不相同。
    /// </summary>
    internal sealed class DigestSectionSchema
    {
        private readonly DigestSectionBentitySpec spec;

        private DigestSectionSchema(DigestSectionBentitySpec spec)
        {
            this.spec = spec;
            this.Verify();

            this.FieldEntityName = spec.EntityNameBfield.EntityFields[0].Name;
            this.FieldStartingTime = spec.StartingTimeBfield.EntityFields[0].Name;
            this.FieldStatus = spec.StatusBfield.EntityFields[0].Name;
        }

        /// <summary>
        /// 状态表实体名
        /// </summary>
        public string EntityName
        {
            get { return this.spec.EntityName; }
        }

        /// <summary>
        /// 状态表实体
        /// </summary>
        public Entity Entity
        {
            get { return this.spec.Bentity.Entity; }
        }

        /// <summary>
        /// 摘要表名字段
        /// </summary>
        public string FieldEntityName { get; }

        /// <summary>
        /// 片段起始时间字段
        /// </summary>
        public string FieldStartingTime { get; }

        /// <summary>
        /// 状态字段
        /// </summary>
        public string FieldStatus { get; }

        /// <summary>
        /// 取状态表规格；未配置/未绑定时返回 null（摘要功能随之不可用，但不影响其它功能）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static DigestSectionSchema TryGet(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            DigestSectionBentitySpec spec;
            if (!BentitySpec.TryGetValid(runningContext, out spec))
            {
                return null;
            }

            return new DigestSectionSchema(spec);
        }

        /// <summary>
        /// 取状态表规格；未配置时抛出明确异常（不是 NullReferenceException）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static DigestSectionSchema Get(IRunningContext runningContext)
        {
            DigestSectionSchema schema = TryGet(runningContext);
            if (schema == null)
            {
                throw new ConfluenceException(
                    "摘要片段状态表未配置：请先创建 DigestSectionBentitySpec 对应的表并绑定字段。");
            }

            return schema;
        }

        private void Verify()
        {
            if (string.IsNullOrEmpty(this.spec.EntityName))
            {
                throw new ConfluenceException("摘要片段状态表规格未绑定实体：EntityName 为空。");
            }

            VerifyBfield(this.spec.EntityNameBfield, nameof(this.spec.EntityNameBfieldName));
            VerifyBfield(this.spec.StartingTimeBfield, nameof(this.spec.StartingTimeBfieldName));
            VerifyBfield(this.spec.StatusBfield, nameof(this.spec.StatusBfieldName));
        }

        private static void VerifyBfield(Bfield bfield, string configName)
        {
            if (bfield == null || bfield.EntityFields == null || bfield.EntityFields.Count == 0)
            {
                throw new ConfluenceException(
                    $"摘要片段状态表规格缺少字段配置：{configName}。");
            }
        }
    }
}
