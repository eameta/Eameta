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

using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Operational;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Data.Printing
{
    /// <summary>
    /// 打印操作：表上的一次打印行为，可对应多个打印模板。
    /// <para>
    /// 它是原生元模型（落在 <c>Operational\Operation</c>），因此具备表操作的平台能力：
    /// 可单独授权、可挂菜单、可作为 API、可被 AI 发现。
    /// </para>
    /// <para>
    /// 打印操作<strong>自己取数</strong>（与查询操作同构，见 <see cref="AbstractQueryableBentityOperation"/>）：
    /// 查询字段决定取回哪些列、可读字段决定打印输出哪些字段、条件与数据范围决定打印哪些数据，
    /// 因此不再引用别的查询操作。
    /// </para>
    /// <para>
    /// 主从打印：可读字段里勾选从表（子表）字段后，打印数据会按关联取回明细行，
    /// 以「从表名」为键输出为数组字段（hiprint 的 table 元素据此渲染明细）。
    /// </para>
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("0187a303-6279-40e5-896a-52ae841c3793")] //03a387017962e540896a52ae841c3793
    public sealed class PrintOperation : AbstractQueryableBentityOperation
    {
        /// <summary>
        /// 
        /// </summary>
        public PrintOperation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        public PrintOperation(Bentity bentity)
            : base(bentity)
        {
            // 基类构造只带出表名，这里一并给出表对象：未走初始化流程（如内部装配）时也能直接取到表
            Bentity = bentity;
        }

        /// <summary>
        /// 打印的数据形态
        /// </summary>
        [XmlIgnoreValue(PrintDataSource.Single)]
        public PrintDataSource DataSource
        {
            get;
            set;
        } = PrintDataSource.Single;

        /// <summary>
        /// 批量打印的数据范围
        /// </summary>
        [XmlIgnoreValue(PrintBatchScope.CurrentPage)]
        public PrintBatchScope BatchScope
        {
            get;
            set;
        } = PrintBatchScope.CurrentPage;

        /// <summary>
        /// 批量打印的最大行数（0 表示不限制）
        /// </summary>
        [XmlIgnoreValue(0)]
        public int BatchMaxRows
        {
            get;
            set;
        }

        /// <summary>
        /// 打印份数
        /// </summary>
        [XmlIgnoreValue(1)]
        public int Copies
        {
            get;
            set;
        } = 1;

        /// <summary>
        /// 是否先预览再打印
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool EnablePreview
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 默认打印模板标识。
        /// <para>
        /// 同一打印操作下只有一个默认模板，因此这里存单个标识而不是在模板上打标记，
        /// 从数据结构上就保证「一个操作至多一个默认模板」。
        /// </para>
        /// </summary>
        public Comb DefaultTemplateId
        {
            get;
            set;
        }

        /// <summary>
        /// 保存后重载打印模板服务。
        /// <para>
        /// 打印模板服务在初始化时解析自己所属的打印操作（取数与默认模板），
        /// 保存元数据默认只重启本模型所属 provider 对应的服务（<c>IOperationService</c>），
        /// 因此这里显式重载模板服务，保证保存打印操作（改取数口径或默认模板）后立即生效（无需重启进程）。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetted(IRunningContext runningContext)
        {
            base.OnSetted(runningContext);

            runningContext.Kernel.Services.Release(runningContext, typeof(IPrintTemplateService));
            runningContext.Kernel.Services.EnsureGet(runningContext, typeof(IPrintTemplateService));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override object[] ToSpecs()
        {
            return new object[] { this, new DataItemSpec(typeof(BentityOperation), this), new DataItemSpec(typeof(Operation), this), Bentity };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            DisplayName.AddCandidate(new ObjectMultilingualText(UsualText.Print));
        }
    }
}
