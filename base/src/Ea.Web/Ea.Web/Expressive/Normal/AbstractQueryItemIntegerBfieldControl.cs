using Ea.Data;
using Ea.Data.Expressive.Normal;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal;

/// <summary>
/// 
/// </summary>
public abstract class AbstractQueryItemIntegerBfieldControl : QueryItemBfieldControl
{
    /// <summary>
    /// 
    /// </summary>
    [XmlIgnoreValue(IntegerQueryType.Auto)]
    public IntegerQueryType QueryType
    {
        get;
        set;
    } = IntegerQueryType.Auto;

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected IntegerQueryType GetQueryType()
    {
        if (QueryType == IntegerQueryType.Auto)
        {
            return IntegerQueryType.Range;
        }
        return QueryType;
    }
}
