module FSharp.Idioms.Reflection.IEnumerableType

/// IEnumerable 类型的 Type 对象
val IEnumerableType: System.Type

/// GetEnumerator 方法
val GetEnumerator: System.Reflection.MethodInfo

/// 反射取枚举器
val getEnumerator: x: obj -> System.Collections.IEnumerator

/// 可枚举对象转数组
val toArray: value: obj -> obj array

/// 可枚举对象转列表
val toList: value: obj -> obj list
