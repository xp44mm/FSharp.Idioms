module FSharp.Idioms.Reflection.SetType

/// FSharp.Core 中 Set 模块的 Type
val setModuleType: System.Type

/// Set.toArray 方法定义
val mToArrayDef: System.Reflection.MethodInfo

/// Set.ofArray 方法定义
val mOfArrayDef: System.Reflection.MethodInfo

/// toArray 方法的缓存
val memoToArray:
  System.Collections.Concurrent.ConcurrentDictionary<System.Type,
                                                     System.Reflection.MethodInfo>

/// 取指定元素类型的 Set.toArray 方法
val getToArray: setType: System.Type -> System.Reflection.MethodInfo

/// ofArray 方法的缓存
val memoOfArray:
  System.Collections.Concurrent.ConcurrentDictionary<System.Type,
                                                     System.Reflection.MethodInfo>

/// 取指定元素类型的 Set.ofArray 方法
val getOfArray: setType: System.Type -> System.Reflection.MethodInfo

/// 由元素序列构造集合
val ctor: (System.Type -> obj -> obj)

/// 取指定类型的空 Set
val empty: (System.Type -> obj)
