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

using Ea.Data.Computing;
using Ea.Data.Computing.FeatureExtract;
using Ea.Data.Expressive;
using Ea.FileStoring;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("7c7b7e03-7287-4132-a0fe-fc8b0d57e752")] //037e7b7c87723241a0fefc8b0d57e752
    internal sealed class EdataBatchProcess : AbstractEdataBatchPage
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="body"></param>
        protected override void CreateBody(HtmlDiv body)
        {
            base.CreateBody(body);

            ButtonsBar bottom = CreateFoot(body.Controls);

            // 重算公式
            new EdataBgTaskButton<BfieldFormulaRecomputeBgTask>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    Bentity bentity = GetBentity(qc.EntityName);
                    if (!bentity.Entity.HasIdField)
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBgTaskButton<BfieldFormulaRecomputeBgTask> button = control.As<EdataBgTaskButton<BfieldFormulaRecomputeBgTask>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("重算公式"))
                .AppendTo(bottom.Right);

            // 重算同步主表
            new EdataBgTaskButton<BfieldSameAsRecomputeBgTask>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    Bentity bentity = GetBentity(qc.EntityName);
                    if (bentity.ParentBfield == null || !bentity.Entity.HasIdField)
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBgTaskButton<BfieldSameAsRecomputeBgTask> button = control.As<EdataBgTaskButton<BfieldSameAsRecomputeBgTask>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("重算同步主表"))
                .AppendTo(bottom.Right);

            // 重算特征提取
            new EdataBgTaskButton<FeatureExtractRecomputeBgTask>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    IEnumerable<FeatureExtractComputing> computings = control.Service<IBentityComputingService>().GetAllByEntity<FeatureExtractComputing>(qc.EntityName);
                    if (!computings.Any())
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBgTaskButton<FeatureExtractRecomputeBgTask> button = control.As<EdataBgTaskButton<FeatureExtractRecomputeBgTask>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("重算特征提取"))
                .AppendTo(bottom.Right);

            // 重算树形码
            new EdataBgTaskButton<TreecodeRecomputeBgTask>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    Bentity bentity = GetBentity(qc.EntityName);
                    if (!bentity.Entity.IsTree())
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBgTaskButton<TreecodeRecomputeBgTask> button = control.As<EdataBgTaskButton<TreecodeRecomputeBgTask>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("重算树形码"))
                .AppendTo(bottom.Right);

            // 确保索引文件已存储
            new EdataBgTaskButton<FileIndexEnsureBgTask>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    if (qc.EntityName != BentitySpec.Get<FileIndexBentitySpec>(control.RunningContext).EntityName)
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBgTaskButton<FileIndexEnsureBgTask> button = control.As<EdataBgTaskButton<FileIndexEnsureBgTask>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("确保文件已存储"))
                .AppendTo(bottom.Right);
        }
    }
}