using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data;

/// <summary>
/// 表信息
/// </summary>
public sealed class TableInfo
{
    /// <summary>
    /// 
    /// </summary>
    public string Name
    {
        get;
        set;
    }

    /// <summary>
    /// 记录行数
    /// </summary>
    public long RowCount
    {
        get;
        set;
    }

    /// <summary>
    /// 总空间大小
    /// </summary>
    public long TotalSpace
    {
        get;
        set;
    }

    /// <summary>
    /// 已使用空间大小
    /// </summary>
    public long UsedSpace
    {
        get;
        set;
    }

    /// <summary>
    /// 未使用空间大小
    /// </summary>
    public long UnusedSpace
    {
        get;
        set;
    }
}
