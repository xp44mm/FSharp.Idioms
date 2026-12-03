module FSharp.Idioms.Reflection.ArrayType

/// 数组类型的 Type 对象
val ArrayType: System.Type

/// Array.Length 属性的 getter
val get_Length: System.Reflection.MethodInfo

/// 反射取得数组长度
val length: value: obj -> int

/// Array.GetValue 方法
val GetValue: System.Reflection.MethodInfo

/// 反射取指定索引的元素
val getValue: i: int -> value: obj -> obj

/// obj 数组转成 obj array
val toArray: arr: obj -> obj array
