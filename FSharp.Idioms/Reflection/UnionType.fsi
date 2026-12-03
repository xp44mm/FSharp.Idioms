module FSharp.Idioms.Reflection.UnionType

/// 联合体分支的缓存
val memoUnionCases:
  System.Collections.Concurrent.ConcurrentDictionary<System.Type,
                                                     Reflection.UnionCaseInfo array>

/// 取联合体的全部分支
val getUnionCases: unionType: System.Type -> Reflection.UnionCaseInfo array

/// 分支字段的缓存
val memoCaseFields:
  System.Collections.Concurrent.ConcurrentDictionary<Reflection.UnionCaseInfo,
                                                     System.Reflection.PropertyInfo array>

/// 取分支的字段属性
val getCaseFields:
  unionCase: Reflection.UnionCaseInfo -> System.Reflection.PropertyInfo array

/// readUnion 委托的缓存
val memoReadUnion:
  System.Collections.Concurrent.ConcurrentDictionary<System.Type,
                                                     (obj ->
                                                        string *
                                                        (System.Type * obj) array)>

///可区分联合分解一次
val readUnion:
  unionType: System.Type -> (obj -> string * (System.Type * obj) array)

/// 是否带 RequireQualifiedAccess 的缓存
val memoQualifiedAccess:
  System.Collections.Concurrent.ConcurrentDictionary<System.Type,string>

/// 取 RequireQualifiedAccess 属性值
val getQualifiedAccess: unionType: System.Type -> string

/// 需要时给分支名加上类型限定前缀
val getQualifiedNameIfNeed: (System.Type -> string -> string)
