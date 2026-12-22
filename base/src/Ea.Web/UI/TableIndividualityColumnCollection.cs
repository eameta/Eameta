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
using System.Linq;
using System.Security.AccessControl;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
[XmlEnumerable(typeof(TableIndividualityColumn))]
public sealed class TableIndividualityColumnCollection: IEnumerable<TableIndividualityColumn>, IXmlEnumerable
{
    private readonly Dictionary<Comb, TableIndividualityColumn> dictionary = new Dictionary<Comb, TableIndividualityColumn>();
    private readonly List<TableIndividualityColumn> list = new List<TableIndividualityColumn>();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="designId"></param>
    /// <param name="column"></param>
    /// <returns></returns>
    public bool TryGet(Comb designId, out TableIndividualityColumn column)
    {
        return dictionary.TryGetValue(designId, out column);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="designId"></param>
    /// <returns></returns>
    public bool Contains(Comb designId)
    {
        return dictionary.ContainsKey(designId);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="column"></param>
    public void Add(TableIndividualityColumn column)
    {
        ArgumentValidation.CheckNull(nameof(column), column);
        ArgumentValidation.CheckEmpty($"{nameof(column)}.{nameof(column.DesignId)}", column.DesignId);

        // 旧数据可能包含重复项，重建时以最后一条为准，但保持原有位置
        if (dictionary.TryGetValue(column.DesignId, out TableIndividualityColumn existed))
        {
            dictionary[column.DesignId] = column;
            int index = list.IndexOf(existed);
            if (index >= 0)
            {
                list[index] = column;
            }
            else
            {
                list.Add(column);
            }
            return;
        }

        dictionary.Add(column.DesignId, column);
        list.Add(column);
    }

    /// <summary>
    /// 
    /// </summary>
    public void Clear()
    {
        dictionary.Clear();
        list.Clear();
    }

    /// <summary>
    /// 按指定顺序重建集合
    /// </summary>
    /// <param name="columns"></param>
    public void Reset(IEnumerable<TableIndividualityColumn> columns)
    {
        ArgumentValidation.CheckNull(nameof(columns), columns);

        Clear();
        foreach (TableIndividualityColumn column in columns)
        {
            Add(column);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="designId"></param>
    /// <param name="width"></param>
    public void SetWidth(Comb designId, int width)
    {
        ArgumentValidation.CheckEmpty(nameof(designId), designId);

        if (dictionary.TryGetValue(designId, out TableIndividualityColumn column))
        {
            column.Width = width;
        }
        else
        {
            Add(new TableIndividualityColumn() { DesignId = designId, Width = width });
        }
    }

    /// <summary>
    /// 确保至少有一个可见列使用自动宽度（0），避免所有列宽之和小于表格宽度时出现自动拉伸现象。
    /// 已有自动列时不做改动，避免每次保存都更换自动列导致列宽漂移；隐藏列不参与自动列的选择。
    /// </summary>
    public void EnsureAutoWidth()
    {
        List<TableIndividualityColumn> visibleColumns = list.Where(x => x.Visible).ToList();
        if (visibleColumns.Count == 0 || visibleColumns.Any(x => x.Width <= 0))
        {
            return;
        }

        TableIndividualityColumn maxWidthColumn = visibleColumns.MaxBy(x => x.Width);
        if (maxWidthColumn != null)
        {
            maxWidthColumn.Width = 0;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    void IXmlEnumerable.Add(object item)
    {
        Add((TableIndividualityColumn)item);
    }

    #region IEnumerable

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator<TableIndividualityColumn> IEnumerable<TableIndividualityColumn>.GetEnumerator()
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
}
