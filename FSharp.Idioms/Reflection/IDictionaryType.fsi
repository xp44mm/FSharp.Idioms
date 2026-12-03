module FSharp.Idioms.Reflection.IDictionaryType

/// 取字典的键列表
val get_Keys: ty: System.Type -> (obj -> obj list)
