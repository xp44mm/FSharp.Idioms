module FSharp.Idioms.Reflection.MapType

/// FSharp.Core 中 Map 模块的 Type
val mapModuleType: System.Type

/// Map.toArray 方法定义
val mToArrayDef: System.Reflection.MethodInfo

/// Map.ofArray 方法定义
val mOfArrayDef: System.Reflection.MethodInfo

/// 取指定类型的空 Map
val empty: (System.Type -> obj)

/// 反射把 Map 转成 (键, 值) 数组
val toArray: mty: System.Type -> (obj -> (obj * obj) array)
