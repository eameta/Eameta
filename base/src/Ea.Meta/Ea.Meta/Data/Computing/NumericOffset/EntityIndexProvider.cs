using Antlr.Runtime.Tree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Computing.NumericOffset;

/// <summary>
/// 
/// </summary>
internal sealed class EntityIndexProvider : IEntityIndexProvider
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public ICollection<EntityIndex> GetAll(IRunningContext runningContext)
    {
        List<EntityIndex> indexes = new List<EntityIndex>();
        return indexes;
    }
}
