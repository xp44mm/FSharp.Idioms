module FSharp.Idioms.Reflection.EnumType

/// enum to uint64
val toUInt64: enumType: System.Type -> ('a -> uint64)

/// enum from uint64
val fromUInt64: enumType: System.Type -> src: uint64 -> objnull

/// 枚举底层整型的缓存
val memoUnderlyingTypes:
  System.Collections.Concurrent.ConcurrentDictionary<System.Type,System.Type>

/// 取枚举的底层整型
val getEnumUnderlyingType: enumType: System.Type -> System.Type

/// 名称-值对数组的缓存
val memoNameValuePairs:
  System.Collections.Concurrent.ConcurrentDictionary<System.Type,
                                                     (string * uint64) array>

/// 取枚举的 (名称, 值) 数组
val getNameValuePairs: enumType: System.Type -> (string * uint64) array

/// 名称→值的 Map 缓存
val memoValues:
  System.Collections.Concurrent.ConcurrentDictionary<System.Type,
                                                     Map<string,uint64>>

/// 取枚举的名称→值 Map
val getValues: enumType: System.Type -> Map<string,uint64>

/// readFlags 委托的缓存
val memoReadFlags:
  System.Collections.Concurrent.ConcurrentDictionary<System.Type,
                                                     (obj -> string array)>

///[<Flags>] Enum 的值
val readFlags: enumType: System.Type -> (obj -> string array)
