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
using Ea.Json;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;

namespace Ea.AI;

/// <summary>
/// 步骤集合
/// </summary>
[XmlEnumerable(typeof(AiFuncToolArg), false)]
public sealed class AiFuncToolArgCollection : IEnumerable<AiFuncToolArg>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
{
    private readonly AiFuncTool owner;
    private readonly Dictionary<Comb, AiFuncToolArg> dictionary = new();
    private readonly List<AiFuncToolArg> list = new();

    private Dictionary<string, AiFuncToolArg> globalNameMap;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="owner"></param>
    internal AiFuncToolArgCollection(AiFuncTool owner)
    {
        this.owner = owner;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="arg"></param>
    void IXmlEnumerable.Add(object arg)
    {
        Add((AiFuncToolArg)arg);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="arg"></param>
    public void Add(AiFuncToolArg arg)
    {
        ArgumentValidation.CheckNull(nameof(arg), arg);
        ArgumentValidation.CheckEmpty(nameof(arg.Id), arg.Id);

        arg.Parent = owner;
        dictionary.Add(arg.Id, arg);
        list.Add(arg);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    public bool Remove(Comb id)
    {
        AiFuncToolArg arg;
        if (dictionary.TryGetValue(id, out arg))
        {
            list.Remove(arg);
            return dictionary.Remove(id);
        }
        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    public int Count
    {
        get { return dictionary.Count; }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public AiFuncToolArg Get(Comb id)
    {
        return dictionary[id];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public AiFuncToolArg NullSafeGet(Comb id)
    {
        AiFuncToolArg arg;
        return dictionary.TryGetValue(id, out arg) ? arg : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="arg"></param>
    /// <returns></returns>
    public bool TryGet(Comb id, out AiFuncToolArg arg)
    {
        return dictionary.TryGetValue(id, out arg);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="parameters"></param>
    internal void SetExpressionContent(IRunningContext runningContext, ExpressionContext expressionContext, JsonDictionary parameters)
    {
        foreach(var arg in this)
        {
            arg.SetExpressionContent(runningContext, expressionContext, parameters);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private Dictionary<string, AiFuncToolArg> EnsureGetGlobalNameMap()
    {
        var map = globalNameMap;
        if (map != null)
        {
            return map;
        }

        map = new Dictionary<string, AiFuncToolArg>();
        foreach (var arg in this)
        {
            map[arg.DataItemResource.GlobalName] = arg;
        }
        return globalNameMap = map;
    }

    #region 初始化

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="runningContext"></param>
    internal void InternalInitialize(IRunningContext runningContext)
    {
        foreach(var arg in this)
        {
            arg.Initialize(runningContext);
        }

        EnsureGetGlobalNameMap();
    }

    #endregion

    #region IEnumerator 成员

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator<AiFuncToolArg> IEnumerable<AiFuncToolArg>.GetEnumerator()
    {
        return list.GetEnumerator();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return list.GetEnumerator();
    }

    #endregion

    #region ISecondaryMetaModelEnumerable

    /// <summary>
    /// 
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
    {
        return Get(Plain.DeserializeComb(index));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="index"></param>
    void ISecondaryMetaModelEnumerable.Remove(string index)
    {
        Remove(Plain.DeserializeComb(index));
    }

    #endregion

    #region IReorderable 成员

    /// <summary>
    /// 
    /// </summary>
    /// <param name="start"></param>
    /// <param name="count"></param>
    /// <param name="target"></param>
    /// <returns></returns>
    bool IReorderable.Move(int start, int count, int target)
    {
        if (!CUtil.Move(list, start, count, target))
        {
            return false;
        }
        return true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="originalPositions"></param>
    void IReorderable.Reorder(int[] originalPositions)
    {
        CUtil.Reorder(list, originalPositions);
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    internal IEnumerator<DataItemResource> GetDataItemResource()
    {
        foreach(var arg in this)
        {
            yield return arg.DataItemResource;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="aliasOrGlobalName"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    internal bool TryGetDataItemResource(string aliasOrGlobalName, out DataItemResource value)
    {
        if (EnsureGetGlobalNameMap().TryGetValue(aliasOrGlobalName, out AiFuncToolArg arg))
        {
            value = arg.DataItemResource;
            return true;
        }

        value = null;
        return false;
    }
}
