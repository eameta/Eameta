using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Apps;

/// <summary>
/// 子应用服务
/// </summary>
public interface ISubappService : IPrimaryMetaModelService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Subapp Get(Comb id);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="subapp"></param>
    /// <returns></returns>
    bool TryGet(Comb id, out Subapp subapp);
}
