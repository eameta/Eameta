using Ea.Emit;
using Ea.Meta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive.Usual;

/// <summary>
/// 
/// </summary>
public interface IUsualQueryService: IPrimaryMetaModelService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    UsualQuery Get(Comb id);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="entityName"></param>
    /// <returns></returns>
    ICollection<UsualQuery> GetAll(string entityName);
}
