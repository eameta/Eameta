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
using Ea.Data;
using Ea.Meta;
using Ea.Xml;

namespace Ea.AI;

/// <summary>
/// 步骤集合
/// </summary>
[XmlEnumerable(typeof(AiAgentActivity), true)]
public sealed class AiAgentActivityCollection : IEnumerable<AiAgentActivity>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
{
    private readonly AiAgent owner;
    private readonly Dictionary<Comb, AiAgentActivity> dictionary = new();
    private readonly List<AiAgentActivity> list = new();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="owner"></param>
    internal AiAgentActivityCollection(AiAgent owner)
    {
        this.owner = owner;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="activity"></param>
    void IXmlEnumerable.Add(object activity)
    {
        Add((AiAgentActivity)activity);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="activity"></param>
    public void Add(AiAgentActivity activity)
    {
        ArgumentValidation.CheckNull(nameof(activity), activity);
        ArgumentValidation.CheckEmpty(nameof(activity.Id), activity.Id);

        activity.Parent = owner;
        dictionary.Add(activity.Id, activity);
        list.Add(activity);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    public bool Remove(Comb id)
    {
        AiAgentActivity activity;
        if (dictionary.TryGetValue(id, out activity))
        {
            list.Remove(activity);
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
    public AiAgentActivity Get(Comb id)
    {
        return dictionary[id];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public AiAgentActivity NullSafeGet(Comb id)
    {
        AiAgentActivity activity;
        return dictionary.TryGetValue(id, out activity) ? activity : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="activity"></param>
    /// <returns></returns>
    public bool TryGet(Comb id, out AiAgentActivity activity)
    {
        return dictionary.TryGetValue(id, out activity);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="activity"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public bool TryGet<T>(Comb id, out T activity) where T: AiAgentActivity
    {
        AiAgentActivity obj;
        if( dictionary.TryGetValue(id, out obj))
        {
            activity = (T)obj;
            return true;
        }
        activity = default(T);
        return false;
    }

    #region 初始化

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="runningContext"></param>
    internal void InternalInitialize(IRunningContext runningContext)
    {
        foreach(AiAgentActivity activity in this)
        {
            activity.InternalInitialize(runningContext);
        }
    }

    #endregion

    #region IEnumerator 成员

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator<AiAgentActivity> IEnumerable<AiAgentActivity>.GetEnumerator()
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
}
