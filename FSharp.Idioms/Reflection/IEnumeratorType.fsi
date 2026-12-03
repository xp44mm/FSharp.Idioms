module FSharp.Idioms.Reflection.IEnumeratorType

/// IEnumerator 类型的 Type 对象
val EnumeratorType: System.Type

/// MoveNext 方法
val MoveNext: System.Reflection.MethodInfo

/// Current 属性
val Current: System.Reflection.PropertyInfo

/// 反射调用 MoveNext
val moveNext: enumerator: obj -> bool

/// 反射取 Current
val current: enumerator: obj -> obj

/// 前进一格；到头返回 None
val tryNext: enumerator: System.Collections.IEnumerator -> obj option

/// 枚举器剩余元素收集为数组
val toArray: enumerator: System.Collections.IEnumerator -> obj array
