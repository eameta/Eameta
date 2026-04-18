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

using Ea.Xml;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Web.Data.Field;

/// <summary>
/// 
/// </summary>
[XmlEnumerable(typeof(BiciteResponder))]
public sealed class BiciteResponderCollection : IEnumerable<BiciteResponder>, IXmlEnumerable
{
    readonly Dictionary<string, BiciteResponder> dictionary = new Dictionary<string, BiciteResponder>();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="biciteReponder"></param>
    public void Add(BiciteResponder biciteReponder)
    {
        ArgumentValidation.CheckNull(nameof(biciteReponder), biciteReponder);
        ArgumentValidation.CheckEmpty($"{nameof(biciteReponder)}.{nameof(BiciteResponder.EntityName)}", biciteReponder.EntityName);
        dictionary[biciteReponder.EntityName] = biciteReponder;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    void IXmlEnumerable.Add(object item)
    {
        Add((BiciteResponder)item);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="entityName"></param>
    /// <param name="biciteReponder"></param>
    /// <returns></returns>
    public bool TryGet(string entityName, out BiciteResponder biciteReponder)
    {
        ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
        return dictionary.TryGetValue(entityName, out biciteReponder);
    }

    /// <summary>
    /// 
    /// </summary>
    public int Count
    {
        get => dictionary.Count;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator<BiciteResponder> IEnumerable<BiciteResponder>.GetEnumerator()
    {
        return dictionary.Values.GetEnumerator();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return dictionary.Values.GetEnumerator();
    }
}
