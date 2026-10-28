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

using System.Runtime.InteropServices;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 查询操作：表上的一次查询行为。
    /// <para>
    /// 取数口径由自身给出：查询字段（<see cref="AbstractQueryableBentityOperation.Queryables"/>）决定取回哪些列，
    /// 可读字段（<see cref="BentityOperation.Readables"/>）决定可读范围，条件与数据范围决定取哪些数据。
    /// </para>
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("99d77403-64d7-4eac-bd79-3ea552ddd63c")] //0374d799d764ac4ebd793ea552ddd63c
    public sealed class QueryOperation : AbstractQueryableBentityOperation
    {
        /// <summary>
        /// 
        /// </summary>
        public QueryOperation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        public QueryOperation(Bentity bentity)
            : base(bentity)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            DisplayName.AddCandidate(new ObjectMultilingualText(UsualText.Query));
        }
    }
}
