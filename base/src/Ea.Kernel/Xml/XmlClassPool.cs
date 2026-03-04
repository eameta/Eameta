using System;
using System.Collections.Generic;
using System.Reflection;
using Ea.Json;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Properties;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class XmlClassPool
    {
        private readonly Dictionary<Type, XmlClass> dictionary = new Dictionary<Type, XmlClass>();
        private readonly Dictionary<Comb, XmlClass> typeIdDictionary = new Dictionary<Comb, XmlClass>();
        private readonly Dictionary<Type, IJsonDeserializingTypeDetector> jsonDeserializingTypeDetectors = new Dictionary<Type, IJsonDeserializingTypeDetector>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal XmlClassPool(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            Expression expression = ExtensionExpression.AttributeSimpleClass(XmlClass.XmlSerializableAttributeType, false);
            foreach (Type type in kernel.Extension.Get(expression).Types)
            {
                try
                {
                    XmlClass xmlClass = new XmlClass(kernel, type);
                    dictionary.Add(xmlClass.Type, xmlClass);
                    typeIdDictionary.Add(xmlClass.Id, xmlClass);
                }
                catch (Exception ex)
                {
                    throw new CodeException(string.Format("Fail to register XmlClass \"{0}\".", type), ex);
                }
            }

            // IJsonDeserializingTypeDetector
            Expression jsonDeserializingTypeDetectorCondition = Expression.And(new TypeIsClassExpression(),
                                              new TypeIsAbstractExpression(),
                                              new TypeAttributeExpression(typeof(JsonDeserializingTypeDetectorAttribute), false));
            foreach (Type type in kernel.Extension.Get(jsonDeserializingTypeDetectorCondition).Types)
            {
                JsonDeserializingTypeDetectorAttribute attr = (JsonDeserializingTypeDetectorAttribute)type.GetCustomAttribute(typeof(JsonDeserializingTypeDetectorAttribute));
                IJsonDeserializingTypeDetector typeDetector = kernel.CreateInstance<IJsonDeserializingTypeDetector>(attr.TypeDetector);
                try
                {
                    jsonDeserializingTypeDetectors.Add(type, typeDetector);
                }
                catch (Exception ex)
                {
                    throw new CodeException(string.Format("Fail to register IJsonDeserializingTypeDetector \"{0}\".", type), ex);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool Contains(Type type)
        {
            ArgumentValidation.CheckNull("type", type);
            return dictionary.ContainsKey(type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool ContainsInternal(Type type)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif
            return dictionary.ContainsKey(type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="xmlClass"></param>
        /// <returns></returns>
        public bool TryGet(Type type, out XmlClass xmlClass)
        {
            ArgumentValidation.CheckNull("type", type);
            return dictionary.TryGetValue(type, out xmlClass);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public XmlClass Get(Type type)
        {
            ArgumentValidation.CheckNull("type", type);
            try
            {
                return dictionary[type];
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Xml_XmlClassPool_NotFoundByType, type), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public XmlClass Get(Comb typeId)
        {
            ArgumentValidation.CheckEmpty("typeId", typeId);
            try
            {
                return typeIdDictionary[typeId];
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Xml_XmlClassPool_NotFoundByTypeId, typeId), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<XmlClass> GetAll()
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="declearType"></param>
        /// <param name="detector"></param>
        /// <returns></returns>
        public bool TryGetJsonDeserializingTypeDetector(Type declearType, out IJsonDeserializingTypeDetector detector)
        {
            ArgumentValidation.CheckNull(nameof(declearType), declearType);
            return jsonDeserializingTypeDetectors.TryGetValue(declearType, out detector);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static XmlClassPool CreatePool(Kernel kernel)
        {
            return new XmlClassPool(kernel);
        }
    }
}