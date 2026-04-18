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

using Ea.Data.Computing.Dependent;
using Ea.Data.Expressive;
using Ea.Data.Triggering;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Computing.FeatureExtract;

/// <summary>
/// 特征提取计算模型
/// </summary>
/// <remarks>
/// 提取目标表及其子表的特征数据，存放在目标表中（目标表一般是无主键表）
/// </remarks>
[XmlSerializable]
[GuidAttribute("cfdf9503-e8ef-4f12-be3b-f7e36de5fffa")] //0395dfcfefe8124fbe3bf7e36de5fffa
public sealed class FeatureExtractComputing : BentityComputing
{
    static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    private FeatureExtractPointCollection points;

    /// <summary>
    /// 目标线索字段
    /// </summary>
    public string TargetIdCiteBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 目标线索字段
    /// </summary>
    public AbstractIdCiteBfield TargetIdCiteBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 允许多目标
    /// </summary>
    [XmlIgnore]
    public override bool EnableMultitarget { get => true; set {} }

    /// <summary>
    /// 
    /// </summary>
    public FeatureExtractPointCollection Points
    {
        get { return points ??= new FeatureExtractPointCollection(this); }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        TargetIdCiteBfield = TargetBentity.Get(TargetIdCiteBfieldName).As<AbstractIdCiteBfield>();

        foreach (FeatureExtractPoint point in Points)
        {
            point.Initialize(runningContext);
        }
        
        // 目标比较器，用于比较目标数据排重
        List<string> excludeFields = new List<string>();
        if (TargetBentity.Entity.HasIdField)
        {
            excludeFields.Add(TargetBentity.Entity.IdFieldName);
        }
        excludeFields.Add(TargetIdCiteBfield.EntityIdCite.LocalIdFieldName);
        TargetEqualityComparer = new EdataEqualityComparer(TargetBentity.Entity, excludeFields);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public EdataEqualityComparer TargetEqualityComparer
    {
        get;
        private set;
    }

    /// <summary>
    /// 根据来源数据提取特征数据
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="source">来源数据</param>
    /// <returns></returns>
    public IEnumerable<Edata> Extract(IRunningContext runningContext, Edata source)
    {
        ExpressionContext expressionContext = new ExpressionContext(null, ExpressionResource);
        expressionContext.VariableSources.Set(SourceSourcePrefix, source);

        List<Edata> results = new List<Edata>();
        foreach (var point in points)
        {
            point.Extract(runningContext, expressionContext, source, results);
        }

        // 排重
        IEnumerable<Edata> distincted = results.Distinct(TargetEqualityComparer);
        return distincted;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="triggers"></param>
    protected override void AddTriggers(IRunningContext runningContext, ICollection<IDataTrigger> triggers)
    {
        Comb templateId = Id;
        Comb newTemplateId = templateId.Xor(DataStatus.New);
        Comb existingTemplateId = templateId.Xor(DataStatus.Existing);
        Comb deletingTemplateId = templateId.Xor(DataStatus.Deleting);

        foreach (JoinEntityFieldBits joinEntityFieldBits in SourceListenFields)
        {
            // 新增
            Comb newTriggerId = newTemplateId.Xor(joinEntityFieldBits.JoinSequence.ToString());
            triggers.Add(new FeatureExtractComputingTrigger(newTriggerId, DataStatus.New, this, joinEntityFieldBits));

            // 修改
            Comb existingTriggerId = existingTemplateId.Xor(joinEntityFieldBits.JoinSequence.ToString());
            triggers.Add(new FeatureExtractComputingTrigger(existingTriggerId, DataStatus.Existing, this, joinEntityFieldBits));

            // 子表删除（子表删除视为对主表的修改）
            if (!joinEntityFieldBits.JoinSequence.IsEmpty)
            {
                Comb deletingTriggerId = deletingTemplateId.Xor(joinEntityFieldBits.JoinSequence.ToString());
                triggers.Add(new FeatureExtractComputingTrigger(deletingTriggerId, DataStatus.Deleting, this, joinEntityFieldBits));
            }
        }
    }
}
