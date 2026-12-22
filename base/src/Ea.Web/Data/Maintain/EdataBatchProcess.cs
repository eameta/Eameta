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
            new EdataBatchProcessingButton<BfieldFormulaRecomputeBatchProcessing>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    Bentity bentity = GetBentity(qc.EntityName);
                    if (!bentity.Entity.HasIdField)
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBatchProcessingButton<BfieldFormulaRecomputeBatchProcessing> button = control.As<EdataBatchProcessingButton<BfieldFormulaRecomputeBatchProcessing>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("重算公式"))
                .AppendTo(bottom.Right);

            // 重算同步主表
            new EdataBatchProcessingButton<BfieldSameAsRecomputeBatchProcessing>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    Bentity bentity = GetBentity(qc.EntityName);
                    if (bentity.ParentBfield == null || !bentity.Entity.HasIdField)
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBatchProcessingButton<BfieldSameAsRecomputeBatchProcessing> button = control.As<EdataBatchProcessingButton<BfieldSameAsRecomputeBatchProcessing>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("重算同步主表"))
                .AppendTo(bottom.Right);

            // 重算特征提取
            new EdataBatchProcessingButton<FeatureExtractRecomputeBatchProcessing>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    IEnumerable<FeatureExtractComputing> computings = control.Service<IBentityComputingService>().GetAllByEntity<FeatureExtractComputing>(qc.EntityName);
                    if (!computings.Any())
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBatchProcessingButton<FeatureExtractRecomputeBatchProcessing> button = control.As<EdataBatchProcessingButton<FeatureExtractRecomputeBatchProcessing>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("重算特征提取"))
                .AppendTo(bottom.Right);

            // 重算树形码
            new EdataBatchProcessingButton<TreecodeRecomputeBatchProcessing>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    Bentity bentity = GetBentity(qc.EntityName);
                    if (!bentity.Entity.IsTree())
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBatchProcessingButton<TreecodeRecomputeBatchProcessing> button = control.As<EdataBatchProcessingButton<TreecodeRecomputeBatchProcessing>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("重算树形码"))
                .AppendTo(bottom.Right);

            // 确保索引文件已存储
            new EdataBatchProcessingButton<FileIndexEnsureBatchProcessing>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    if (qc.EntityName != BentitySpec.Get<FileIndexBentitySpec>(control.RunningContext).EntityName)
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBatchProcessingButton<FileIndexEnsureBatchProcessing> button = control.As<EdataBatchProcessingButton<FileIndexEnsureBatchProcessing>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("确保文件已存储"))
                .AppendTo(bottom.Right);

            // 重算文件引用数
            new EdataBatchProcessingButton<FileIndexRefCountBatchProcessing>()
                .AddDataBinding(delegate (Control control, QueryConditions qc)
                {
                    if (qc.EntityName != BentitySpec.Get<FileIndexBentitySpec>(control.RunningContext).EntityName)
                    {
                        control.Visible = false;
                        return;
                    }

                    EdataBatchProcessingButton<FileIndexRefCountBatchProcessing> button = control.As<EdataBatchProcessingButton<FileIndexRefCountBatchProcessing>>();
                    button.EntityName = qc.EntityName;
                    button.Condition = qc.BuildCondition();
                })
                .Append(new HtmlText("重算文件引用数"))
                .AppendTo(bottom.Right);
        }
    }
}