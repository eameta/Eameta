using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public interface IConfigurationInitialization
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="section"></param>
        void EnsureInitialized(IConfigurationSection section);
    }
}
