using System;
using System.Runtime.InteropServices;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(MetaFile))]
    [XmlSerializable]
    [GuidAttribute("f3d67403-34d8-4885-b2bc-0ec04502245c")] //0374d6f3d8348548b2bc0ec04502245c
    public sealed class NecessaryCss : AbstractSingletonMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = WebUtil.META_PATH_ROOT_CSS + MetaUtil.PATH_SEPARATOR + "Necessary";

        private string content;
        private string hash;

        /// <summary>
        /// 
        /// </summary>
        [XmlElement(true)]
        public string Content
        {
            get { return content; }
            set { content = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return META_PATH;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaItem"></param>
        protected override void OnMetaItemSetted(MetaItem metaItem)
        {
            base.OnMetaItemSetted(metaItem);
            hash = metaItem.Hash;
        }
    }
}