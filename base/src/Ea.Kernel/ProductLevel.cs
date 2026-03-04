using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea;

/// <summary>
/// 产品等级
/// </summary>
public enum ProductLevel
{
    /// <summary>
    /// 开源版
    /// </summary>
    Free = 0,
    /// <summary>
    /// 体验版
    /// </summary>
    Trial = 100,
    /// <summary>
    /// 企业版
    /// </summary>
    Enterprise = 200,
    /// <summary>
    /// 分发版
    /// </summary>
    Distribution = 300
}
