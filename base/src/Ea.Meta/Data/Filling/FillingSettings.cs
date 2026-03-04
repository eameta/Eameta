using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class FillingSettings
    {
        /// <summary>
        /// 
        /// </summary>
        public readonly static FillingSettings Default = new FillingSettings(true);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fillingIsland"></param>
        public FillingSettings(bool fillingIsland)
        {
            FillingIsland = fillingIsland;
        }

        /// <summary>
        /// 是否装填数据岛（如子表装填可能是装填后和已有数据对比用，并不一定是正式装填，所以先不能装填到数据岛）
        /// </summary>
        public bool FillingIsland
        {
            get;
        }
    }
}
