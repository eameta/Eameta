// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace Ea.Emit
{
    /// <summary>
    /// 方法调用代理
    /// </summary>
    /// <param name="target"></param>
    /// <param name="args"></param>
    /// <returns></returns>
    public delegate object MethodHandler( object target, object[] args );

    /// <summary>
    /// 默认构造函数调用代理
    /// </summary>
    /// <returns></returns>
    public delegate object InstantiateConstructorHandler();

    /// <summary>
    /// 属性Get方法调用代理
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public delegate object PropertyGetHandler( object source );

    /// <summary>
    /// 属性Set方法调用代理
    /// </summary>
    /// <param name="source"></param>
    /// <param name="value"></param>
    public delegate void PropertySetHandler( object source, object value );

    /// <summary>
    /// 
    /// </summary>
    public static class DynamicMethodHelper
    {
        #region 默认构造函数调用

        /// <summary>
        /// 默认构造函数调用
        /// </summary>
        /// <param name="type"></param>
        /// <param name="ignoreOnError"></param>
        /// <returns></returns>
        internal static InstantiateConstructorHandler CreateInstantiateConstructorHandler( Type type, bool ignoreOnError )
        {
            ConstructorInfo constructorInfo = type.GetConstructor( BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null );

            if ( constructorInfo == null )
            {
                if ( ignoreOnError )
                {
                    return null;
                }
                else
                {
                    throw new EaException( string.Format( "类型{0}没有声明默认构造方法（构造方法可以为private、internal、protected、protected internal和public）。", type ) );
                }
            }

            DynamicMethod dynamicMethod = new DynamicMethod( String.Empty,
                                                                             MethodAttributes.Static | MethodAttributes.Public,
                                                                             CallingConventions.Standard,
                                                                             typeof (object),
                                                                             null,
                                                                             type,
                                                                             true );

            ILGenerator generator = dynamicMethod.GetILGenerator();
            generator.Emit( OpCodes.Newobj, constructorInfo );
            generator.Emit( OpCodes.Ret );
            return (InstantiateConstructorHandler) dynamicMethod.CreateDelegate( typeof (InstantiateConstructorHandler) );
        }

        #endregion

        #region 属性调用

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyInfo"></param>
        /// <returns></returns>
        public static PropertyGetHandler CreatePropertyGetHandler(Type type, PropertyInfo propertyInfo)
        {
            ArgumentValidation.CheckNull(nameof(propertyInfo), propertyInfo);

            MethodInfo methodInfo = propertyInfo.GetGetMethod(true);
            if (methodInfo == null)
            {
                throw new EmitException(String.Format("Cannot find property \"{0}\" get method in type {1}.", propertyInfo.Name, propertyInfo.DeclaringType));
            }

            Type owner = type.IsInterface ? typeof(object) : type;
            DynamicMethod dynamicMethod = new DynamicMethod(String.Empty, typeof(object), new Type[] { typeof(object) }, owner, true);
            ILGenerator ilGenerator = dynamicMethod.GetILGenerator();
            Type returnType = methodInfo.ReturnType;

            ilGenerator.Emit(OpCodes.Ldarg_0);
            if (methodInfo.IsVirtual)
            {
                ilGenerator.Emit(OpCodes.Callvirt, methodInfo);
            }
            else
            {
                ilGenerator.Emit(OpCodes.Call, methodInfo);
            }
            EmitBoxIfNeeded(ilGenerator, returnType);
            ilGenerator.Emit(OpCodes.Ret);

            return (PropertyGetHandler)dynamicMethod.CreateDelegate(typeof(PropertyGetHandler));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyInfo"></param>
        /// <returns></returns>
        public static PropertySetHandler CreatePropertySetHandler( PropertyInfo propertyInfo )
        {
            ArgumentValidation.CheckNull( nameof(propertyInfo), propertyInfo );

            Type declaringType = propertyInfo.DeclaringType;

            MethodInfo methodInfo = propertyInfo.GetSetMethod( true );
            if (methodInfo == null)
            {
                throw new EmitException(String.Format("Cannot find property \"{0}\" set method in type {1}.", propertyInfo.Name, declaringType));
            }
            DynamicMethod dynamicMethod = new DynamicMethod( String.Empty, typeof (void), new Type[] {typeof (object), typeof (object)}, declaringType, true );
            ILGenerator ilGenerator = dynamicMethod.GetILGenerator();

            ilGenerator.Emit( OpCodes.Ldarg_0 );
            ilGenerator.Emit( OpCodes.Ldarg_1 );
            EmitUnboxIfNeeded( ilGenerator, methodInfo.GetParameters()[0].ParameterType );
            if (methodInfo.IsVirtual)
            {
                ilGenerator.Emit(OpCodes.Callvirt, methodInfo);
            }
            else
            {
                ilGenerator.Emit(OpCodes.Call, methodInfo);
            }
            ilGenerator.Emit( OpCodes.Ret );

            return (PropertySetHandler) dynamicMethod.CreateDelegate( typeof (PropertySetHandler) );
        }

        #endregion

        #region 普通方法调用

        /// <summary>
        /// 
        /// </summary>
        /// <param name="methodInfo"></param>
        /// <returns></returns>
        /// <remarks>不支持ref和out参数</remarks>
        public static MethodHandler CreateMethodHandler( MethodInfo methodInfo )
        {
            ArgumentValidation.CheckNull("methodInfo", methodInfo);

            Type declaringType = methodInfo.DeclaringType;

            Type returnType = methodInfo.ReturnType;

            DynamicMethod dynamicMethod = new DynamicMethod( string.Empty, typeof (object), new Type[] {typeof (object), typeof (object[])}, declaringType.Module );
            ILGenerator il = dynamicMethod.GetILGenerator();

            ParameterInfo[] parameters = methodInfo.GetParameters();
            Type[] paramTypes = new Type[parameters.Length];

            for ( int i = 0; i < paramTypes.Length; i++ )
            {
                if ( parameters[i].ParameterType.IsByRef )
                    paramTypes[i] = parameters[i].ParameterType.GetElementType();
                else
                    paramTypes[i] = parameters[i].ParameterType;
            }
            LocalBuilder[] locals = new LocalBuilder[paramTypes.Length];

            for ( int i = 0; i < paramTypes.Length; i++ )
            {
                locals[i] = il.DeclareLocal( paramTypes[i], true );
            }
            for ( int i = 0; i < paramTypes.Length; i++ )
            {
                il.Emit( OpCodes.Ldarg_1 );
                EmitFastInt( il, i );
                il.Emit( OpCodes.Ldelem_Ref );
                EmitCastToReference( il, paramTypes[i] );
                il.Emit( OpCodes.Stloc, locals[i] );
            }

            if ( !methodInfo.IsStatic )
            {
                il.Emit( OpCodes.Ldarg_0 );

                // 值类型的装箱动作
                if (declaringType.IsValueType)
                {
                    il.DeclareLocal(declaringType);
                    il.Emit(OpCodes.Unbox_Any, declaringType);
                    il.Emit(OpCodes.Stloc_0);
                    il.Emit(OpCodes.Ldloca_S, 0);
                }
            }
            for ( int i = 0; i < paramTypes.Length; i++ )
            {
                il.Emit(parameters[i].ParameterType.IsByRef ? OpCodes.Ldloca_S : OpCodes.Ldloc, locals[i]);
            }

            il.EmitCall(methodInfo.IsStatic ? OpCodes.Call : OpCodes.Callvirt, methodInfo, null);

            if ( methodInfo.ReturnType == typeof (void) )
                il.Emit( OpCodes.Ldnull );
            else
                EmitBoxIfNeeded( il, methodInfo.ReturnType );

            for ( int i = 0; i < paramTypes.Length; i++ )
            {
                ParameterInfo parameter = parameters[i];
                if (!parameter.ParameterType.IsByRef)
                {
                    continue;
                }

                LocalBuilder local = locals[i];
                Debug.Assert(local.LocalType != null);

                il.Emit( OpCodes.Ldarg_1 );
                EmitFastInt( il, i );
                il.Emit( OpCodes.Ldloc, local );
                if (local.LocalType.IsValueType)
                {
                    il.Emit(OpCodes.Box, local.LocalType);
                }
                il.Emit( OpCodes.Stelem_Ref );
            }

            // 值类型返回值的装箱动作
            if (returnType.IsValueType)
            {
                il.Emit(OpCodes.Box, returnType);
            }

            il.Emit( OpCodes.Ret );
            return (MethodHandler) dynamicMethod.CreateDelegate( typeof (MethodHandler) );
        }

        #endregion

        #region 私有帮助方法

        /// <summary>
        /// 尝试转换为引用
        /// </summary>
        /// <param name="il"></param>
        /// <param name="type"></param>
        private static void EmitCastToReference( ILGenerator il, Type type )
        {
            if ( type.IsValueType )
            {
                il.Emit( OpCodes.Unbox_Any, type );
            }
            else
            {
                il.Emit( OpCodes.Castclass, type );
            }
        }

        /// <summary>
        /// 如果是值类型，加上装箱操作
        /// </summary>
        /// <param name="il"></param>
        /// <param name="type"></param>
        private static void EmitBoxIfNeeded( ILGenerator il, Type type )
        {
            if ( type.IsValueType )
            {
                il.Emit( OpCodes.Box, type );
            }
        }

        /// <summary>
        /// 如果是值类型，加上拆箱操作
        /// </summary>
        /// <param name="il"></param>
        /// <param name="type"></param>
        private static void EmitUnboxIfNeeded( ILGenerator il, Type type )
        {
            if ( type.IsValueType )
            {
                il.Emit( OpCodes.Unbox_Any, type );
            }
        }

        /// <summary>
        /// 快速推送整数值到计算堆栈上
        /// </summary>
        /// <param name="il"></param>
        /// <param name="value"></param>
        private static void EmitFastInt( ILGenerator il, int value )
        {
            switch ( value )
            {
                case -1:
                    il.Emit( OpCodes.Ldc_I4_M1 );
                    return;
                case 0:
                    il.Emit( OpCodes.Ldc_I4_0 );
                    return;
                case 1:
                    il.Emit( OpCodes.Ldc_I4_1 );
                    return;
                case 2:
                    il.Emit( OpCodes.Ldc_I4_2 );
                    return;
                case 3:
                    il.Emit( OpCodes.Ldc_I4_3 );
                    return;
                case 4:
                    il.Emit( OpCodes.Ldc_I4_4 );
                    return;
                case 5:
                    il.Emit( OpCodes.Ldc_I4_5 );
                    return;
                case 6:
                    il.Emit( OpCodes.Ldc_I4_6 );
                    return;
                case 7:
                    il.Emit( OpCodes.Ldc_I4_7 );
                    return;
                case 8:
                    il.Emit( OpCodes.Ldc_I4_8 );
                    return;
            }

            if ( value > -129 && value < 128 )
            {
                il.Emit( OpCodes.Ldc_I4_S, (SByte) value );
            }
            else
            {
                il.Emit( OpCodes.Ldc_I4, value );
            }
        }

        #endregion
    }
}