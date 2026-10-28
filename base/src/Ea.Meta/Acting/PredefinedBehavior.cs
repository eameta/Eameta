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

using Ea.Data;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Acting;

/// <summary>
/// 行为预案
/// </summary>
[XmlSerializable]
[GuidAttribute("6322a303-bf5d-4d1e-89ba-23115baa70f6")] //03a322635dbf1e4d89ba23115baa70f6
public abstract class PredefinedBehavior: PrimaryMetaModelWithDisplayNameCombIdentified
{
    /// <summary>
    /// 
    /// </summary>
    public const string META_PATH_ROOT = $"Acting{MetaUtil.PATH_SEPARATOR}Predefined";

    private ExpressionResource expressionResource;
    private DataResourceDeclaration sourceDeclaration;

    /// <summary>
    /// 所属模块
    /// </summary>
    public Comb ModuleId
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public Module Module
    {
        get;
        private set;
    }

    /// <summary>
    /// 数据资源声明，这里有要确保装填目标加入到声明中
    /// </summary>
    public DataResourceDeclaration SourceDeclaration
    {
        get { return sourceDeclaration ??= InitializeSourceDeclaration(new DataResourceDeclaration()); }
        set { sourceDeclaration = InitializeSourceDeclaration(value); }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="drd"></param>
    /// <returns></returns>
    private DataResourceDeclaration InitializeSourceDeclaration(DataResourceDeclaration drd)
    {
        if (drd == null)
        {
            return drd;
        }

        drd.PropertyName = nameof(SourceDeclaration);
        if (drd.OwnerId.IsEmpty)
        {
            drd.OwnerId = Id;
        }
        drd.SetParentMetaModel(this);
        drd.MultiEnable = false;
        return drd;
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract bool IsAsync
    {
        get;
        set;
    }

    /// <summary>
    /// 后代
    /// </summary>
    public HashSet<Comb> Descendants
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

    #region 执行

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    public void Execute(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        if (IsAsync)
        {
            throw new NotSupportedException("不支持同步执行！");
        }

        ExecuteImpl(runningContext, expressionContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    protected virtual void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    public async Task ExecuteAsync(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        if (!IsAsync)
        {
            await Task.Run(()=> ExecuteImpl(runningContext, expressionContext));
            return;
        }

        await ExecuteAsyncImpl(runningContext, expressionContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    protected virtual Task ExecuteAsyncImpl(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        throw new NotSupportedException("不支持异步执行");
    }

    #endregion

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        if (!ModuleId.IsEmpty && runningContext.Service<IModuleService>().TryGet(ModuleId, out Module module))
        {
            Module = module;
        }
        else
        {
            Module = Module.Unknow;
        }

        expressionResource = ExpressionResource.Create(runningContext, true);

        SourceDeclaration.Initialize(runningContext);
        SourceDeclaration.AddToResource(runningContext, expressionResource);
        expressionResource.ToReadOnly();
    }

    /// <summary>
    /// 
    /// </summary>
    public HashSet<Comb> EnsureDescendants()
    {
        if (Descendants == null)
        {
            Descendants = new HashSet<Comb>();
            InitializeDescendants(Descendants);
        }
        return Descendants;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="descendants"></param>
    protected virtual void InitializeDescendants(HashSet<Comb> descendants)
    {
    }

    #endregion

    #region 模型相关

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override sealed string BuildMetaPath()
    {
        return MetaUtil.Combine(META_PATH_ROOT, Id.ToString());
    }

    #endregion
}
