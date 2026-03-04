using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class TagNameType
    {
        private readonly string tagName;
        private readonly string type;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="type"></param>
        internal TagNameType(string tagName, string type)
        {
            this.tagName = StringPool.Intern(tagName);
            this.type = StringPool.Intern(type);
        }

        /// <summary>
        /// 
        /// </summary>
        public string TagName
        {
            get { return tagName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return type == null ? tagName.GetHashCode() : tagName.GetHashCode() ^ type.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            TagNameType target = obj as TagNameType;
            return target != null && (target.tagName == tagName && target.type == type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return type == null ? string.Concat("<", tagName, ">") : string.Concat("<", tagName, " type=\"", type, "\">");
        }
    }
}
