module FSharp.Idioms.Reflection.KeyValuePairType

/// 反射取键值对的 Key
val get_Key: (System.Type -> obj -> obj)

/// 反射取键值对的 Value
val get_Value: (System.Type -> obj -> obj)
