using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;

namespace Ea.Data
{
    /// <summary>
    /// <see cref="NameValueCollection"/> µÄ·â×°
    /// </summary>
    public sealed class NameValueCollectionWrapper : NameValueCollection
    {
        private readonly NameValueCollection nvs;

        /// <summary>
        /// 
        /// </summary>
        public NameValueCollectionWrapper( NameValueCollection nvs )
        {
            ArgumentValidation.CheckNull( "nvs", nvs );
            this.nvs = nvs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public override void Add( string name, string value )
        {
            nvs.Add( name, value );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="c"></param>
        public new void Add(NameValueCollection c)
        {
            nvs.Add( c );
        }

        /// <summary>
        /// 
        /// </summary>
        public override string[] AllKeys
        {
            get { return nvs.AllKeys; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Clear()
        {
            nvs.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dest"></param>
        /// <param name="index"></param>
        public new void CopyTo(Array dest, int index)
        {
            nvs.CopyTo( dest, index );
        }

        public override int Count
        {
            get { return nvs.Count; }
        }

        public override string Get( int index )
        {
            return nvs.Get( index );
        }

        public override string Get( string name )
        {
            return nvs.Get( name );
        }

        public override IEnumerator GetEnumerator()
        {
            return nvs.GetEnumerator();
        }

        public override void GetObjectData( SerializationInfo info, StreamingContext context )
        {
            nvs.GetObjectData( info, context );
        }

        public override string GetKey( int index )
        {
            return nvs.GetKey( index );
        }

        public override string[] GetValues( int index )
        {
            return nvs.GetValues( index );
        }

        public override string[] GetValues( string name )
        {
            return nvs.GetValues( name );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public new bool HasKeys()
        {
            return nvs.HasKeys();
        }

        public override KeysCollection Keys
        {
            get
            {
                return nvs.Keys;
            }
        }

        public override void OnDeserialization( object sender )
        {
            nvs.OnDeserialization( sender );
        }

        public override void Remove( string name )
        {
            nvs.Remove( name );
        }

        public override void Set( string name, string value )
        {
            nvs.Set( name, value );
        }
    }
}