module FSharp.Idioms.Reflection.ListType

/// FSharp.Core 中 List 模块的 Type
val listModuleType: System.Type

/// List.ofArray 方法
val Method_OfArray: System.Reflection.MethodInfo

/// 取指定元素类型的 List.ofArray 泛型方法
val ofArray: (System.Type -> System.Reflection.MethodInfo)

/// F# list 的类型定义
val listTypeDef: System.Type

/// 反射判断列表是否为空
val get_IsEmpty: (System.Type -> obj -> bool)

/// 取空列表
val empty: (System.Type -> obj)

/// 反射取列表头
val get_Head: (System.Type -> obj -> obj)

/// 反射取列表尾
val get_Tail: (System.Type -> obj -> obj)

/// 反射构造 cons 单元
val Cons: (System.Type -> obj * obj -> obj)

///列表分解一次为元素
[<System.Obsolete ("IEnumerableType.toArray")>]
val readList: (System.Type -> obj -> obj array)

/// 由逆序序列构造列表
val writelist: ty: System.Type -> revseq: obj seq -> obj
