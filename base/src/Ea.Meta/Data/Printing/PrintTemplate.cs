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
using System.Runtime.InteropServices;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Meta;
using Ea.Operational;
using Ea.Xml;

namespace Ea.Data.Printing
{
    /// <summary>
    /// 打印模板基类：打印操作下的一个版式。
    /// <para>
    /// 只承载「怎么排版」：所属打印操作与模板载荷（各打印引擎的私有格式）。
    /// 「打印什么、打印多少」全部由所属的 <see cref="PrintOperation"/> 决定
    /// （归属表、取数查询操作、数据形态、批量范围、份数、是否预览、从表数据源）。
    /// </para>
    /// <para>
    /// 模板载荷由派生类型声明，便于今后扩展其它打印格式：
    /// 新增一种引擎只需派生一个模板类型 + 实现渲染器与设计器，不改动本类与既有代码。
    /// </para>
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("ac81f8e3-1c2e-4d41-8f17-29e76da95d86")] //e3f881ac2e1c414d8f1729e76da95d86
    public abstract class PrintTemplate : PrimaryMetaModelWithDisplayNameCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        protected static readonly ILogger Logger = Log.GetLogger(typeof(PrintTemplate));

        /// <summary>
        /// 元数据根路径
        /// </summary>
        internal const string META_PATH_ROOT = @"Data\PrintTemplate";

        private MultilingualText fullDisplayName;

        /// <summary>
        /// 所属打印操作标识（打印模板必须归属于一个打印操作）
        /// </summary>
        public Comb OperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 所属打印操作
        /// </summary>
        [XmlIgnore]
        public PrintOperation Operation
        {
            get;
            private set;
        }

        /// <summary>
        /// 所属表（由所属打印操作决定）
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity
        {
            get { return Operation?.Bentity; }
        }

        /// <summary>
        /// 是否为所属打印操作的默认模板
        /// </summary>
        [XmlIgnore]
        public bool IsDefault
        {
            get { return Operation != null && Operation.DefaultTemplateId == Id; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public virtual MultilingualText FullDisplayName
        {
            get { return fullDisplayName ??= MultilingualText.JoinDot(Operation?.DisplayName, DisplayName); }
        }

        /// <summary>
        /// 模板中引用的字段名集合（即 <see cref="Bfield.Name"/>），由派生类型解析自身模板载荷得到。
        /// <para>
        /// 这里不额外持久化一份字段清单，避免模板载荷与元数据两处不一致。
        /// </para>
        /// </summary>
        public abstract ICollection<string> GetReferencedFields();

        /// <summary>
        /// 模板载荷的 JSON 文本（交给前端打印引擎解析与渲染）。
        /// <para>
        /// 载荷是各打印引擎的私有格式，因此由派生类型给出；平台只负责把它取出来交给前端，
        /// 不在后端解析或渲染模板（模板的设计、解析与渲染都在浏览器端由打印引擎完成）。
        /// </para>
        /// </summary>
        /// <returns></returns>
        public abstract string GetPayloadJson();

        /// <summary>
        /// 模板载荷是否为空（空模板不允许打印）
        /// </summary>
        [XmlIgnore]
        public abstract bool IsEmpty
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            EnsureOperation(runningContext);
            ValidateReferencedFields();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return MetaUtil.CombineDisplayNames(Operation?.GetDesigningDisplayName(runningContext), DisplayName.Get(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            // 模板的取数范围来自打印操作（含归属表），操作被删除时模板必须一并处理
            if (MetaUtil.IsSameKey(targetModel, Operation))
            {
                return (MetaModelDependentLevel.Strong, this);
            }
            return (MetaModelDependentLevel.None, this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual object[] ToSpecs()
        {
            return new object[] { this, Operation };
        }

        /// <summary>
        /// 设置所属打印操作。
        /// <para>
        /// 常规路径由初始化按 <see cref="OperationId"/> 解析；内部装配与测试可显式指定。
        /// </para>
        /// </summary>
        /// <param name="operation"></param>
        internal void SetOperation(PrintOperation operation)
        {
            Operation = operation;
        }

        /// <summary>
        /// 解析所属打印操作（未指定或不存在时标记为待修正）。
        /// </summary>
        /// <param name="runningContext"></param>
        private void EnsureOperation(IRunningContext runningContext)
        {
            if (Operation != null)
            {
                return;
            }

            if (OperationId.IsEmpty)
            {
                SetIncorrect("未指定所属的打印操作。");
                return;
            }

            if (!runningContext.Service<IOperationService>().TryGet(OperationId, out Operation operation))
            {
                SetIncorrect($"所属的打印操作 \"{OperationId}\" 不存在。");
                return;
            }

            if (operation is PrintOperation printOperation)
            {
                Operation = printOperation;
            }
            else
            {
                SetIncorrect($"所属操作的类型 \"{operation.GetType().Name}\" 不是打印操作。");
            }
        }

        /// <summary>
        /// 把某个 join（含其下级 join）的合法字段键收进集合：
        /// 无前缀字段名（明细行内的列）与 <c>Join.字段名</c>（join 字段）都算合法。
        /// </summary>
        /// <param name="knownFields">合法字段集合</param>
        /// <param name="joinEntity">当前 join</param>
        /// <param name="parentPrefix">上级 join 前缀（根层传空引用）</param>
        private static void AddKnownJoinFields(HashSet<string> knownFields, JoinBentity joinEntity, string parentPrefix)
        {
            Bentity bentity = joinEntity == null ? null : joinEntity.Bentity;
            if (bentity == null)
            {
                return;
            }

            string prefix = string.IsNullOrEmpty(parentPrefix)
                ? joinEntity.Join
                : string.Concat(parentPrefix, PrintJoinSeparator, joinEntity.Join);

            foreach (Bfield bfield in bentity.Fields)
            {
                if (joinEntity.Fields != null && !joinEntity.Fields.IsInclude(bfield.Name))
                {
                    continue;
                }

                knownFields.Add(bfield.Name);
                if (!string.IsNullOrEmpty(prefix))
                {
                    knownFields.Add(string.Concat(prefix, PrintJoinSeparator, bfield.Name));
                }
            }

            foreach (JoinBentity childJoin in joinEntity.Joins)
            {
                AddKnownJoinFields(knownFields, childJoin, prefix);
            }
        }

        /// <summary>
        /// join 字段的分隔符：join 片段 + 字段名（如 <c>-Parent(Cus).Tel</c>）。
        /// 必须与 <c>GetPrintTemplateFields</c>、<c>PrintDataBuilder</c> 里的同名常量一致
        /// （设计期字段名 = 打印数据的键 = 模板引用的字段名）。
        /// </summary>
        private const string PrintJoinSeparator = ".";

        /// <summary>
        /// 主从打印的明细（子表）字段：取打印操作可读字段（<c>PrintOperation.Readables</c>）里
        /// 各子表 join 选中的字段。表格元素的列引用的是这些字段，因此字段校验要认它们。
        /// </summary>
        /// <returns></returns>
        private IEnumerable<Bfield> GetDetailBfields()
        {
            PrintOperation operation = Operation;
            if (operation == null)
            {
                yield break;
            }

            foreach (JoinBentity joinEntity in operation.Readables.Joins)
            {
                Bentity detailBentity = joinEntity.Bentity;
                if (detailBentity == null || !detailBentity.IsChild)
                {
                    continue;
                }

                foreach (Bfield bfield in detailBentity.Fields)
                {
                    if (joinEntity.Fields.IsInclude(bfield.Name))
                    {
                        yield return bfield;
                    }
                }
            }
        }

        /// <summary>
        /// 校验模板引用的字段是否都存在（字段被删除或改名后，模板需要人工处理）
        /// </summary>
        private void ValidateReferencedFields()
        {
            Bentity bentity = Bentity;
            if (bentity == null || IsEmpty)
            {
                return;
            }

            ICollection<string> referencedFields;
            try
            {
                referencedFields = GetReferencedFields();
            }
            catch (Exception ex)
            {
                SetIncorrect($"模板载荷解析失败：{ex.Message}");
                return;
            }

            if (referencedFields == null || referencedFields.Count == 0)
            {
                return;
            }

            // 合法字段集合：主表字段 + 主从明细（子表）字段。
            // 表格元素的列引用的是从表字段（hiprint 的 table 元素按列取值），
            // 只拿主表字段比对会把明细列误判成“引用了不存在的字段”。
            HashSet<string> knownFields = new HashSet<string>(StringComparer.Ordinal);
            foreach (Bfield bfield in bentity.Fields)
            {
                knownFields.Add(bfield.Name);
            }

            // 主从明细（子表）/关联表的字段：明细行内的列键是无前缀字段名；
            // join 字段另有一种「Join.字段名」键（如 -Parent(Cus).Tel），两种都要认。
            PrintOperation operation = Operation;
            if (operation != null)
            {
                foreach (JoinBentity joinEntity in operation.Readables.Joins)
                {
                    knownFields.Add(joinEntity.Join);
                    AddKnownJoinFields(knownFields, joinEntity, null);
                }
            }

            List<string> missing = null;
            foreach (string bfieldName in referencedFields)
            {
                if (string.IsNullOrEmpty(bfieldName))
                {
                    continue;
                }

                if (!knownFields.Contains(bfieldName))
                {
                    (missing ??= new List<string>()).Add(bfieldName);
                }
            }

            if (missing != null && missing.Count > 0)
            {
                SetIncorrect($"模板引用了不存在的字段：{string.Join("、", missing)}。");
            }
        }
    }
}
