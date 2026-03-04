using System;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class SecondaryMetaModelPathSegmentEnumerator : IEnumerator<SecondaryMetaModelPathSegment>
    {
        private readonly string[] segments;
        private int index;
        private SecondaryMetaModelPathSegment current;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        internal SecondaryMetaModelPathSegmentEnumerator(string path)
        {
            segments = path.Split(MetaUtil.PATH_SEPARATOR_CHAR);
        }

        /// <summary>
        /// 
        /// </summary>
        public SecondaryMetaModelPathSegment Current
        {
            get { return current; }
        }

        /// <summary>
        /// 
        /// </summary>
        object IEnumerator.Current
        {
            get { return current; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool MoveNext()
        {
            index++;
            if (index < segments.Length)
            {
                current = new SecondaryMetaModelPathSegment(segments[index]);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Reset()
        {
            index = -1;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
        }
    }
}